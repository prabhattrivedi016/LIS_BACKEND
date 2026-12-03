-- dbo.SequenceMaster.fyFormat now holds the selected FY value ('26-27', '2027' or '')
-- instead of its pattern ('YY-YY', 'YYYY'). Converts rows saved with a pattern, using the
-- financial year (April to March) of the row's createdOn. Safe to run more than once.

;WITH fy AS
(
    SELECT sequenceId,
           CASE WHEN MONTH(createdOn) >= 4 THEN YEAR(createdOn) ELSE YEAR(createdOn) - 1 END AS startYear
    FROM dbo.SequenceMaster
    WHERE fyFormat IN ('YY-YY', 'YYYY')
)
UPDATE s SET
    fyFormat = CASE s.fyFormat
                   WHEN 'YY-YY' THEN RIGHT(CAST(fy.startYear AS VARCHAR(4)), 2) + '-'
                                   + RIGHT(CAST(fy.startYear + 1 AS VARCHAR(4)), 2)
                   ELSE CAST(fy.startYear + 1 AS VARCHAR(4))
               END
FROM dbo.SequenceMaster s
JOIN fy ON fy.sequenceId = s.sequenceId;
GO
