using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllUserWithRole
{
    public class GetAllUsersWithRoleRequest : IRequest<IList<GetAllUsersWithRoleResponse>>
    {
    }
}
