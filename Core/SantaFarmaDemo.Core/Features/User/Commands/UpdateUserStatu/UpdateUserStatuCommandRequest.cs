using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.UpdateUserStatu
{
    public record UpdateUserStatuCommandRequest
    (
      Guid UserId,
      bool IsActive
    ) : IRequest<UpdateUserStatuCommandResponse>;
}
