using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.CreateUser
{
    public record CreateUserCommandRequest(
     string Email,
     string Password,
     List<Guid>? SelectedRoles,
     bool IsLDAP) : IRequest<CreateUserCommandResponse>;
}
