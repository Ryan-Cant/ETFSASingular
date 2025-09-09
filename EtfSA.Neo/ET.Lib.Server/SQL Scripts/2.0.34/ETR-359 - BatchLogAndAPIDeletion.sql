USE [EtfSA]
GO
SET NOCOUNT ON

BEGIN TRAN

PRINT 'Starting cleanup of GlobalAPILogs'

WHILE 1=1
BEGIN
    DELETE TOP (5000)
    FROM dbo.GlobalAPILogs
    WHERE CreatedDate < DATEADD(YEAR, -5, GETDATE())

    IF @@ROWCOUNT = 0 BREAK

    PRINT 'Deleted 5000 rows from GlobalAPILogs'
END

SELECT COUNT(*)
FROM dbo.GlobalAPILogs
WHERE CreatedDate < DATEADD(YEAR, -5, GETDATE())

PRINT 'Completed cleanup of GlobalAPILogs'

PRINT 'Starting cleanup of APIEvents'

WHILE 1=1
BEGIN
    DELETE TOP (5000)
    FROM dbo.APIEvents
    WHERE CreatedDate < DATEADD(YEAR, -5, GETDATE())

    IF @@ROWCOUNT = 0 BREAK

    PRINT 'Deleted 5000 rows from APIEvents'
END

SELECT COUNT(*)
FROM dbo.APIEvents
WHERE CreatedDate < DATEADD(YEAR, -5, GETDATE())

PRINT 'Completed cleanup of APIEvents'

COMMIT TRAN