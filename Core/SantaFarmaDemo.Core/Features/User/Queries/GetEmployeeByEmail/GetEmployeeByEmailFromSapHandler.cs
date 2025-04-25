using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SantaFarma.Architecture.Core.Application.Bases;
using SantaFarma.Architecture.Core.Application.Interfaces.UnitOfWorks;
using SantaFarmaDemo.Core.Application.Interfaces.Context;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetEmployeeByEmail
{
    public class GetEmployeeByEmailFromSapHandler(
        IUnitOfWork<ISAPDbContext> unitOfWork,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor,
        ILogger<GetEmployeeByEmailFromSapHandler> logger) :
        BaseHandler<ISAPDbContext, GetEmployeeByEmailFromSapHandler>(unitOfWork, mapper, httpContextAccessor, logger),
        IRequestHandler<GetEmployeeByEmailFromSapRequest, GetEmployeeByEmailFromSapResponse>
    {
        public async Task<GetEmployeeByEmailFromSapResponse> Handle(
            GetEmployeeByEmailFromSapRequest request,
            CancellationToken cancellationToken)
        {
            var sapEmployee = await UnitOfWork.GetAppReadRepository<SapEmployeeList>()
                .GetAsync(e => e.Mail == request.Email);

            return Mapper.Map<GetEmployeeByEmailFromSapResponse>(sapEmployee);
        }
    }
}