namespace HospitalAppointmentAPI.Models
{
    public class DoctorAppointmentCountDto
    {
        public int DoctorId { get; set; }

        public string DoctorName { get; set; }

        public int AppointmentCount { get; set; }
    }
}