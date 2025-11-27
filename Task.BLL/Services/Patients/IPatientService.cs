using DMS.BLL.DTOs.Patients;
using DMS.DAL.Entities.Patients;

namespace DMS.BLL.Services.Patients
{
    public interface IPatientService
    {
        Task<PatientDTO?> GetPatientByIdAsync(int id);
        Task<IEnumerable<PatientDTO>> GetAllPatientsAsync();
        Task<Patient> AddPatientAsync(PatientDTO dto);
    }
}
