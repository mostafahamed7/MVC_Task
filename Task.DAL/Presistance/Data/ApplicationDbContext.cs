using DMS.DAL.Entities.Appointments;
using DMS.DAL.Entities.Clinics;
using DMS.DAL.Entities.Doctors;
using DMS.DAL.Entities.Patients;
using DMS.DAL.Entities.Schedules;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DMS.DAL.Presistance.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Clinic>().HasData(
                new Clinic { ID = 1, Name = "Healthy Life Clinic",}
            );

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { ID = 1, Name = "Mostafa Hamed", Specialization = "Cardiologist", ClinicID = 1 },
                new Doctor { ID = 2, Name = "Ahemd Hamed", Specialization = "Dermatologist", ClinicID = 1 },
                new Doctor { ID = 3, Name = "Mahmoud Hamed", Specialization = "Dentist", ClinicID = 1 },
                new Doctor { ID = 4, Name = "Youssef Hamed", Specialization = "Pediatrician", ClinicID = 1 }
            );

            modelBuilder.Entity<Patient>().HasData(
                new Patient { ID = 1, Name = "Ali Ali", PhoneNumber = "01114123748", DateOfBirth = new DateTime(1990, 1, 1) },
                new Patient { ID = 2, Name = "Ebrahim Ebrahim", PhoneNumber = "0102127487", DateOfBirth = new DateTime(2003, 6, 8) }
                );
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment { ID = 1, AppointmentDate = DateTime.Today.AddDays(1), StartTime = new TimeSpan(8, 0, 0), PatientID = 1, DoctorID = 1 },
                new Appointment { ID = 2, AppointmentDate = DateTime.Today.AddDays(2), StartTime = new TimeSpan(10, 0, 0),  PatientID = 2, DoctorID = 2 }
                );
        }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        }
}
