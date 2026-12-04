CREATE OR ALTER PROCEDURE dbo.usp_DeletePrintSetting
    @Kind VARCHAR(20),   -- doctorSignature | letterHead | footerRemark | nablLogo
    @Id   INT
AS
BEGIN
    SET NOCOUNT ON;
    -- deletes one Print Settings row; returns RowsAffected (0 = not found or unknown kind)
    IF @Kind = 'doctorSignature' DELETE FROM dbo.DoctorSignatureMaster WHERE signatureId = @Id;
    ELSE IF @Kind = 'letterHead' DELETE FROM dbo.LetterHeadMaster WHERE letterHeadId = @Id;
    ELSE IF @Kind = 'footerRemark' DELETE FROM dbo.ReportFooterRemarkMaster WHERE remarkId = @Id;
    ELSE IF @Kind = 'nablLogo' DELETE FROM dbo.NablLogoMapping WHERE nablId = @Id;
    SELECT @@ROWCOUNT AS RowsAffected;
END
