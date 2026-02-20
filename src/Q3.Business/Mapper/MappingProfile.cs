using AutoMapper;

using WC.Business.CommandHandlers.Commands;
using WC.Business.Query.Queries;
using WC.Data.Command.Dto;
using WC.Data.Command.Dto.Job;
using WC.Data.Command.Entities;
using WC.Data.Query.Dto.Admin;
using WC.Data.Query.Dto.Job;
using WC.Data.Query.Dto.Team;
using WC.Shared.DTO;
using WC.Shared.DTO.Admin;
using WC.Shared.DTO.Erp;
using WC.Shared.DTO.Files;
using WC.Shared.DTO.Job;

using WC.Shared.DTO.Team;

namespace WC.Business.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<WC.Data.Query.Entities.BusinessUnit, BusinessUnitDto>();
            CreateMap<WC.Data.Query.Entities.DocumentSection, SectionDto>();

            CreateMap<UploadFilesRequestDto, UploadFilesCommand>();
            CreateMap<DeleteFilesRequestDto, DeleteFilesCommand>();
            CreateMap<DownloadFileRequestDto, DownloadFileQuery>();
            CreateMap<DownloadAllFilesRequestDto, DownloadAllFilesQuery>();
            CreateMap<User, UserSearchResultDto>();

            CreateMap<WC.Data.Query.Dto.Admin.UserRoleViewDto, WC.Shared.DTO.Admin.UserRoleViewDto>();
            CreateMap<WC.Data.Query.Dto.Admin.UserRoleListDto, WC.Shared.DTO.Admin.UserRoleListDto>();
            CreateMap<WC.Data.Query.Admin.GuidanceContentDto, WC.Shared.DTO.Admin.GuidanceContentDto>();
            CreateMap<WC.Data.Query.Dto.User.UserPermissionDto, WC.Shared.DTO.User.UserPermissionDto>();
            CreateMap<WC.Data.Query.Dto.User.UserRolesDto, WC.Shared.DTO.User.UserRolesDto>();
            CreateMap<WC.Data.Query.Dto.User.UserRolesPermissionsDto, WC.Shared.DTO.User.UserRolesPermissionsDto>();
            CreateMap<WC.Data.Query.Dto.Job.JobCodeDetailsDto, WC.Shared.DTO.Job.JobCodeDetailsDto>();
            CreateMap<AddCommentCommand, WC.Data.Command.Entities.Comment>()
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.LoggedInUserId));
            CreateMap<CommentDto, AddCommentCommand>().ReverseMap();
            CreateMap<SaveJobSectionDescriptionDto, SaveDescriptionCommand>();
            CreateMap<ViewDocumentDetailsRequestDto, ViewDocumentDetailsQuery>();
            CreateMap<WC.Data.Query.Dto.Job.GetCommentDto, WC.Shared.DTO.Job.GetCommentDto>();
            CreateMap<WC.Data.Query.Dto.Job.ViewDocumentDetailsResponseDto, WC.Shared.DTO.Job.ViewDocumentDetailsResponseDto>();
            CreateMap<WC.Data.Query.Dto.Job.DocumentDetailsDto, WC.Shared.DTO.Job.DocumentDetailsDto>();
            CreateMap<SignOffRequestDto, AddSignOffCommand>();
            CreateMap<AddSignOffCommand, SignOff>()
                                                    .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.CurrentUserRoleId))
                                                    .ForMember(dest => dest.SignedBy, opt => opt.MapFrom(src => src.LoggedInUserId))
                                                    .ForMember(dest => dest.SignedAt, opt => opt.Ignore());
            CreateMap<FinalDeclarationCommand, Data.Command.Entities.Job>();
            CreateMap<FinalDeclarationRequestDto, FinalDeclarationCommand>();
            CreateMap<ChangeTeamMemberStatusRequestDto, ChangeTeamMemberStatusCommand>();

            CreateMap<SaveUserWithRoleRequestDto, SaveUserWithRoleCommand>();
            CreateMap<ChangeUserStatusRequestDto, ChangeUserStatusCommand>();
            CreateMap<FinalDeclarationStatusCheckRequestDto, FinalDeclarationStatusCheckQuery>();
            CreateMap<WC.Data.Query.Dto.Job.FinalDeclarationStatusCheckResponseDto, WC.Shared.DTO.Job.FinalDeclarationStatusCheckResponseDto>();
            CreateMap<WC.Data.Query.Dto.Job.SectionValidationStatusDto, WC.Shared.DTO.Job.SectionValidationStatusDto>();

            CreateMap<GetJobMembersRequestDto, GetJobMembersQuery>();
            CreateMap<JobRequestTeams, GetJobMembersQuery>();
            CreateMap<WC.Shared.DTO.Admin.AdminUserListRequestDto, GetUserRoleListQuery>();
            CreateMap<GetUserRoleListQuery, WC.Data.Query.Dto.Admin.AdminUserListRequestDto>();
            CreateMap<GetJobMembersQuery, WC.Data.DTO.Job.GetJobMembersRequestDto>();
            CreateMap<AddTeamMemberRequestDto, AddTeamMemberCommand>();
            CreateMap<EditTeamMemberRequestDto, EditTeamMemberCommand>();
            CreateMap<AddTeamMemberCommand, JobMember>();
            CreateMap<AuditDocumentCommand, AuditLog>();
            CreateMap<AdminAuditLogGuidanceContentCommand, AdminAuditLogGuidanceContent>();
            CreateMap<AdminAuditLogUsersCommand, AdminAuditLogUser>();
            CreateMap<AuditTeamCommand, TeamAccessAuditLog>();
            CreateMap<GetJobMembersRequestDto, GetActionHistoryQuery>();
            CreateMap<TeamActionHistoryResponse, TeamActionHistoryDto>();
            CreateMap<WC.Data.Query.Dto.Team.JobMemberDto, WC.Shared.DTO.Job.JobMemberDto>();


            CreateMap<WC.Shared.DTO.Dashboard.QrmgDashboardRequestDto, QrmgDashboardQuery>();
            CreateMap<QrmgDashboardQuery, WC.Data.Query.Dto.Dashboard.QrmgDashboardRequestDto>();
            CreateMap<WC.Data.Query.Dto.Dashboard.QrmgDashboardResponseDto, WC.Shared.DTO.Dashboard.QrmgDashboardResponseDto>();


            CreateMap<WC.Data.Query.Dto.Team.GetJobMemberDetailsResponseDto, WC.Shared.DTO.Team.GetJobMemberDetailsResponseDto>();
            CreateMap<WC.Shared.DTO.Team.GetJobMemberDetailsRequestDto, GetJobMemberDetailsQuery>();

            // DTO → Command
            CreateMap<DeliverableInterimSectionSignOffRequestDto, AddDeliverableInterimSectionSignOffCommand>();

            // Command → Entity
            CreateMap<AddDeliverableInterimSectionSignOffCommand, DeliverableInterimSectionSignOff>()
                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.CurrentUserRoleId))
                .ForMember(dest => dest.SignedBy, opt => opt.MapFrom(src => src.LoggedInUserId))
                .ForMember(dest => dest.SignedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());

            /* 
             * Engaegment Dashboard mappings
             */
            CreateMap<WC.Shared.DTO.Dashboard.EngagementDashboardRequestDto, EngagementDashboardQuery>();
            CreateMap<EngagementDashboardQuery, WC.Data.Query.Dto.Dashboard.EngagementDashboardRequestDto>();
            CreateMap<WC.Data.Query.Dto.Dashboard.EngagementDashboardResponseDto, WC.Shared.DTO.Dashboard.EngagementDashboardResponseDto>();

            /* 
             * PillarLeader Dashboard  mappings
             */
            CreateMap<WC.Shared.DTO.Dashboard.PillarLeaderDashboardRequestDto, PillarLeaderDashboardQuery>();
            CreateMap<PillarLeaderDashboardQuery, WC.Data.Query.Dto.Dashboard.PillarLeaderDashboardRequestDto>();
            CreateMap<WC.Data.Query.Dto.Dashboard.PillarLeaderDashboardResponseDto, WC.Shared.DTO.Dashboard.PillarLeaderDashboardResponseDto>();
            /* 
             * Archive Dashboard  mappings
             */

            CreateMap<ArchiveDashboardQuery, WC.Data.Query.Dto.Dashboard.ArchiveDashboardRequestDto>();
            CreateMap<WC.Shared.DTO.Dashboard.ArchiveDashboardRequestDto, WC.Data.Query.Dto.Dashboard.ArchiveDashboardRequestDto>();
            CreateMap<WC.Shared.DTO.Dashboard.ArchiveDashboardRequestDto, ArchiveDashboardQuery>();
            CreateMap<WC.Data.Query.Dto.Dashboard.ArchiveDashboardResponseDto, WC.Shared.DTO.Dashboard.ArchiveDashboardResponseDto>();


            CreateMap<ReopenRequestDecisionDto, ReopenRequestDecisionCommand>();
            CreateMap<ReopenRequestCreateDto, CreateReopenRequestCommand>();

            CreateMap<JobStatusRequestDto, JobStatusQuery>();

            /*
             * Pagination mappings
             */
            CreateMap<WC.Data.Query.Dto.Pagination.PaginationInformationDto, WC.Shared.DTO.Pagination.PaginationInformationDto>();
            CreateMap<GetSignOffDetailsRequestDto, GetSignOffDetailsQuery>();
            CreateMap<WC.Data.Query.Dto.Job.SignerInfoDto, WC.Shared.DTO.Job.SignerInfoDto>();

            CreateMap<WC.Data.Query.Dto.Job.SignOffDetailsDto, WC.Shared.DTO.Job.SignOffDetailsDto>()
                .ForMember(dest => dest.Ep, opt => opt.MapFrom(src => src.Ep))
                .ForMember(dest => dest.El, opt => opt.MapFrom(src => src.El))
                .ForMember(dest => dest.Eqr, opt => opt.MapFrom(src => src.Eqr));

            CreateMap<WC.Data.Query.Dto.Job.GetSignOffDetailsResponseDto, WC.Shared.DTO.Job.GetSignOffDetailsResponseDto>()
                .ForMember(dest => dest.SignOffDetails, opt => opt.MapFrom(src => src.SignOffDetails))
                .ReverseMap();


            CreateMap<WC.Shared.DTO.Job.Job, JobDto>().ReverseMap();
            /*
            * Client Mappings
            */
            CreateMap<WC.Data.Query.Dto.Job.GetClientResponseDto, WC.Shared.DTO.Job.GetClientResponseDto>();
            CreateMap<WC.Data.Query.Dto.Job.GetJobCodeDto, WC.Shared.DTO.Job.GetJobCodeDto>();



            CreateMap<WC.Shared.DTO.Job.CreateDmsRequestDto, WC.Business.CommandHandlers.Commands.CreateDmsCommand>()

           .ForMember(dest => dest.LoggedInUserId, opt => opt.Ignore());

            CreateMap<Data.Command.Dto.Job.CreateDmsRequestDto, CreateDmsCommand>()
                .ForMember(dest => dest.JobId, opt => opt.MapFrom(src => src.JobId))
                .ForMember(dest => dest.LoggedInUserId, opt => opt.Ignore());

            // Command -> Repository entity
            CreateMap<CreateDmsCommand, Data.Command.Repository.Dmsrepositories>()
                .ForMember(dest => dest.Dmsnumber, opt => opt.Ignore())
                .ForMember(dest => dest.JobId, opt => opt.MapFrom(src => src.JobId))
                .ForMember(dest => dest.ArchivedAt, opt => opt.Ignore());



            CreateMap<UserRole, JobMember>()
          .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
          .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.RoleId))
          .ForMember(dest => dest.BusinessUnitId, opt => opt.MapFrom(src => src.BusinessUnitId.GetValueOrDefault(0)))
          .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
          .ForMember(dest => dest.JobId, opt => opt.Ignore())
          .ForMember(dest => dest.Remark, opt => opt.Ignore())
          .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
          .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
          .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
          .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            // mapping for HistoricalJob -> Job

            CreateMap<HistoricalJob, Data.Command.Entities.Job>()
                 .ForMember(dest => dest.JobId, opt => opt.MapFrom(src => src.JobId))
                 .ForMember(dest => dest.Erpstatus, opt => opt.MapFrom(src => src.Erpstatus))
                 .ForMember(dest => dest.JobFee, opt => opt.MapFrom(src =>
                     src.JobFee.HasValue ? (int?)Convert.ToInt32(src.JobFee) : null))
                 .ForMember(dest => dest.IsHistorical, opt => opt.MapFrom(src => true));

            CreateMap<HistoricalJob, Data.Command.Entities.Job>()
    .ForMember(dest => dest.JobId, opt => opt.Ignore())
    .ForMember(dest => dest.BusinessUnitId, opt => opt.Ignore())
    .ForMember(dest => dest.ErpJobId, opt => opt.MapFrom(src => src.JobId)) // nullable OK
    .ForMember(dest => dest.JobCode, opt => opt.MapFrom(src => src.JobCode ?? string.Empty))
    .ForMember(dest => dest.JobName, opt => opt.MapFrom(src => src.JobName ?? string.Empty))
    .ForMember(dest => dest.Erpstatus, opt => opt.MapFrom(src => src.Erpstatus ?? ""))
    .ForMember(dest => dest.IsHistorical, opt => opt.MapFrom(_ => true))
    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt ?? DateTime.Now))
    .ForMember(dest => dest.IsSharepointStructureCreated, opt => opt.MapFrom(_ => true))
    .ForMember(dest => dest.IsReopened, opt => opt.MapFrom(_ => false));

            CreateMap<WC.Data.Command.Entities.Job, WC.Shared.DTO.Job.Job>();

            CreateMap<WC.Integration.ERP.Models.Response.EmployeeActualHours, WC.Data.Command.Dto.EmployeeActualHours>();
            CreateMap<WC.Integration.ERP.Models.Response.RoleSyncResponse,
                  WC.Data.Command.Dto.RoleUpdateDto>();

            CreateMap<WC.Integration.ERP.Models.Response.RoleTypesDto,
                      WC.Data.Command.Dto.RoleTypesDto>();

            CreateMap<WC.Integration.ERP.Models.Response.JobAccessRoleChangesDto,
                      WC.Data.Command.Dto.JobAccessRoleChangesDto>();
            CreateMap<RoleInformationDto, RoleInformation>();
            CreateMap<ReopenRequestDecisionEmailDto, ReopenRequestDecisionEmailCommand>();

            CreateMap<DeleteCommentRequestDto, DeleteCommentCommand>();

            CreateMap<WC.Shared.DTO.Job.EditCommentsRequestDto,
            WC.Business.CommandHandlers.Commands.EditCommentCommand>();

            CreateMap<WC.Shared.DTO.Job.EditCommentItemDto,
                      WC.Business.CommandHandlers.Commands.EditCommentItemDto>();

            CreateMap<WC.Shared.DTO.Job.EditCommentItemDto,
                      WC.Data.Command.Dto.EditCommentItemDto>();

            CreateMap<WC.Business.CommandHandlers.Commands.EditCommentCommand,
          WC.Data.Command.Dto.EditCommentRequestDto>();

            CreateMap<WC.Business.CommandHandlers.Commands.EditCommentItemDto,
                      WC.Data.Command.Dto.EditCommentItemDto>();

        }
    }
}
