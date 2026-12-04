CREATE OR ALTER PROCEDURE dbo.usp_GetDiscountApprovalMaster
    @DiscountApprovalId INT = NULL,  -- one discount approval
    @CenterId           INT = NULL,  -- the discount approvals mapped to that center
    @IsActive           BIT = NULL   -- 1 = active, 0 = inactive, NULL = all
AS
BEGIN
    SET NOCOUNT ON;

    -- centerIds / centerNames: the mapped centers (dbo.DiscountApprovalCenterMapping), comma-separated
    SELECT d.discountApprovalId, d.discountApprovalName,
           CAST(d.isActive AS INT) AS isActive,
           m.centerIds, m.centerNames,
           d.createdBy, d.createdOn, d.lastModifiedBy, d.lastModifiedOn, d.uniqueId
    FROM dbo.DiscountApprovalMaster d
    OUTER APPLY (
        SELECT STRING_AGG(CAST(dm.centerId AS VARCHAR(10)), ',')
                   WITHIN GROUP (ORDER BY c.centerName) AS centerIds,
               STRING_AGG(CAST(c.centerName AS VARCHAR(MAX)), ', ')
                   WITHIN GROUP (ORDER BY c.centerName) AS centerNames
        FROM dbo.DiscountApprovalCenterMapping dm
        JOIN dbo.CenterMaster c ON c.centerId = dm.centerId
        WHERE dm.discountApprovalId = d.discountApprovalId
    ) m
    WHERE (@DiscountApprovalId IS NULL OR d.discountApprovalId = @DiscountApprovalId)
      AND (@CenterId IS NULL OR EXISTS (SELECT 1 FROM dbo.DiscountApprovalCenterMapping x
                                        WHERE x.discountApprovalId = d.discountApprovalId
                                          AND x.centerId = @CenterId))
      AND (@IsActive IS NULL OR d.isActive = @IsActive)
    ORDER BY d.discountApprovalName
    OPTION (RECOMPILE);
END
