namespace HospitalAppointmentAPI.Models
{
    public class AppointmentSummaryDto
    {
        public string PatientName { get; set; }

        public string DoctorName { get; set; }

        public string Specialization { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; }

        public decimal ConsultationFee { get; set; }
    }
}