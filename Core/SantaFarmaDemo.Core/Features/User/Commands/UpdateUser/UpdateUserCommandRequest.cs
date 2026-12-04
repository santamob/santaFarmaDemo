using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.UpdateUser
{
    public record UpdateUserCommandRequest(
     Guid Id,
     string Password,
     List<Guid>? SelectedRoles,
     bool IsLDAP) : IRequest<UpdateUserCommandResponse>;
}
