using AutoMapper;
using DMS.BLL.DTOs.Appointments;
using DMS.BLL.DTOs.Doctors;
using DMS.BLL.DTOs.Patients;
using DMS.DAL.Entities.Appointments;
using DMS.DAL.Entities.Doctors;
using DMS.DAL.Entities.Patients;

namespace DMS.PL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Appointment Mapping
            CreateMap<CreateAppointmentDTO, Appointment>()
                    .ForMember(dest => dest.Patient, opt => opt.Ignore())
                    .ForMember(dest => dest.PatientID, opt => opt.Ignore())
                    .ForMember(dest => dest.DoctorID, opt => opt.MapFrom(src => src.DoctorID))
                    .ForMember(dest => dest.EndTime, opt => opt.Ignore());

            CreateMap<Appointment, AppointmentDTO>()
                    .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.Name))
                    .ForMember(dest => dest.PatientPhone, opt => opt.MapFrom(src => src.Patient.PhoneNumber))
                    .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.Name))
                    .ForMember(dest => dest.DoctorSpecialization, opt => opt.MapFrom(src => src.Doctor.Specialization));

            #endregion

            #region Patient Mapping
            CreateMap<Patient, PatientDTO>()
                .ForMember(dest => dest.Name, otp => otp.MapFrom(src => src.Name))
                .ForMember(dest => dest.ID, otp => otp.MapFrom(src => src.ID))
                .ForMember(dest => dest.PhoneNumber, otp => otp.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.BirthDate, otp => otp.MapFrom(src => src.DateOfBirth)).ReverseMap();
            #endregion

            #region Doctor Mapping
            CreateMap<Doctor, DoctorDTO>().ReverseMap();
            #endregion
        }
    }
}
