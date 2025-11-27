namespace DMS.BLL.DTOs.Appointments
{
    public record AppointmentDTO
    {
        public int ID { get; init; }
        public int DoctorID { get; init; }
        public int PatientID { get; init; }
        public string DoctorName { get; init; }
        public string DoctorSpecialization { get; init; }
        public string PatientPhone { get; init; }
        public string PatientName { get; init; }
        public DateTime AppointmentDate { get; init; }
        public TimeSpan StartTime { get; init; }
        public TimeSpan EndTime { get; init; }
        public int VisitLength { get; init; } = 30;
    }
}
