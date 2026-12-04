using AutoMapper;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.Features.User.Commands.CreateUser;
using SantaFarmaDemo.Core.Application.Features.User.Commands.UpdateUser;
using SantaFarmaDemo.Core.Application.Features.User.Dtos;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllEmployees;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllUserWithRole;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByUserId;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeLogByEmail;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.Common.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDto, AppUser>().ReverseMap();
            CreateMap<UserCreateDto, AppUser>().ReverseMap();
            CreateMap<GetEmployeeByEmailFromSapResponse, SapEmployeeList>().ReverseMap();
            CreateMap<GetEmployeeLogByEmailFromSapResponse, SapEmployeeListLog>().ReverseMap();
            CreateMap<AppUser, GetAllUsersWithRoleResponse>().ReverseMap();
            CreateMap<UserDto, GetAllUsersWithRoleResponse>().ReverseMap();
            CreateMap<SapEmployeeList, GetAllEmployeesFromSapResponse>().ReverseMap();
            CreateMap<CreateUserCommandRequest, UserCreateDto>().ReverseMap();
            CreateMap<UpdateUserCommandRequest, UserUpdateDto>().ReverseMap();
            CreateMap<GetEmployeeByUserIdResponse, UserUpdateDto>().ReverseMap();
            CreateMap<GetEmployeeByUserIdResponse, UserDto>().ReverseMap();
        }
    }
}
