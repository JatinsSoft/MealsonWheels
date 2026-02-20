using MediatR;
using WC.Data.Query.Dto.Admin;

namespace WC.Business.Query.Queries
{
    public class GetUserRoleByIdQuery : IRequest<UserRoleViewDto?>
    {
        public int UserRoleId { get; set; }
    }
}
