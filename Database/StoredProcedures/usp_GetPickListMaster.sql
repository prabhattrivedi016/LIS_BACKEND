-- Copy of the procedure already in LISDB (saved for source control; not changed).
CREATE OR ALTER PROCEDURE dbo.usp_GetPickListMaster
    @name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM dbo.PickListMaster
    WHERE name = @name;
END;
