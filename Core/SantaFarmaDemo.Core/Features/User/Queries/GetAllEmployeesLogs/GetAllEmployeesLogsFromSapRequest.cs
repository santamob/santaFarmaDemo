using MediatR;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllEmployeesLogs
{
    public class GetAllEmployeesLogsFromSapRequest : IRequest<IList<GetAllEmployeesLogsFromSapResponse>>
    {
    }
}
