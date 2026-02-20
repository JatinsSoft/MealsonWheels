using MediatR;
using System.Reflection;
using WC.Data.Command.Dto.Job;
using WC.Shared.Command.Abstractions;
using WC.Shared.DTO.Job;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class SaveDescriptionCommand : IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class AddCommentCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? ParentCommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
    }

    public class AddSignOffCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public DateTime SignedAt { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty;
    }

    public class FinalDeclarationCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public DateTime? DraftDeliverableDate { get; set; }
        public DateTime? FinalDeliverableDate { get; set; }
    }
    public class CreateDmsCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }              
    }


    public class ReopenRequestDecisionCommand : BaseCommand, IRequest<ServiceOperationResult<ReopenDecisionResultDto>>
    {
        public int JobId { get; set; }
        public bool IsApproved { get; set; }
        public string? RejectionReason { get; set; }

    }

    public class AddDeliverableInterimSectionSignOffCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int DocumentId { get; set; }
        public DateTime SignedAt { get; set; } = DateTime.Now;
    }


    public class CreateReopenRequestCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public string ReopenReason { get; set; }

    }

    public class DeleteCommentCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int CommentId { get; set; }
    }

    public class EditCommentCommand: BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int CommentId { get; set; }
        public List<EditCommentItemDto> Items { get; set; } = new List<EditCommentItemDto>();
    }

  
    public class EditCommentItemDto
    {
        public int CommentId { get; set; }
        public string? CommentText { get; set; }
    }
    public class ReopenRequestDecisionEmailCommand : BaseCommand, IRequest<ServiceOperationResult<ReopenDecisionResultDto>>
    {
        public string Token { get; set; }
        public string? RejectionReason { get; set; }

    }

}
