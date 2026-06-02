namespace HospitalAppointmentAPI.Models
{
    public class Doctor
    {
        //public int DoctorId { get; set; }

        public string DoctorCode { get; set; }

        public string FullName { get; set; }

        public string Specialization { get; set; }

        public string PhoneNumber { get; set; }

        public decimal ConsultationFee { get; set; }

        public bool IsAvailable { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}