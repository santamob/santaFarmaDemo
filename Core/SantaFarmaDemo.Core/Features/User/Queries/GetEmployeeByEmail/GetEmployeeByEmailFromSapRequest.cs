using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail
{
    public class GetEmployeeByEmailFromSapRequest : IRequest<GetEmployeeByEmailFromSapResponse>
    {
        public string Email { get; set; }
    }
}
