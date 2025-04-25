using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SantaFarma.Architecture.Core.Application.Bases;
using SantaFarma.Architecture.Core.Application.Interfaces.UnitOfWorks;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarmaDemo.Core.Application.Interfaces.Context;

namespace SantaFarmaDemo.Core.Application.Features.User.Queries.GetUserRolesById
{
    public class GetUserRolesByIdHandler(IUnitOfWork<IAppDbContext> unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, ILogger<GetUserRolesByIdHandler> logger) : BaseHandler<IAppDbContext, GetUserRolesByIdHandler>(unitOfWork, mapper, httpContextAccessor, logger), IRequestHandler<GetUserRolesByIdRequest, List<Guid>>
    {
        public async Task<List<Guid>> Handle(GetUserRolesByIdRequest request, CancellationToken cancellationToken)
        {
            var roles = await unitOfWork.GetAppReadRepository<AppUserRole>()
            .GetAllAsync(x => x.UserId == request.Id);

            return roles.Select(x => x.RoleId).ToList();
        }
    }
}
