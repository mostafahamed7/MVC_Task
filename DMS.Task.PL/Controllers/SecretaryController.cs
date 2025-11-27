using DMS.BLL.DTOs.Appointments;
using DMS.BLL.DTOs.Doctors;
using DMS.BLL.DTOs.Patients;
using DMS.BLL.Services.Appointments;
using DMS.BLL.Services.Doctors;
using DMS.BLL.Services.Patients;
using DMS.DAL.Entities.Appointments;
using DMS.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Task.DAL.Presistance.UnitOfWork;

namespace DMS.PL.Controllers
{
    public class SecretaryController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IUnitOfWork _unitOfWork;

        public SecretaryController(
            IDoctorService doctorService,
            IAppointmentService appointmentService,
            IPatientService patientService,
            IUnitOfWork unitOfWork
            )
        {
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _patientService = patientService;
            _unitOfWork = unitOfWork;
        }

        // GET: Appointments Grid
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return View(appointments);
        }

        // GET: Create Appointment Page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateAppointmentViewModel
            {
                Doctors = (await _doctorService.GetAllDoctorsAsync())?.ToList() ?? new List<DoctorDTO>(),
                AppointmentDate = DateTime.Today,
                AvailableSlots = new List<TimeSpan>()
            };

            return View(viewModel);
        }

        // POST: Create Appointment
        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentViewModel createModel)
        {
            if (!ModelState.IsValid)
            {
                createModel.Doctors = await _doctorService.GetAllDoctorsAsync();
                createModel.AvailableSlots = createModel.DoctorID > 0
                    ? await _appointmentService.GetAvailableSlotsAsync(createModel.DoctorID, createModel.AppointmentDate)
                    : Enumerable.Empty<TimeSpan>();
                return View(createModel);
            }

            // 1- Create Patient
            var patient = await _patientService.AddPatientAsync(new PatientDTO
            {
                Name = createModel.PatientName,
                BirthDate = createModel.DateOfBirth,
                PhoneNumber = createModel.PhoneNumber
            });

            // 2- Create Appointment
            await _appointmentService.AddAppointment(new CreateAppointmentDTO
            {
                PatientName = patient.Name,
                DoctorID = createModel.DoctorID,
                PhoneNumber = patient.PhoneNumber,
                AppointmentDate = createModel.AppointmentDate,
                StartTime = createModel.StartTime,
                EndTime = (int)(createModel.StartTime.TotalMinutes + 30),

            });

            TempData["Success"] = "Appointment created successfully!";
            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(int doctorId, DateTime date)
        {
            if (doctorId <= 0)
                return Json(Enumerable.Empty<TimeSpan>());

            var freeSlots = await _appointmentService.GetAvailableSlotsAsync(doctorId, date);
            return Json(freeSlots);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return NotFound();

            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var isDeleted = await _appointmentService.DeleteAppointmentAsync(id);

            if (!isDeleted)
                return NotFound();

            TempData["Success"] = "Appointment deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
