using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMS.DAL.Entities.Appointments;
using DMS.DAL.Entities.Clinics;
using DMS.DAL.Entities.Schedules;

namespace DMS.DAL.Entities.Doctors
{
    public class Doctor : ModelBase<int>
    {
        public string Name { get; set; }
        public string Specialization { get; set; }
        public int ClinicID { get; set; }
        public Clinic Clinic { get; set; }

        public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
