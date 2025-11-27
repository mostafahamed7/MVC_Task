using DMS.DAL.Entities;
using DMS.DAL.Entities.Schedules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Task.DAL.Presistance.Data.Configrations
{
    public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasKey(ds => ds.ID);

            builder.Property(ds => ds.Days)
                   .HasConversion(
                    s => s.ToString(),
                    s => Enum.Parse<Days>(s)
                   );
            builder.Property(ds => ds.StartTime).HasComputedColumnSql("GETDATE()").IsRequired();
            builder.Property(ds => ds.EndTime).HasComputedColumnSql("GETDATE()").IsRequired();
        }
    }
}
