using Microsoft.EntityFrameworkCore;
using SantaFarmaDemo.Core.Domain.Entities;

namespace SantaFarmaDemo.Core.Application.Interfaces.Context
{
    public interface ISAPDbContext
    {
        DbSet<SapEmployeeList> SapEmployeeLists { get; set; }
        DbSet<SapEmployeeListLog> SapEmployeeListLogs { get; set; }
    }
}
