namespace HospitalAppointmentAPI.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; }
        public DateTime? CancellationTime { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        // Extra Domain Logic
        public bool IsUpcoming
        {
            get
            {
                return AppointmentDate > DateTime.Now;
            }
        }
        // Formatted Date
        public string FormattedAppointmentDate
        {
            get
            {
                return AppointmentDate
                    .ToString("dd MMM yyyy hh:mm tt");
            }
        }
    }
}