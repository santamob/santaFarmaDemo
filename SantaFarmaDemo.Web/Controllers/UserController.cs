using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NToastNotify;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.DTOs.User;
using SantaFarmaDemo.Core.Application.Features.Auth.Command.Register;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllUserWithRole;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByUserId;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetUserRolesById;
using SantaFarmaDemo.Web.Consts;
using SantaFarmaDemo.Web.Services;

namespace SantaFarmaDemo.Web.Controllers
{
    public class UserController(IMediator mediator, RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, LanguageService languageService, IMapper mapper, IToastNotification toastNotification) : Controller
    {

        [Authorize(Roles = $"{RoleConsts.Admin}")]
        public async Task<IActionResult> Index()
        {
            var response = await mediator.Send(new GetAllUsersWithRoleRequest());
            return View(response);
        }
        [HttpGet]
        [Authorize(Roles = $"{RoleConsts.Admin}")]

        public async Task<IActionResult> Add()
        {
            var roles = await roleManager.Roles.ToListAsync();
            return View(new UserAddDto { Roles = roles });
        }
        [HttpPost]
        [Authorize(Roles = $"{RoleConsts.Admin}")]

        public async Task<IActionResult> Add(UserAddDto userAddDto)
        {
            ModelState.Clear();
            var request = mapper.Map<RegisterCommandRequest>(userAddDto);
            var roles = await roleManager.Roles.ToListAsync();

            var result = await mediator.Send(request);
            if (result.Success)
            {
                toastNotification.AddSuccessToastMessage(languageService.GetKey("AddUserSuccess").Value, new ToastrOptions { Title = languageService.GetKey("Success").Value });
                return RedirectToAction("Index", "User");
            }
            else
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error);
                return View(new UserAddDto { Roles = roles, SelectedRoles = userAddDto.SelectedRoles });

            }
        }
        [HttpGet]
        [Authorize(Roles = $"{RoleConsts.Admin}")]

        public async Task<IActionResult> Update(Guid id)
        {
            var user = await mediator.Send(new GetEmployeeByUserIdRequest { Id = id });
            var roles = await roleManager.Roles.ToListAsync();
            var selectedRoles = await mediator.Send(new GetUserRolesByIdRequest { Id = id });

            var map = mapper.Map<UserUpdateDto>(user);
            map.Roles = roles;
            map.SelectedRoles = selectedRoles;

            return View(map);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetEmployee([FromBody] UserAddDto query)
        {
            if (string.IsNullOrEmpty(query.Email))
            {
                return Json(new { success = false, title = languageService.GetKey("Warning").Value, message = languageService.GetKey("EmailCannotBeEmpty").Value });
            }
            else
            {
                var employee = await mediator.Send(new GetEmployeeByEmailFromSapRequest { Email = query.Email });
                if (employee != null)
                {
                    return Json(new
                    {
                        success = true,
                        name = employee.Vorna,
                        surname = employee.Nachn,
                        registrationNumber = employee.Pernr,
                        unit = employee.Orgtx,
                        position = employee.Plstx
                    });
                }
                else
                {
                    return Json(new { success = false, title = languageService.GetKey("Warning").Value, message = languageService.GetKey("EmployeeNotFound").Value });
                }
            }
        }
    }
}
