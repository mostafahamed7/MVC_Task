using AutoMapper;
using DMS.BLL.DTOs.Patients;
using DMS.DAL.Entities.Patients;
using Task.DAL.Presistance.UnitOfWork;

namespace DMS.BLL.Services.Patients
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PatientService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Patient> AddPatientAsync(PatientDTO dto)
        {
            var patient = _mapper.Map<Patient>(dto);
            await _unitOfWork.GetRepository<Patient, int>().AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();
            return patient;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllPatientsAsync()
        {
            var patients = await _unitOfWork.GetRepository<Patient, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<PatientDTO>>(patients);
        }

        public async Task<PatientDTO?> GetPatientByIdAsync(int id)
        {
            var patient = await _unitOfWork.GetRepository<Patient, int>().GetByIdAsync(id);
            return patient == null ? null : _mapper.Map<PatientDTO>(patient);
        }
    }
}
