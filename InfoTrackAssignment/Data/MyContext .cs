using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace InfoTrackAssignment.Data
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }

        public DbSet<Solicitor> Solicitors { get; set; }
    }
}
