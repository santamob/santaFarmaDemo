using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.Auth.Command.Register
{
    public class RegisterCommandRequest : IRequest<RegisterCommandResponse>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string CreatedIp { get; set; }
        public List<Guid> SelectedRoles { get; set; }
        public int RegistrationNumber { get; set; }
        public bool IsLDAP { get; set; }
        public bool LockoutEnabled { get; set; }
    }
}