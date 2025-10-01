using Microsoft.EntityFrameworkCore;
using Task_Hospital_1.dataModel;

namespace Task_Hospital_1.dataAccess
{
    public class ApplicationDbContext:DbContext
    {
        public DbSet<Doctor>Doctors { get; set; }
        public DbSet<Patient>Patients { get; set; }
        public DbSet<Appointment>Appointments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=TaskHospital1;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;MultiSubnetFailover=False");
        }
    }
}
