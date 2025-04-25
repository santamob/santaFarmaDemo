using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SantaFarma.Architecture.Core.Application.Bases;
using SantaFarma.Architecture.Core.Application.Interfaces.UnitOfWorks;
using SantaFarmaDemo.Core.Application.Interfaces.Context;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetAllEmployees
{
    public class GetAllEmployeesFromSapHandler :
     BaseHandler<ISAPDbContext, GetAllEmployeesFromSapHandler>,
     IRequestHandler<GetAllEmployeesFromSapRequest, IList<GetAllEmployeesFromSapResponse>>
    {
        public GetAllEmployeesFromSapHandler(
            IUnitOfWork<ISAPDbContext> unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<GetAllEmployeesFromSapHandler> logger)
            : base(unitOfWork, mapper, httpContextAccessor, logger)
        {
        }

        public async Task<IList<GetAllEmployeesFromSapResponse>> Handle(
            GetAllEmployeesFromSapRequest request,
            CancellationToken cancellationToken)
        {
            var sapEmployees = await UnitOfWork.GetAppReadRepository<SapEmployeeList>().GetAllAsync();
            return Mapper.Map<List<GetAllEmployeesFromSapResponse>>(sapEmployees);
        }
    }
}
