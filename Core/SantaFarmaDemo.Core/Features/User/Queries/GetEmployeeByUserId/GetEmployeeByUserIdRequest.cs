using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByUserId
{
    public class GetEmployeeByUserIdRequest : IRequest<GetEmployeeByUserIdResponse>
    {
        public Guid Id { get; set; }
    }
}
