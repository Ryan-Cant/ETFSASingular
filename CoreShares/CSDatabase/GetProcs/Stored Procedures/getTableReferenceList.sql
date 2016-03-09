CREATE  PROCEDURE [GetProcs].[getTableReferenceList]
(
	@TableToCheck VarChar(40), 
	@Key Int
)
As

DECLARE @References TABLE (
			TableName VarChar(150), 
			ColumnName VarChar(100), 
			ConstraintName VarChar(150), 
			ConstraintDescription VarChar(1024),
			NoOfReferences Int
)

INSERT INTO @References
SELECT 
		CONVERT(VarChar(150), FK.TABLE_NAME) As TableName,
		CONVERT(VarChar(100), CU.COLUMN_NAME) As ColumnName,
		CONVERT(VarChar(150), C.CONSTRAINT_NAME) As ConstraintName,
		CONVERT(VarChar(1024), ex.Value) As ConstraintDescription,
		0 As NoOfRefereces
FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS C
INNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS FK ON C.CONSTRAINT_NAME = FK.CONSTRAINT_NAME
INNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS PK ON C.UNIQUE_CONSTRAINT_NAME = PK.CONSTRAINT_NAME
INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE CU ON C.CONSTRAINT_NAME = CU.CONSTRAINT_NAME
INNER JOIN	
(
		SELECT i1.TABLE_NAME, i2.COLUMN_NAME
		FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS i1
	  INNER JOIN      INFORMATION_SCHEMA.KEY_COLUMN_USAGE i2 ON i1.CONSTRAINT_NAME = i2.CONSTRAINT_NAME
    WHERE i1.CONSTRAINT_TYPE = 'PRIMARY KEY'
) PT ON PT.TABLE_NAME = PK.TABLE_NAME
INNER JOIN sys.objects so ON so.name = C.CONSTRAINT_NAME
LEFT JOIN sys.extended_properties ex ON so.object_id = ex.major_id
WHERE 		PK.TABLE_NAME = @TableToCheck 


DECLARE @TableName VarChar(50), 
	@ColumnName VarChar(50), 
	@Select NVarChar(120), 
	@NoOfReferences Int

DECLARE @Rows TABLE (Num Int)

WHILE Exists(SELECT * FROM @References WHERE NoOfReferences = 0)
	BEGIN
		
		SELECT TOP 1 @TableName = TableName, @ColumnName = ColumnName
		FROM @References
		WHERE NoOfReferences = 0

		-- BUILD UP THE SELECT STATEMENT
		SET @Select = 'SELECT Count(*) As Num FROM ' + @TableName + 
					' WHERE ' + @ColumnName + ' = ' + CONVERT(VarChar, @Key)
	
		INSERT INTO @Rows 
		Exec sp_executesql @Select
	
		SELECT @NoOfReferences = Num FROM @Rows
	
		DELETE FROM @Rows
	
		IF @NoOfReferences > 0 
		BEGIN
			UPDATE @References
				SET NoOfReferences = @NoOfReferences
			WHERE TableName = @TableName
				AND ColumnName = @ColumnName
				AND NoOfReferences = 0
		END
		ELSE
		BEGIN
			DELETE FROM @References 
			WHERE TableName = @TableName
				AND ColumnName = @ColumnName
				AND NoOfReferences = 0
		END
	END

	SELECT * FROM @References

	RETURN