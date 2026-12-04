using SantaFarma.Architecture.Core.Application.Bases;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.CreateUser
{
    public record CreateUserCommandResponse() : IBaseResponse
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
