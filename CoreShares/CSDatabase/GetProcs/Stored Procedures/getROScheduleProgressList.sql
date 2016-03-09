CREATE PROCEDURE [GetProcs].[getROScheduleProgressList]
(
	@ScheduleInfoID Int,
	@ToDate Date = NULL
)
As

	SELECT @ToDate = CASE WHEN @ToDate IS NULL THEN GetDate() ELSE @ToDate END

	SELECT ServerProgramLogID, ServerProgramID, Message, CreatedDate, '' As VersionNo
	FROM ServerProgramLog
	WHERE ServerProgramID = @ScheduleInfoID
	AND CreatedDate >= DateAdd(day, -7, @ToDate) AND CreatedDate < DATEADD(Day, 1, @ToDate)