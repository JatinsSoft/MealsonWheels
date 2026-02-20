using MediatR;

using WC.Shared.Command.Abstractions;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class UpdateGuidanceContentCommand : BaseCommand, IRequest<ServiceOperationResult<string>>
    {
        public int BusinessUnitId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
