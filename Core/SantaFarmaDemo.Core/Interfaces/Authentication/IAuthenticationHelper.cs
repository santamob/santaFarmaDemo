using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.Features.User.Dtos;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail;

namespace SantaFarmaDemo.Core.Application.Interfaces.Authentication
{
    public interface IAuthenticationHelper
    {
        Task<GetEmployeeByEmailFromSapResponse> GetSapUserAsync(string email);
        Task AutoRegisterUserAsync(GetEmployeeByEmailFromSapResponse sapUser, string email);
        Task<bool> SignInWithPasswordAsync(AppUser user, UserLoginDto dto);
    }
}
