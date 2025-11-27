using DMS.DAL.Entities.Patients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Task.DAL.Presistance.Data.Configrations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.ID);

            builder.Property(p => p.Name).HasColumnType("varchar(50)").IsRequired();
            builder.Property(p => p.PhoneNumber).HasMaxLength(11);
            builder.Property(p => p.DateOfBirth).HasColumnType("date");

        }
    }
}
