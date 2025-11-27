using DMS.DAL.Entities.Doctors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Task.DAL.Presistance.Data.Configrations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.ID);

            builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Specialization).HasMaxLength(100).IsRequired();

            builder.HasOne(d => d.Clinic)
                   .WithMany(c => c.Doctors)
                   .HasForeignKey(d => d.ClinicID)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(d => d.Schedules)
                     .WithOne(s => s.Doctor)
                     .HasForeignKey(s => s.DoctorID)
                     .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
