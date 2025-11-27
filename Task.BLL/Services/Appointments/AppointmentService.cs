using AutoMapper;
using DMS.BLL.DTOs.Appointments;
using DMS.BLL.DTOs.Patients;
using DMS.BLL.Services.Patients;
using DMS.DAL.Entities.Appointments;
using DMS.DAL.Entities.Doctors;
using DMS.DAL.Presistance.Data;
using Microsoft.EntityFrameworkCore;
using Task.DAL.Presistance.UnitOfWork;

namespace DMS.BLL.Services.Appointments
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPatientService _patientService;
        private readonly ApplicationDbContext _dbContext;
        private const int DefaultVisitLength = 30;

        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper, IPatientService patientService, ApplicationDbContext dbContext)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _patientService = patientService;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TimeSpan>> GetAvailableSlotsAsync(int doctorId, DateTime date)
        {
            var startHour = 4;
            var endHour = 8;
            var slotLength = TimeSpan.FromMinutes(30);

            var allSlots = new List<TimeSpan>();
            for (int hour = startHour; hour < endHour; hour++)
            {
                allSlots.Add(TimeSpan.FromHours(hour));
                allSlots.Add(TimeSpan.FromHours(hour) + slotLength);
            }

            var appointments = await _unitOfWork.GetRepository<Appointment, int>().GetAllAsync();
            var bookedSlots = appointments.Where(a => a.DoctorID == doctorId && a.AppointmentDate.Date == date.Date)
                                          .Select(a => a.StartTime)
                                          .ToList();

            var availableSlots = allSlots.Except(bookedSlots).ToList();
            return availableSlots;
        }

        public async Task<IEnumerable<AppointmentDTO>> GetAllAppointmentsAsync(DateTime? date = null, int? doctorId = null)
        {
            var appointmentsQuery = await _unitOfWork.GetRepository<Appointment, int>().GetAllAsync();

            if (date.HasValue)
                appointmentsQuery = appointmentsQuery.Where(a => a.AppointmentDate.Date == date.Value.Date);

            if (doctorId.HasValue)
                appointmentsQuery = appointmentsQuery.Where(a => a.DoctorID == doctorId.Value);

            var appointmentResult = new List<AppointmentDTO>();

            foreach (var appointment in appointmentsQuery)
            {
                var doctor = await _unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(appointment.DoctorID);
                var patient = await _patientService.GetPatientByIdAsync(appointment.PatientID);
                var appointmentDTO = new AppointmentDTO
                {
                    ID = appointment.ID,
                    DoctorName = doctor.Name,
                    DoctorSpecialization = doctor.Specialization,
                    PatientName = patient.Name,
                    PatientPhone = patient.PhoneNumber,
                    AppointmentDate = appointment.AppointmentDate,
                    StartTime = appointment.StartTime,
                    EndTime = appointment.EndTime,
                    VisitLength = appointment.VisitLength
                };
                appointmentResult.Add(appointmentDTO);
            }
            return appointmentResult;
        }

        public async Task<AppointmentDTO> AddAppointment(CreateAppointmentDTO dto)
        {
            var patient = await _patientService.AddPatientAsync(new PatientDTO
            {
                Name = dto.PatientName,
                BirthDate = dto.BirthDate,
                PhoneNumber = dto.PhoneNumber
            });

            var appointment = new Appointment
            {
                AppointmentDate = dto.AppointmentDate,
                StartTime = dto.StartTime,
                DoctorID = dto.DoctorID,
                PatientID = patient.ID,
                VisitLength = DefaultVisitLength,
                EndTime = dto.StartTime.Add(TimeSpan.FromMinutes(DefaultVisitLength))
            };

            await _unitOfWork.GetRepository<Appointment, int>().AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<AppointmentDTO>(appointment);
        }

        public async Task<AppointmentDTO?> GetAppointmentByIdAsync(int id)
        {
            //var appointment = await _unitOfWork.GetRepository<Appointment, int>().GetByIdAsync(id);
            //return appointment == null ? null : _mapper.Map<AppointmentDTO>(appointment);
            var appointment = await _dbContext.Appointments
                                              .Include(a => a.Patient)
                                              .Include(a => a.Doctor)
                                              .FirstOrDefaultAsync(a => a.ID == id);

            if (appointment == null)
                return null;

            return _mapper.Map<AppointmentDTO>(appointment);
        }


        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var appointment = await _unitOfWork.GetRepository<Appointment, int>().GetByIdAsync(id);

            if (appointment == null)
                return false;

            _unitOfWork.GetRepository<Appointment, int>().Delete(appointment);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
