CREATE OR ALTER PROCEDURE dbo.usp_UpdateUserStatus
    @UserId     INT,
    @IsActive   BIT,
    @ModifiedBy VARCHAR(50) = NULL,   -- logged-in userName (LastModifiedBy)
    @IpAddress  VARCHAR(45) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.UserMaster
    SET IsActive       = @IsActive,
        LastModifiedBy = @ModifiedBy,
        LastModifiedOn = SYSDATETIME(),
        IpAddress      = @IpAddress
    WHERE UserId = @UserId;

    -- 1 = user updated, 0 = no user with that id
    SELECT @@ROWCOUNT AS RowsAffected;
END
