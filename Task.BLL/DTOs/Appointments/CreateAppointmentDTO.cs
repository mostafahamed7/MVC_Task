using System.ComponentModel.DataAnnotations;

namespace DMS.BLL.DTOs.Appointments
{
    public record CreateAppointmentDTO
    {
        [Required(ErrorMessage = "Patient Name is Required")]
        [Display(Name = "Patient Name")]
        public string PatientName { get; init; }
        public DateTime BirthDate { get; init; }
        public string PhoneNumber { get; init; }
        public int DoctorID { get; init; }
        public DateTime AppointmentDate { get; init; }
        public TimeSpan StartTime { get; init; }
        public int VisitLength { get; init; } = 30;
        public int EndTime { get; init; }
    }
}
