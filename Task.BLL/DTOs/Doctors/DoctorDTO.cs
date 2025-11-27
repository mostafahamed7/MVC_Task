namespace DMS.BLL.DTOs.Doctors
{
    public record DoctorDTO
    {
        public int ID { get; init; }
        public string Name { get; init; }
        public string Specialization { get; init; }
    }
}
