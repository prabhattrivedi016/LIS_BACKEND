CREATE OR ALTER PROCEDURE dbo.usp_UpdateCenterStatus
    @CenterId INT,
    @IsActive BIT,
    @ModifiedBy VARCHAR(50) = NULL   -- logged-in userName (lastModifiedBy)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CenterMaster
    SET isActive = @IsActive,
        lastModifiedBy = @ModifiedBy,
        updatedOn = SYSDATETIME()
    WHERE centerId = @CenterId;

    -- 1 = center updated, 0 = no center with that id
    SELECT @@ROWCOUNT AS RowsAffected;
END
