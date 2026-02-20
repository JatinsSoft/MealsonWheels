using WC.Data.Command.Dto;
using WC.Data.Command.Dto.Job;
using WC.Data.Query.Dto.Admin;

namespace WC.Data.Command.IRepository.ERP
{
    public interface IJobSyncRepository
    {
        Task<(SharepointJobResponse Response, List<string> Skipped)> SynchronizeJobAsync(List<JobDto> jobs, string documentLibraryPath, string relativePath, string systemUser, CancellationToken cancellationToken);

        Task<bool> UpdateSharePointStatusForJob(string jobCode, CancellationToken cancellationToken);

        Task<string> GetJobAssignmentIdByJob(string jobcode, CancellationToken cancellationToken);
        Task<List<string>> GetRnQPillarEmailsByBusinessUnit(string businessUnitName, CancellationToken cancellationToken);
        Task<List<string>> GetQrmgEmails(CancellationToken cancellationToken);
        Task<List<BusinessUnitEmailDto>> GetBusinessUnitsAsync(CancellationToken cancellationToken);
        Task<string> GetDmsNumber(string jobId, CancellationToken cancellationToken);
        Task<bool> SaveJobSyncFailure(string jobId, string jobCode, string reason, bool? isJobCommit, bool? isJobMemberCommit, bool? isSharepointSynced, CancellationToken cancellationToken);
        Task<bool> SaveJobSyncSuccess(string jobId, string jobCode, bool isJobCommit, bool isJobMemberCommit, bool isSharepointSynced, CancellationToken cancellationToken, string dmsNumber = "");
    }

}
