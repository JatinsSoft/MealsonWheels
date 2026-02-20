using MediatR;

using WC.Shared.Command.Abstractions;
using WC.Shared.DTO.Job;
using WC.Shared.OperationResult;


namespace WC.Business.Query.Queries
{
    public record JobDetailsQuery : IRequest<ServiceOperationResult<JobCodeDetailsDto>>
    {
        public int JobId { get; set; }
    }

    public class JobCommentsQuery : BaseCommand, IRequest<ServiceOperationResult<List<GetCommentDto>>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
    }

    public record ViewDocumentDetailsQuery : IRequest<ServiceOperationResult<ViewDocumentDetailsResponseDto>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
    }


    public class FinalDeclarationStatusCheckQuery : BaseCommand, IRequest<ServiceOperationResult<FinalDeclarationStatusCheckResponseDto>>
    {
        public int JobId { get; set; }

    }

    public class GetSignOffDetailsQuery : IRequest<ServiceOperationResult<GetSignOffDetailsResponseDto>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public string Type { get; set; }
    }

    public record JobDetailsByJobCodeQuery : IRequest<ServiceOperationResult<JobCodeDetailsDto>>
    {
        public string JobCode { get; set;}
    }

    public class GetJobCodesByClientQuery : BaseCommand, IRequest<ServiceOperationResult<List<GetJobCodeDto>>>
    {
        public string ClientName { get; set; } = string.Empty;
    }

    public record GetClientsQuery : IRequest<ServiceOperationResult<List<GetClientResponseDto>>>;
}
