using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeLogByEmail
{
    public class GetEmployeeLogByEmailFromSapRequest : IRequest<GetEmployeeLogByEmailFromSapResponse>
    {
        public string Email { get; set; }
    }
}
