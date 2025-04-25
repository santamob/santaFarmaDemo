using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SantaFarma.Architecture.Core.Application.Bases;
using SantaFarma.Architecture.Core.Application.Interfaces.UnitOfWorks;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.Features.Auth.Rules;
using SantaFarmaDemo.Core.Application.Interfaces.Context;

namespace SantaFarmaDemo.Core.Application.Features.Auth.Command.Register
{
    public class RegisterCommandHandler(
        AuthRules authRules,
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        IMapper mapper,
        IUnitOfWork<ISAPDbContext> unitOfWork,
        IHttpContextAccessor httpContextAccessor,
        ILogger<RegisterCommandHandler> logger) :
        BaseHandler<ISAPDbContext, RegisterCommandHandler>(unitOfWork, mapper, httpContextAccessor, logger),
        IRequestHandler<RegisterCommandRequest, RegisterCommandResponse>
    {
        public async Task<RegisterCommandResponse> Handle(
     RegisterCommandRequest request,
     CancellationToken cancellationToken)
        {
            var response = new RegisterCommandResponse();

            var validator = new RegisterCommandValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                response.Success = false;
                foreach (var error in validationResult.Errors)
                {
                    response.Errors.Add(error.ErrorMessage);
                }
                return response;
            }

            var user = await userManager.FindByEmailAsync(request.Email);
            var userShouldNotBeExistResult = await authRules.UserShouldNotBeExist(user);
            if (!userShouldNotBeExistResult.IsSuccess)
            {
                response.Success = false;
                response.Errors.Add(userShouldNotBeExistResult.ErrorMessage!);
                return response;
            }

            AppUser newUser = mapper.Map<AppUser>(request);
            newUser.UserName = request.Email;
            newUser.SecurityStamp = Guid.NewGuid().ToString();
            newUser.CreatedDate = DateTime.Now;
            newUser.CreatedIp = httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString()!;

            IdentityResult result = await userManager.CreateAsync(newUser, request.Password);
            response.Success = result.Succeeded;

            if (response.Success && request.SelectedRoles != null)
            {
                foreach (var role in request.SelectedRoles)
                {
                    var findRole = await roleManager.FindByIdAsync(role.ToString());
                    if (findRole != null)
                    {
                        await userManager.AddToRoleAsync(newUser, findRole.Name);
                    }
                }
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    response.Errors.Add(error.Description);
                }
            }

            return response;
        }
    }
}