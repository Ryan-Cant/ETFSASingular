CREATE PROCEDURE CmdProcs.cmdStoreHTTPResponse
(
	@Response VARCHAR(MAX)
)
AS
INSERT INTO ThisIsMeAPILogs(HttpHandlerResponse) VALUES (@Response)