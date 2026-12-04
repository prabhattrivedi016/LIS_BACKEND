CREATE OR ALTER PROCEDURE dbo.usp_GetFaIconList
    @IsActive BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- Font Awesome icons for navigation tabs (Navigation Pane > Add / Update Tab)
    SELECT faIconId AS id, iconName, iconClass, CAST(isActive AS INT) AS isActive
    FROM dbo.NavigationIconMaster
    WHERE (@IsActive IS NULL OR isActive = @IsActive)
    ORDER BY iconName;
END
