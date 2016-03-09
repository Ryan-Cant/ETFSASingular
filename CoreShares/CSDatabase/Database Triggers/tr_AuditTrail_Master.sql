
CREATE TRIGGER [tr_AuditTrail_Master] ON DATABASE AFTER CREATE_TABLE, ALTER_TABLE
AS 

DECLARE @Data xml,
				@Sql VarChar(MAX),
				@TableName VarChar(100),
				@TriggerStart VarChar(MAX),
				@TriggerMid VarChar(MAX),
				@TriggerEnd VarChar(MAX),
				@PKColumn VarChar(100)
				
SET @Data = EVENTDATA()
SET @TableName = @data.value('(/EVENT_INSTANCE/ObjectName)[1]', 'VarChar(100)')

IF @TableName NOT IN (
''
) RETURN

IF @TableName LIKE 'Tmp_%' RETURN

----------------------------------------------- Drop the Trigger if it exists -------------------------------------------------
IF EXISTS (
	SELECT * 
	FROM Sys.Objects
	WHERE Type Like 'TR'
		AND [Name] LIKE 'tr_' + @TableName + '_AuditTrail'
)
BEGIN

	SET @Sql = 'DROP TRIGGER tr_' + @TableName + '_AuditTrail'
	EXEC (@Sql)

END


--Assume the primary key is the first column.
SELECT TOP 1 @PKColumn = Column_Name FROM Information_Schema.Columns WHERE Table_Name = @TableName ORDER BY Ordinal_Position

----------------------------------------------------- Start of the Trigger ------------------------------------------------------
SET @TriggerStart = 
'CREATE TRIGGER tr_' + @TableName + '_AuditTrail ON ' + @TableName + ' WITH EXECUTE AS ''ATProxy'' AFTER INSERT, UPDATE, DELETE
AS
BEGIN

SET NOCOUNT ON 

	BEGIN TRY
	
		DECLARE @InsCount Int, 
						@DelCount Int,
						@ATType TinyInt
						
				
		--Get the count of the inserted and deleted records that the trigger inserted into the temp tables
		SELECT @InsCount = COUNT(*) FROM Inserted
		SELECT @DelCount = COUNT(*) FROM Deleted

		--If they are both 0 then exit
		IF @InsCount = 0 AND @DelCount = 0
		RETURN
		
		--Determine whether it an insert (1), update (2) or delete (3)
		SELECT @ATType = CASE WHEN @InsCount = @DelCount THEN 2 ELSE CASE WHEN @InsCount = 0 THEN 3 ELSE 1 END END

		DECLARE @AuditTrailTemp TABLE
		(
			PKValue Int,
			ColumnName VarChar(100),
			OldValue sql_variant,
			NewValue sql_variant
		)
		
		--For an Insert, just record the Primary Keys that were inserted.
		IF @ATType = 1
		BEGIN
		
			INSERT INTO @AuditTrailTemp (PKValue, ColumnName)
			SELECT [' + @PKColumn + '], ''' + @PKColumn + '''
			FROM Inserted
		
		END
		ELSE
		BEGIN
'

----------------------------------------------------- Middle of the Trigger ------------------------------------------------------

SET @TriggerMid = ''

DECLARE @Columns TABLE
(
	ColumnName VarChar(100),
	ConvertInd Bit,
	DoneInd Bit
)
INSERT INTO @Columns (ColumnName, ConvertInd, DoneInd)
SELECT Column_Name, CASE WHEN DATA_TYPE = 'varchar' AND CHARACTER_MAXIMUM_LENGTH = -1 THEN 1 ELSE 0 END, 0
FROM Information_Schema.Columns
WHERE Table_Name = @TableName
	AND Column_Name <> @PKColumn
	AND Data_Type NOT IN ('timestamp', 'image', 'uniqueidentifier', 'varbinary')
ORDER BY Ordinal_Position


DECLARE @CurrentCol VarChar(100),
				@ConvertInd Bit

WHILE EXISTS (SELECT * FROM @Columns WHERE DoneInd = 0)
BEGIN
	SELECT TOP 1 @CurrentCol = ColumnName, @ConvertInd = ConvertInd FROM @Columns WHERE DoneInd = 0
	

	SET @TriggerMid = @TriggerMid + 
'
			INSERT INTO @AuditTrailTemp (PKValue, ColumnName, OldValue, NewValue)
			SELECT ISNULL(i.[' + @PKColumn + '], d.[' + @PKColumn + ']), ''' + @CurrentCol + ''',' +
						 CASE WHEN @ConvertInd = 1 THEN
							'CONVERT(VarChar(2000), d.[' + @CurrentCol + ']), CONVERT(VarChar(2000), i.[' + @CurrentCol + '])'
						 ELSE
							'd.[' + @CurrentCol + '], i.[' + @CurrentCol + ']'
						 END
							+
'			FROM Inserted i 
			FULL OUTER JOIN Deleted d ON i.[' + @PKColumn + '] = d.[' + @PKColumn + ']
			WHERE i.[' + @CurrentCol + '] <> d.[' + @CurrentCol + ']
				OR	i.[' + @CurrentCol + '] IS NULL AND d.[' + @CurrentCol + '] IS NOT NULL
				OR	i.[' + @CurrentCol + '] IS NOT NULL AND d.[' + @CurrentCol + '] IS NULL
'	

	UPDATE @Columns SET DoneInd = 1 WHERE ColumnName = @CurrentCol
END
		
	
		
----------------------------------------------------- End of the Trigger ------------------------------------------------------
	

SET @TriggerEnd = 

'		
		END
		
		--Get the count of whats changed, if nothing changed.. e.g, the user did something like this: update employees set firstname = firstname, then exit
		DECLARE @CountOfChages Int
		SELECT @CountOfChages = Count(*)
		FROM @AuditTrailTemp

		IF @CountOfChages > 0
		BEGIN

			--This will be used as an identifier for this ''batch'' of record updates
			DECLARE @GuidID UniqueIdentifier
			SET @GuidID = NEWID()

			--Get The AuditTrailTableID
			DECLARE @AuditTrailTableID Int
			SELECT @AuditTrailTableID = AuditTrailTableID
			FROM AuditTrailTables
			WHERE TableName = ''' + @TableName + '''

			IF @AuditTrailTableID IS NULL
			BEGIN 
				INSERT INTO AuditTrailTables (TableName, PKColumn, [Description])
				VALUES (''' + @TableName + ''', ''' + @PKColumn + ''', '''')
				SET @AuditTrailTableID = Scope_Identity()
			END

			--Get the user info
			DECLARE @LoginName VarChar(50)
			DECLARE @MachineName VarChar(50)
			DECLARE @UserID Int

			SELECT @LoginName = original_login(), @MachineName = HostName, @UserID = CAST(SubString(CONTEXT_INFO,1,4) As Int)
			FROM master.dbo.sysprocesses
			WHERE spid = @@spid

			--Get the auditTrailUserID
			DECLARE @AuditTrailUserID Int
			SELECT @AuditTrailUserID = AuditTrailUserID
			FROM AuditTrailUsers 
			WHERE LoginName = @LoginName AND MachineName = @MachineName AND UserID = @UserID

			IF @AuditTrailUserID IS NULL 
			BEGIN
				INSERT INTO AuditTrailUsers (UserID, LoginName, MachineName)
				VALUES (@UserID, @LoginName, @MachineName)
				SET @AuditTrailUserID = Scope_Identity()
			END
			
			--Insert into the audit trail tables
			INSERT INTO AuditTrails (AuditTrailTableID, KeyValue, AuditTrailType, AuditTrailUserID, ChangeDateTime, InsertID)
			SELECT @AuditTrailTableID, PKValue, @ATType, @AuditTrailUserID, GetDate(), @GuidID
			FROM @AuditTrailTemp
			GROUP BY PKValue
			
			--Dont Need Details for Inserts, as the values will be in the table.
			IF @ATType <> 1
			BEGIN
				
				INSERT INTO AuditTrailDetails (AuditTrailID, ColumnName, PreviousValue, NewValue)
				SELECT at.AuditTrailID, att.ColumnName, att.OldValue, att.NewValue
				FROM @AuditTrailTemp att
				INNER JOIN AuditTrails at WITH (NOLOCK) ON at.AuditTrailTableID = @AuditTrailTableID AND at.KeyValue = att.PKValue
				WHERE at.InsertID = @GuidID
			
			END
			
		END
		
	END TRY
	BEGIN CATCH

	--Append string before error, so user knows that its the audit trail that is broken.
	DECLARE @ErrState Int, @ErrSev Int, @ErrMsg VarChar(255)
	SELECT @ErrSev = ERROR_SEVERITY(), @ErrState = ERROR_STATE(), @ErrMsg = ERROR_MESSAGE()

	RAISERROR
			(N''Error Inserting Audit Trail for Table %s: %s'', @ErrSev, @ErrState, ''' + @TableName + ''', @ErrMsg)

	END CATCH

END'


------------------------- Join the sections together

SET @Sql = @TriggerStart + @TriggerMid + @TriggerEnd

EXEC (@Sql)