using Microsoft.EntityFrameworkCore.Storage;
using WC.Data.Command.Dto;
using WC.Data.Command.Dto.Job;
using WC.Data.Command.Entities;

namespace WC.Data.Command.IRepository
{
    public interface IJobCommandRepository    {
        Task<bool> SaveDescriptionAsync(int jobId, int sectionId, string description, CancellationToken ct);
        Task<bool> AddCommentAsync(Comment comment, CancellationToken ct);
        Task<(bool IsSuccess, int RoleId)> AddSignOffAsync(SignOff signOff, CancellationToken cancellationToken);
        Task<bool> CloseJobAsync(int jobId, int sectionId, CancellationToken ct);
        Task<bool> UpdateFinalDeclarationAsync(Job job, CancellationToken cancellationToken);
        Task DeactivateSignOffsAsync(int jobId, int sectionId, CancellationToken ct);
        Task<JobReopenRequest?> GetByJobIdAsync(int jobId, CancellationToken ct);
        Task<Job?> GetJobAsync(int jobId, CancellationToken ct);
        Task<int?> GetUserRoleIdAsync(int userId, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
        Task UpdateJobStatusToOpenAsync(int jobId, int modifiedByUserId, CancellationToken ct);
      
        Task<bool> UpdateReopenRequestAsync(JobReopenRequest reopenReq,  string rejectionReason,short actionTypeId,int modifiedBy, CancellationToken ct);

        Task<bool> AddReopenRequestAsync(JobReopenRequest request, CancellationToken ct);

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct);

        Task<(string? epEmail, List<string> allEmails)> GetJobMembersEmailsAsync(int jobId, CancellationToken ct);
        Task<string?> ExtractFirstNameFromEmail(string email, CancellationToken ct);
        Task DeactivateDocumentLevelSignOffsAsync(int documentId, CancellationToken ct);

        Task<(bool IsSuccess, int RoleId)> AddDeliverableInterimSectionSignOffAsync(
        DeliverableInterimSectionSignOff signOff, CancellationToken cancellationToken);
        Task<List<string>> GetRnQEmailsAsync(int jobId, CancellationToken ct);
        Task<(string ErpJobId, string BusinessUnitName)> GetErpJobIdAndBusinessUnitNameAsync(int jobId);

        Task<HistoricalJob?> GetHistoricalJobByIdAsync(int historicalJobId, CancellationToken ct);
        Task<(bool IsSuccess, Job Job, string BuName)> InsertJobFromHistoricalAsync(Job job, CancellationToken ct);   
        Task<IEnumerable<JobMemberInfo>> GetHistoricalMembersAsync(int jobId, int buId, CancellationToken ct);
        Task<bool> InsertJobMembersAsync(int historicalId, int jobId, int buId, int createdBy, CancellationToken ct);
        Task DoJobSectionMappingsAsync(int jobId, string jobCode, string businessUnit, string basePath, CancellationToken cancellationToken);
        Task<bool> CreateDMSNumberAsync(int jobId, CancellationToken cancellationToken);
        Task<List<string>> GetJobMemberEmailsAsync(int jobId, CancellationToken ct);
        Task<List<string>> GetEmailsByUserIdsAsync(List<int> userIds, CancellationToken cancellationToken);

        Task<List<string>> GetRnQPillarEmailsByBusinessUnit(string businessUnitName, CancellationToken cancellationToken);
        Task<List<string>> GetQrmgEmails(CancellationToken cancellationToken);
        Task<bool> MarkHistoricalJobDmsCreatedAsync(int historicalJobId, CancellationToken ct);
        Task<(bool IsValid, string ErrorMessage)> ValidateDmsCreationAsync(int historicalJobId, int currentUserId, CancellationToken ct);
        Task<bool> CreateSupplementSectionAsync(JobSectionMapping jobSectionMapping, CancellationToken ct);
        Task<(List<string> Ep, List<string> El, List<string> Eqr)> GetJobRoleEmailsAsync(int jobId, CancellationToken ct);
        Task<int> GetBusinessUnitIdByNameAsync(string? buName, CancellationToken cancellationToken);
        Task<bool> DeleteCommentAsync(int JobId, int SectionId, int CommentId, int loggedInUserId, CancellationToken ct);
        Task<bool> EditCommentAsync(EditCommentRequestDto request, CancellationToken ct);
        Task<bool> SaveReopenDecisionEmail(int jobId, DateTime Expiry, string ecncryptedToken, CancellationToken ct);
        Task<string> GetReOpenDecisionToken(string encryptedToken, CancellationToken ct);
        Task<bool> DeleteReOpenDecisionToken(int JobId, CancellationToken ct);

    }
}
