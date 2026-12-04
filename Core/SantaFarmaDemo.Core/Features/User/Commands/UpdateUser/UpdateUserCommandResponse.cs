using SantaFarma.Architecture.Core.Application.Bases;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.UpdateUser
{
    public record UpdateUserCommandResponse() : IBaseResponse
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
