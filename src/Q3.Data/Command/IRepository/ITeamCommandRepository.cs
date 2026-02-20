using WC.Data.Command.Entities;

using static WC.Data.Command.Repository.TeamCommandRepository;
namespace WC.Data.Command.IRepository
{
    public interface ITeamCommandRepository
    {

        Task<(MappingResult mapping, int result, JobMember JobMember)> ChangeTeamMemberStatusAsync(int jobMemberId, bool isActive, int updateBy, CancellationToken cancellationToken);

        Task<(MappingResult mapping, int result, int JobMemberId)> AddTeamMemberAsync(JobMember teamMember, CancellationToken cancellationToken);

        Task<(MappingResult mapping, int result, JobMember JobMember)> UpdateTeamMemberAsync(int jobMemberId, int? newRoleId, string? remark, int updatedBy, CancellationToken cancellationToken);
        Task<(bool IsValid, string? ErrorMessage)> ValidateAddRoleAsync(int jobId, int roleId, int? jobMemberId = null, int? userId = null, CancellationToken cancellationToken = default);
        Task<JobMember?> GetJobMemberByIdAsync(int jobMemberId, CancellationToken cancellationToken);
        Task<(bool isValid, string errorMsg)> ValidateEditTeamMemberAsync(int jobMemberId, int newRoleId, int userId, int jobId, int loggedInUser, CancellationToken cancellationToken);
        Task<(bool isValid, string errorMsg)> ValidateChangeStatusAsync(int jobMemberId, bool isActive, int loggedInUser, CancellationToken ct);
        Task<string?> GetUserNameByIdAsync(int userId, CancellationToken cancellationToken);
    }

}
