using DMS.BLL.DTOs.Doctors;

namespace DMS.BLL.Services.Doctors
{
    public interface IDoctorService
    {
        public Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync();
        public Task<DoctorDTO?> GetDoctorByIdAsync(int id);
    }
}
