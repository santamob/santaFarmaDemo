using AutoMapper;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.DTOs.User;
using SantaFarmaDemo.Core.Application.Features.Auth.Command.Register;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllEmployees;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllUserWithRole;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail;
using SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeLogByEmail;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.AutoMapper.User
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDto, AppUser>().ReverseMap();
            CreateMap<UserAddDto, AppUser>().ReverseMap();
            CreateMap<UserUpdateDto, AppUser>().ReverseMap();
            CreateMap<UserUpdateDto, UserDto>().ReverseMap();
            CreateMap<AppUser, UserProfileDto>().ReverseMap();
            CreateMap<GetEmployeeByEmailFromSapResponse, SapEmployeeList>().ReverseMap();
            CreateMap<GetEmployeeLogByEmailFromSapResponse, SapEmployeeListLog>().ReverseMap();
            CreateMap<AppUser, RegisterCommandRequest>().ReverseMap();
            CreateMap<UserAddDto, RegisterCommandRequest>().ReverseMap();
            CreateMap<AppUser, GetAllUsersWithRoleResponse>().ReverseMap();
            CreateMap<UserDto, GetAllUsersWithRoleResponse>().ReverseMap();
            CreateMap<SapEmployeeList, GetAllEmployeesFromSapResponse>().ReverseMap();
        }
    }
}
