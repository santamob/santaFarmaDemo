using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetUserRolesById
{
    public class GetUserRolesByIdRequest : IRequest<List<Guid>>
    {
        public Guid Id { get; set; }
    }
}
