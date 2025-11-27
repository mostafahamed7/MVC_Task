using AutoMapper;
using DMS.BLL.DTOs.Doctors;
using DMS.DAL.Entities.Doctors;
using Task.DAL.Presistance.UnitOfWork;

namespace DMS.BLL.Services.Doctors
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DoctorService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync()
        {
            var doctors = await _unitOfWork.GetRepository<Doctor, int>().GetAllAsync();
            var doctorsResult = _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
            return doctorsResult;
        }

        public async Task<DoctorDTO?> GetDoctorByIdAsync(int id)
        {
            var doctor = await _unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(id);
            var doctorResult = _mapper.Map<DoctorDTO>(doctor);
            return doctorResult;
        }
    }
}
