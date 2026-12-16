using Microsoft.EntityFrameworkCore;
using NewLifeHospital.DAL.Model;

namespace NewLifeHospital.DAL.Data
{
    public class PatientInfoDbContext : DbContext
    {
        public PatientInfoDbContext(DbContextOptions<PatientInfoDbContext> options) : base(options) { }

        public DbSet<PatientInfoDetail> PatientInfo { get; set; }
    }
}
