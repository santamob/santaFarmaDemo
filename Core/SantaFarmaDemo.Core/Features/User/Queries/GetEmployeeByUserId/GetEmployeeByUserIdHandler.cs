using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SantaFarma.Architecture.Core.Application.Bases;
using SantaFarma.Architecture.Core.Application.Interfaces.UnitOfWorks;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.DTOs.User;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeLogByEmail;
using SantaFarmaDemo.Core.Application.Interfaces.Context;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByUserId
{
    public class GetEmployeeByUserIdHandler(
        IUnitOfWork<ISAPDbContext> unitOfWork,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor,
        ILogger<GetEmployeeByUserIdHandler> logger,
        UserManager<AppUser> userManager,
        IMediator mediator) : BaseHandler<ISAPDbContext, GetEmployeeByUserIdHandler>(unitOfWork, mapper, httpContextAccessor, logger), IRequestHandler<GetEmployeeByUserIdRequest, UserDto>
    {
        public async Task<UserDto> Handle(GetEmployeeByUserIdRequest request, CancellationToken cancellationToken)
        {
            UserDto userDto = new UserDto();
            AppUser appUser = await userManager.FindByIdAsync(request.Id.ToString());
            if (appUser is not null)
            {
                userDto = mapper.Map<UserDto>(appUser);

                SapEmployeeList sapEmployee = new SapEmployeeList();
                var GetEmployeeByEmailFromSapResponse = await mediator.Send(new GetEmployeeByEmailFromSapRequest { Email = appUser.Email });
                sapEmployee = mapper.Map<SapEmployeeList>(GetEmployeeByEmailFromSapResponse);

                if (sapEmployee is not null)
                {
                    //Aktif Personel
                    userDto.FirstName = sapEmployee.Vorna;
                    userDto.LastName = sapEmployee.Nachn;
                    userDto.Position = sapEmployee.Plstx;
                    userDto.Unit = sapEmployee.Orgtx;
                    userDto.LockoutEnabled = false;
                }
                else
                {
                    SapEmployeeListLog sapEmployeeLog = new SapEmployeeListLog();
                    var getEmployeeLogByEmailFromSapResponse = await mediator.Send(new GetEmployeeLogByEmailFromSapRequest { Email = appUser.Email });
                    sapEmployeeLog = mapper.Map<SapEmployeeListLog>(getEmployeeLogByEmailFromSapResponse);

                    if (sapEmployeeLog is not null)
                    {
                        //Pasif Personel
                        userDto.FirstName = sapEmployeeLog.Vorna;
                        userDto.LastName = sapEmployeeLog.Nachn;
                        userDto.Position = sapEmployeeLog.Plstx;
                        userDto.Unit = sapEmployeeLog.Orgtx;
                        userDto.LockoutEnabled = true;
                    }
                }
            }
            return userDto;
        }
    }

}
