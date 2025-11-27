using DMS.BLL.DTOs.Doctors;
using DMS.DAL.Entities.Doctors;
using System.ComponentModel.DataAnnotations;

namespace DMS.PL.ViewModels
{
    public class CreateAppointmentViewModel
    {
        // Patient Data
        [Required(ErrorMessage = "Patient Name is Requierd")]
        public string PatientName { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        [Required(ErrorMessage = "Phone Number is Requierd")]
        public string PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        // Appointment Data
        [Required(ErrorMessage = "Doctor is required")]
        [Display(Name = "Doctor")]
        public int DoctorID { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Start Time is required")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        // Show Available Slots & Doctors
        public IEnumerable<TimeSpan> AvailableSlots { get; set; } = new List<TimeSpan>();
        public IEnumerable<DoctorDTO> Doctors { get; set; } = new List<DoctorDTO>();


    }
}
