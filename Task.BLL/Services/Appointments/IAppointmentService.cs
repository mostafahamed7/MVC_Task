using DMS.BLL.DTOs.Appointments;
using TaskType = System.Threading.Tasks.Task;

namespace DMS.BLL.Services.Appointments
{
    public interface IAppointmentService
    {
        public Task<AppointmentDTO> AddAppointment(CreateAppointmentDTO createAppointmentDTO);
        public Task<IEnumerable<AppointmentDTO>> GetAllAppointmentsAsync(DateTime? date = null, int? doctorId = null);
        public Task<IEnumerable<TimeSpan>> GetAvailableSlotsAsync(int doctorId, DateTime date);
        public Task<AppointmentDTO> GetAppointmentByIdAsync(int id);
        Task<bool> DeleteAppointmentAsync(int id);
    }
}
