-- Rate list dropdown (e.g. "Follow Rate List" on Panel Master): only the ACTIVE rate lists of one
-- center. The API passes the branch the user logged in to (access token centerId claim), never a
-- value sent by the client.
CREATE OR ALTER PROCEDURE dbo.usp_GetRateListDropdown
    @CenterId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT rateListId, rateListName
    FROM dbo.RateListMaster
    WHERE centerId = @CenterId
      AND isActive = 1
    ORDER BY rateListName;
END
