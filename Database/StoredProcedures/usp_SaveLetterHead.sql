CREATE OR ALTER PROCEDURE dbo.usp_SaveLetterHead
    @LetterHeadId INT = 0, @CenterId INT, @TypeId INT, @PaddingLeft INT, @PaddingRight INT,
    @PaddingTop INT, @PaddingBottom INT, @Image NVARCHAR(MAX), @ModifiedBy VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    /*
      Returns Result, Id:  1 created, 2 updated, -1 not found, -2 the center already has a letter head of that type,
      -3 unknown center, -4 typeId not 1-3
    */
    DECLARE @Result INT;
    BEGIN TRY
        BEGIN TRAN;
        IF @LetterHeadId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.LetterHeadMaster WITH (UPDLOCK, HOLDLOCK) WHERE letterHeadId = @LetterHeadId)
            SET @Result = -1;
        ELSE IF (@CenterId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.CenterMaster WHERE centerId = @CenterId))
            SET @Result = -3;
        ELSE IF @TypeId NOT BETWEEN 1 AND 3
            SET @Result = -4;
        ELSE IF EXISTS (SELECT 1 FROM dbo.LetterHeadMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE centerId = @CenterId AND typeId = @TypeId AND letterHeadId <> @LetterHeadId)
            SET @Result = -2;
        ELSE IF @LetterHeadId = 0
        BEGIN
            INSERT INTO dbo.LetterHeadMaster (centerId, typeId, paddingLeft, paddingRight, paddingTop, paddingBottom, image, createdBy)
            VALUES (@CenterId, @TypeId, @PaddingLeft, @PaddingRight, @PaddingTop, @PaddingBottom, @Image, @ModifiedBy);
            SET @LetterHeadId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.LetterHeadMaster SET centerId = @CenterId, typeId = @TypeId, paddingLeft = @PaddingLeft,
                paddingRight = @PaddingRight, paddingTop = @PaddingTop, paddingBottom = @PaddingBottom, image = @Image,
                lastModifiedBy = @ModifiedBy, lastModifiedOn = SYSDATETIME()
            WHERE letterHeadId = @LetterHeadId;
            SET @Result = 2;
        END
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
    SELECT @Result AS Result, @LetterHeadId AS Id;
END
