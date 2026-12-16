using Microsoft.EntityFrameworkCore;
using NewLifeHospital.DAL.Model;

namespace NewLifeHospital.DAL.Data
{
    public class PatientInfoDbContext : DbContext
    {
        public PatientInfoDbContext(DbContextOptions<PatientInfoDbContext> options) : base(options) { }

        public DbSet<PatientInfoDetail> PatientInfo { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Server=AZ-LKM-DNET-002;Database=NewLifeHospital_HonsDB;Trusted_Connection=True;TrustServerCertificate=True");
        //    }
        //}
    }
}
