CREATE OR ALTER PROCEDURE dbo.usp_CreateUpdateInvestigationCommentMaster
    @CommentId       INT          = 0,     -- 0 = create, > 0 = update
    @InvestigationId INT,
    @CommentName     VARCHAR(100),
    @CommentValue    VARCHAR(500),
    @IsActive        BIT          = 1,
    @ModifiedBy      VARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /*
      Returns one row: Result, CommentId
        Result  1 = created, 2 = updated
        Result -1 = comment not found (update case)
        Result -2 = commentName already used for the investigation
        Result -3 = investigationId is not an existing investigation
      ipAddress is written by the table's audit trigger (migration 999).
    */
    DECLARE @Result INT;

    BEGIN TRY
        BEGIN TRAN;

        IF @CommentId <> 0 AND NOT EXISTS (SELECT 1 FROM dbo.InvestigationCommentMaster WITH (UPDLOCK, HOLDLOCK)
                                           WHERE commentId = @CommentId)
            SET @Result = -1;
        ELSE IF NOT EXISTS (SELECT 1 FROM dbo.InvestigationMaster WHERE investigationId = @InvestigationId)
            SET @Result = -3;
        ELSE IF EXISTS (SELECT 1 FROM dbo.InvestigationCommentMaster WITH (UPDLOCK, HOLDLOCK)
                        WHERE investigationId = @InvestigationId AND commentName = @CommentName
                          AND commentId <> @CommentId)
            SET @Result = -2;
        ELSE IF @CommentId = 0
        BEGIN
            INSERT INTO dbo.InvestigationCommentMaster
                (investigationId, commentName, commentValue, isActive, createdBy)
            VALUES (@InvestigationId, @CommentName, @CommentValue, @IsActive, @ModifiedBy);
            SET @CommentId = CAST(SCOPE_IDENTITY() AS INT);
            SET @Result = 1;
        END
        ELSE
        BEGIN
            UPDATE dbo.InvestigationCommentMaster SET
                investigationId = @InvestigationId,
                commentName     = @CommentName,
                commentValue    = @CommentValue,
                isActive        = @IsActive,
                lastModifiedBy  = @ModifiedBy,
                lastModifiedOn  = SYSDATETIME()
            WHERE commentId = @CommentId;
            SET @Result = 2;
        END

        COMMIT;
        SELECT @Result AS Result, @CommentId AS CommentId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
