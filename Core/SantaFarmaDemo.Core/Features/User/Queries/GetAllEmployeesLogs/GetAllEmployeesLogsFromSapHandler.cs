using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SantaFarma.Architecture.Core.Application.Bases;
using SantaFarma.Architecture.Core.Application.Interfaces.UnitOfWorks;
using SantaFarmaDemo.Core.Application.Interfaces.Context;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllEmployeesLogs
{
    public class GetAllEmployeesLogsFromSapHandler(
        IUnitOfWork<ISAPDbContext> unitOfWork,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor,
        ILogger<GetAllEmployeesLogsFromSapHandler> logger) :
        BaseHandler<ISAPDbContext, GetAllEmployeesLogsFromSapHandler>(unitOfWork, mapper, httpContextAccessor, logger),
        IRequestHandler<GetAllEmployeesLogsFromSapRequest, IList<GetAllEmployeesLogsFromSapResponse>>
    {
        public async Task<IList<GetAllEmployeesLogsFromSapResponse>> Handle(
            GetAllEmployeesLogsFromSapRequest request,
            CancellationToken cancellationToken)
        {
            var sapEmployees = await UnitOfWork.GetAppReadRepository<SapEmployeeListLog>().GetAllAsync();
            return Mapper.Map<List<GetAllEmployeesLogsFromSapResponse>>(sapEmployees);
        }
    }
}