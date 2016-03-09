CREATE PROCEDURE [CmdProcs].[cmdLogJsonResponse]
(
	@Address VARCHAR(MAX),
	@InputJson VARCHAR(MAX),
	@OutputJson VARCHAR(MAX)
)
AS

INSERT INTO GlobalAPILogs([Address], InputJson, OutputJson) VALUES (@Address, @InputJson, @OutputJson)