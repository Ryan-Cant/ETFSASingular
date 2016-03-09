CREATE PROCEDURE [GetProcs].[getEmailList]
(
	@EmailID Int = NULL,
	@SentInd Bit = 0,
	@StartDate Date = NULL,
	@EndDate Date = NULL
)
AS

--Filter
	SELECT TOP (CASE WHEN @SentInd = 1 THEN 1000 ELSE 50 END) EmailID, ToEmailAddress, FromEmailAddress, FriendlyFrom, Subject, 
			Body, CCEmailAddresses, CreatedBy, CreatedDate, DateToSend, SentDate, 
			NotSentError, Ignore
	INTO #Emails
	FROM Emails e
	WHERE (
						(@SentInd = 0 AND SentDate IS NULL AND NotSentError = '')
				 OR (@SentInd = 1 AND SentDate IS NOT NULL)
				 OR (@StartDate IS NOT NULL)
				)
		AND (@StartDate IS NULL OR fn.DateNoTime(e.CreatedDate) >= @StartDate)
		AND (@EndDate IS NULL OR fn.DateNoTime(e.CreatedDate) <= @EndDate)
		AND (@StartDate IS NOT NULL OR e.DateToSend IS NULL OR e.DateToSend <= GETDATE())
		AND (@EmailID IS NULL OR @EmailID = e.EmailID)
	ORDER BY BulkInd, CreatedDate
		 
	
	--Select
	SELECT EmailID, ToEmailAddress, FromEmailAddress, FriendlyFrom, Subject, 
			Body, CCEmailAddresses, CreatedBy, CreatedDate, DateToSend, SentDate, 
			NotSentError, Ignore
	FROM #Emails
	
	
	SELECT ea.EmailAttachmentID, ea.EmailID, ea.AttachmentName, ea.AddressOfAttachment, ea.AttachmentData
	FROM EmailAttachments ea
	INNER JOIN #Emails e ON ea.EmailID = e.EmailID
	
RETURN