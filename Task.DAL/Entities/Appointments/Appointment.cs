using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMS.DAL.Entities.Doctors;
using DMS.DAL.Entities.Patients;

namespace DMS.DAL.Entities.Appointments
{
    public class Appointment : ModelBase<int>
    {
        public int ID { get; set; }

        public DateTime AppointmentDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
        public int VisitLength { get; set; } = 30;

        [ForeignKey("Patient")]
        public int PatientID { get; set; }
        public Patient Patient { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorID { get; set; }
        public Doctor Doctor { get; set; }
    }
}
