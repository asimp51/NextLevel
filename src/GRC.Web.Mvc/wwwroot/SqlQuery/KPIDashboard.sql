CREATE OR ALTER PROCEDURE [dbo].[KPIDashboard]
    @TenantId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        k.Id,
        k.KPIName,
        k.Description,
        ISNULL(kc.Name, '') AS Category,
        ISNULL(ou.DisplayName, '') AS Department,
        CASE k.Frequency
            WHEN 1 THEN 'Daily'
            WHEN 2 THEN 'Weekly'
            WHEN 3 THEN 'Monthly'
            WHEN 4 THEN 'Quarterly'
            WHEN 5 THEN 'Yearly'
            ELSE 'N/A'
        END AS Frequency,
        CASE
            WHEN k.Metric = 25 THEN ISNULL(k.MetricName, 'Other')
            WHEN k.Metric = 1 THEN '%'
            WHEN k.Metric = 2 THEN '$'
            WHEN k.Metric = 3 THEN N'€'
            WHEN k.Metric = 4 THEN N'£'
            WHEN k.Metric = 5 THEN N'¥'
            ELSE ISNULL(k.MetricName, '')
        END AS Metric,
        ISNULL(u.Name + ' ' + u.Surname, '') AS AssignedTo,
        latestEntry.DataValue AS ActualValue,
        k.TargetValue,
        k.StartValue,
        CASE
            WHEN k.TargetValue IS NOT NULL AND k.TargetValue != 0
            THEN CAST((ISNULL(latestEntry.DataValue, 0) / k.TargetValue) * 100 AS DECIMAL(18,2))
            ELSE NULL
        END AS [Percentage],
        CASE
            WHEN k.TargetValue IS NULL OR k.TargetValue = 0 THEN 'N/A'
            WHEN k.Direction = 1 THEN -- Higher is better
                CASE
                    WHEN ISNULL(latestEntry.DataValue, 0) >= k.TargetValue THEN 'Green'
                    WHEN ISNULL(latestEntry.DataValue, 0) >= k.TargetValue * ISNULL(k.RAG02, 70) / 100 THEN 'Amber'
                    ELSE 'Red'
                END
            WHEN k.Direction = 2 THEN -- Lower is better
                CASE
                    WHEN ISNULL(latestEntry.DataValue, 0) <= k.TargetValue THEN 'Green'
                    WHEN ISNULL(latestEntry.DataValue, 0) <= k.TargetValue * (2 - ISNULL(k.RAG02, 70) / 100) THEN 'Amber'
                    ELSE 'Red'
                END
            ELSE 'N/A'
        END AS RAGStatus,
        CASE k.Direction
            WHEN 1 THEN 'Higher is Better'
            WHEN 2 THEN 'Lower is Better'
            ELSE 'N/A'
        END AS Direction,
        CASE k.[Status]
            WHEN 1 THEN 'Active'
            WHEN 2 THEN 'Inactive'
            WHEN 3 THEN 'Archived'
            ELSE 'Active'
        END AS [Status],
        latestEntry.EntryDate AS LastUpdated,
        k.CreationTime AS CreationDate
    FROM KPIs k
    LEFT JOIN KPICategories kc ON k.KPICategoryId = kc.Id AND kc.IsDeleted = 0
    LEFT JOIN AbpOrganizationUnits ou ON k.OrganizationUnitId = ou.Id
    LEFT JOIN AbpUsers u ON k.AssignedTo = u.Id
    OUTER APPLY (
        SELECT TOP 1 e.DataValue, e.EntryDate
        FROM KPIEntries e
        WHERE e.KPIId = k.Id AND e.IsDeleted = 0
        ORDER BY e.EntryDate DESC
    ) latestEntry
    WHERE k.TenantId = @TenantId
      AND k.IsDeleted = 0
    ORDER BY k.KPIName
END
