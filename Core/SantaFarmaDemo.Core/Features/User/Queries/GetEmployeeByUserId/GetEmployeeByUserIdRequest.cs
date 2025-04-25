using MediatR;
using SantaFarmaDemo.Core.Application.DTOs.User;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByUserId
{
    public class GetEmployeeByUserIdRequest : IRequest<UserDto>
    {
        public Guid Id { get; set; }
    }
}
