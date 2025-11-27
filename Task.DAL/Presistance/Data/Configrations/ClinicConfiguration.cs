using DMS.DAL.Entities.Clinics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Task.DAL.Presistance.Data.Configrations
{
    public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.HasKey(c => c.ID);

            builder.Property(c => c.Name).HasMaxLength(100).IsRequired();

            builder.HasMany(c => c.Doctors)
                     .WithOne(d => d.Clinic)
                     .HasForeignKey(d => d.ClinicID)
                     .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
