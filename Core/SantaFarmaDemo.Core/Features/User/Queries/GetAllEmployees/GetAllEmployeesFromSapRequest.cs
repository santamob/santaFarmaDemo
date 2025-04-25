using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllEmployees
{
    public class GetAllEmployeesFromSapRequest : IRequest<IList<GetAllEmployeesFromSapResponse>>
    {
    }
}
