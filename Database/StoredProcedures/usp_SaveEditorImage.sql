CREATE OR ALTER PROCEDURE dbo.usp_SaveEditorImage
    @OriginalName NVARCHAR(255),
    @FilePath     VARCHAR(300),     -- relative to wwwroot
    @ContentType  VARCHAR(50),
    @FileSize     INT,
    @ModifiedBy   VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- records an image uploaded from a rich-text field; returns the new imageId
    -- (ipAddress is written by the table's audit trigger, migration 999)
    INSERT INTO dbo.EditorImageMaster (originalName, filePath, contentType, fileSize, createdBy)
    VALUES (@OriginalName, @FilePath, @ContentType, @FileSize, @ModifiedBy);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ImageId;
END
