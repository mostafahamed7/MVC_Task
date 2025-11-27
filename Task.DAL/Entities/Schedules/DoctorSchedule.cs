using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMS.DAL.Entities.Doctors;

namespace DMS.DAL.Entities.Schedules
{
    public class DoctorSchedule : ModelBase<int>
    {
        public int DoctorID { get; set; }
        public Doctor Doctor { get; set; }

        public Days Days { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
