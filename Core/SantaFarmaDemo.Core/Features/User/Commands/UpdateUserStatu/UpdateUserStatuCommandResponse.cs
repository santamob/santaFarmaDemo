using SantaFarma.Architecture.Core.Application.Bases;

namespace SantaFarmaDemo.Core.Application.Features.User.Commands.UpdateUserStatu
{
    public record UpdateUserStatuCommandResponse : IBaseResponse
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
