

CREATE PROCEDURE [InsProcs].[InsWebGridLayout]
(
	@UserID Int,
	@UniqueKey VarChar(100),
	@LayoutInfo VarChar(Max),
	@LayoutName VarChar(100),
	@ParentLayout VarChar(100) = NULL,
	@AllUsers Bit = 0
)
As

	DECLARE @WebGridInfoID Int,
					@WebGridUserInfoID Int
	SELECT @WebGridInfoID = WebGridInfoID FROM WebGridInfo WHERE UniqueKey = @UniqueKey

	IF @WebGridInfoID IS NULL
	BEGIN
	
		INSERT INTO WebGridInfo(UniqueKey)
		VALUES (@UniqueKey)
	
		SET @WebGridInfoID = SCOPE_IDENTITY()
		
	END
	
	DECLARE @ParentLayoutID Int
	SELECT @ParentLayoutID = WebGridUserInfoID
	FROM WebGridUserInfo 
	WHERE WebGridInfoID = @WebGridInfoID 
		AND UserID = @UserID
		AND LayoutName = @ParentLayout
		
	SELECT @WebGridUserInfoID = WebGridUserInfoID 
	FROM WebGridUserInfo 
	WHERE WebGridInfoID = @WebGridInfoID 
		AND UserID = @UserID 
		AND LayoutName = @LayoutName
		AND ISNULL(ParentLayoutID, 0) = ISNULL(@ParentLayoutID, 0)

	IF @LayoutInfo IS NOT NULL
	BEGIN
	
		IF @WebGridUserInfoID IS NULL
		BEGIN
		
			INSERT INTO WebGridUserInfo (WebGridInfoID, UserID, LayoutName, LayoutInfo, ParentLayoutID, AllUsers)
			VALUES (@WebGridInfoID, @UserID, @LayoutName, @LayoutInfo, @ParentLayoutID, @AllUsers)
		
		END
		ELSE
		BEGIN
		
			UPDATE WebGridUserInfo SET LayoutInfo = @LayoutInfo, AllUsers = @AllUsers WHERE WebGridUserInfoID = @WebGridUserInfoID
		
		END
	
	END
	ELSE
	BEGIN
	
		DELETE FROM WebGridUserInfo WHERE ParentLayoutID = @WebGridUserInfoID
		DELETE FROM WebGridUserInfo WHERE WebGridUserInfoID = @WebGridUserInfoID
	
	END