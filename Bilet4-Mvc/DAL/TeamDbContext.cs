using Bilet4_Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet4_Mvc.DAL
{
    public class TeamDbContext : DbContext
    {
        public TeamDbContext(DbContextOptions<TeamDbContext> options) : base(options)
        {
        }
        public DbSet<Team> DewiTeam { get; set; }
    }
}
