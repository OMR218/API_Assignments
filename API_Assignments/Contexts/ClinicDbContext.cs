using API_Assignments.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Reflection;

namespace API_Assignments.Contexts
{
    //Primary Constructor
    public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
    {
        //public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        //{

        //}
        public DbSet<Clinic> Clinics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
