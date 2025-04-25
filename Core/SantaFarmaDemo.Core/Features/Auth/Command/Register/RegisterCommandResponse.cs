using SantaFarma.Architecture.Core.Application.Bases;

namespace SantaFarmaDemo.Core.Application.Features.Auth.Command.Register
{
    public class RegisterCommandResponse : BaseResponse
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
