using WC.Data.Query.Dto.Job;
using WC.Data.Query.Entities;

namespace WC.Data.Query.IRepository
{
    public interface IJobQueryRepository
    {
        public Task<JobCodeDetailsDto> GetJobCodeDetails(int jobId, CancellationToken cancellationToken);
        public Task<List<GetCommentDto>> GetJobComments(int jobId, int sectionId, int loggedInUserId, CancellationToken cancellationToken);
        public Task<ViewDocumentDetailsResponseDto?> GetDocumentDetailsAsync(int jobId, int sectionId, int? subsectionId, CancellationToken ct);
        Task<FinalDeclarationStatusCheckResponseDto> GetFinalDeclarationStatusAsync(int jobId,int loggedInUserId, int userRoleId, CancellationToken cancellationToken);
        Task<GetSignOffDetailsResponseDto?> GetSignOffDetailsAsync(int jobId, int sectionId, string type, CancellationToken cancellationToken);
        Task<List<string>> GetSubSectionNames(CancellationToken cancellationToken);
        Task<List<GetClientResponseDto>> GetAllClientsAsync(CancellationToken cancellationToken);
        Task<List<GetJobCodeDto>> GetJobCodesByClientAsync(string clientName, int loggedinUserId, int loggedInUserRoleId , CancellationToken cancellationToken);
        Task<List<Job>> GetAllJobs(CancellationToken cancellationToken);
        Task<List<RoleInformationDto>> GetHistoricalRoles(string erpEmployeeId, CancellationToken ct);
    }
}
