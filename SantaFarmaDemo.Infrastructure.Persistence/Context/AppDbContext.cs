using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SantaFarma.Architecture.Core.Domain.Entities;
using SantaFarma.Architecture.Infrastructure.Persistence.Context;
using SantaFarmaDemo.Core.Application.Interfaces.Context;
using System.Reflection;

namespace SantaFarmaDemo.Infrastructure.Persistence.Context
{
    public class AppDbContext : BaseDbContext<AppDbContext>, IAppDbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}