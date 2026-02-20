using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.Dto.Admin;
using WC.Data.Query.IRepository;

namespace WC.Business.Query.Handlers
{
    public class GetUserRoleByUserIdHandler : IRequestHandler<GetUserRoleByIdQuery, UserRoleViewDto?>
    {
        private readonly IAdminQueryRepository _repository;

        public GetUserRoleByUserIdHandler(IAdminQueryRepository repository)
        {
            _repository = repository;
        }

        public async Task<UserRoleViewDto?> Handle(GetUserRoleByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetUserRoleByUserRoleIdAsync(request.UserRoleId, cancellationToken);
        }
    }
}
