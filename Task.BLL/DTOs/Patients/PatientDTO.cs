using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DMS.BLL.DTOs.Patients
{
    public record PatientDTO
    {
        [Required(ErrorMessage = "Name is Required")]
        public string Name { get; init; }

        public int ID { get; init; }

        [DataType(DataType.Date)]
        [Display(Name = "Birth Date")]
        public DateTime BirthDate { get; init; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; init; }
    }
}
