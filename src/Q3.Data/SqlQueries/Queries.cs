namespace WC.Data.SqlQueries
{
    public static class Queries
    {
        public const string GetHangfireStats = @"
                    WITH JobExecution AS
                    (
                        SELECT 
                            j.Id AS JobId,
                    
                            RIGHT(
                                LEFT(
                                    JSON_VALUE(j.InvocationData, '$.Type'),
                                    CHARINDEX(',', JSON_VALUE(j.InvocationData, '$.Type') + ',') - 1
                                ),
                                CHARINDEX(
                                    '.',
                                    REVERSE(
                                        LEFT(
                                            JSON_VALUE(j.InvocationData, '$.Type'),
                                            CHARINDEX(',', JSON_VALUE(j.InvocationData, '$.Type') + ',') - 1
                                        )
                                    )
                                ) - 1
                            ) AS JobName,
                    
                            MIN(CASE WHEN s.Name = 'Processing' THEN s.CreatedAt END) AS StartTime,
                            MAX(CASE WHEN s.Name IN ('Succeeded','Failed') THEN s.CreatedAt END) AS EndTime,
                            MAX(CASE WHEN s.Name IN ('Succeeded','Failed') THEN s.Name END) AS Status
                    
                        FROM [HangFire].[Job] j
                        JOIN [HangFire].[State] s ON j.Id = s.JobId
                        WHERE s.CreatedAt >= DATEADD(DAY, -1, CAST(GETUTCDATE() AS DATE))
                        AND s.CreatedAt <  CAST(GETUTCDATE() AS DATE)

                        GROUP BY 
                            j.Id,
                            JSON_VALUE(j.InvocationData, '$.Type')
                    )
                    SELECT
                        JobName + ' (' + CAST(COUNT(*) AS VARCHAR) + ')' AS JobName,
                        MAX(StartTime) AS StartTime,
                        MAX(EndTime) AS EndTime,
                        MAX(Status) AS Status
                    FROM JobExecution
                    WHERE JobName IN ('JobSyncJob', 'EmployeeSyncJob', 'RoleSyncJob', 'JobEmployeeTimeSheet', 'AutoArchiveJob')
                    GROUP BY JobName
                    ORDER BY StartTime DESC;
                    ";
    }
}
