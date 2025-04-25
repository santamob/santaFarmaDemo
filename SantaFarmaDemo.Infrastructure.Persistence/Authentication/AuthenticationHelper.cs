using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.DTOs.User;
using SantaFarmaDemo.Core.Application.Features.Auth.Command.Register;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail;
using SantaFarmaDemo.Core.Application.Interfaces.Authentication;

namespace SantaFarmaDemo.Infrastructure.Persistence.Authentication
{
    public class AuthenticationHelper(IConfiguration configuration, IMediator mediator, SignInManager<AppUser> signInManager) : IAuthenticationHelper
    {
        public async Task<GetEmployeeByEmailFromSapResponse> GetSapUserAsync(string email)
        {
            return await mediator.Send(new GetEmployeeByEmailFromSapRequest { Email = email });
        }

        public async Task AutoRegisterUserAsync(GetEmployeeByEmailFromSapResponse sapUser, string email)
        {
            var defaultPassword = configuration.GetValue<string>("ProjectSettings:DefaultPassword") ?? "Sf12345**!";

            var registerCommandRequest = new RegisterCommandRequest
            {
                RegistrationNumber = sapUser.Pernr,
                Email = email,
                Password = defaultPassword,
                IsLDAP = true,
                LockoutEnabled = true
            };
            await mediator.Send(registerCommandRequest);
        }

        public async Task<bool> SignInWithPasswordAsync(AppUser user, UserLoginDto dto)
        {
            var result = await signInManager.PasswordSignInAsync(user, dto.Password, dto.RememberMe, lockoutOnFailure: true);
            return result.Succeeded;
        }
    }
}
