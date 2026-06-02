namespace HospitalAppointmentAPI.Models
{
    public class DuplicateBookingDto
    {
        public string PatientName { get; set; }

        public string DoctorName { get; set; }

        public DateTime AppointmentDate { get; set; }

        public int BookingCount { get; set; }
    }
}