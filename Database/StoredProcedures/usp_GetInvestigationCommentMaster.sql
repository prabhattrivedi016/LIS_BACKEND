CREATE OR ALTER PROCEDURE dbo.usp_GetInvestigationCommentMaster
    @CommentId       INT = NULL,  -- one comment
    @InvestigationId INT = NULL,  -- that investigation's comments
    @IsActive        BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.commentId, c.investigationId, i.investigationCode, i.investigationName,
           c.commentName, c.commentValue, CAST(c.isActive AS INT) AS isActive,
           c.createdBy, c.createdOn, c.lastModifiedBy, c.lastModifiedOn, c.ipAddress, c.uniqueId
    FROM dbo.InvestigationCommentMaster c
    LEFT JOIN dbo.InvestigationMaster i ON i.investigationId = c.investigationId
    WHERE (@CommentId IS NULL OR c.commentId = @CommentId)
      AND (@InvestigationId IS NULL OR c.investigationId = @InvestigationId)
      AND (@IsActive IS NULL OR c.isActive = @IsActive)
    ORDER BY i.investigationName, c.commentName
    OPTION (RECOMPILE);
END
