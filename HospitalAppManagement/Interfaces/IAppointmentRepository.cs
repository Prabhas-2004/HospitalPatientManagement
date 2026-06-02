using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Interfaces
{
    public interface IAppointmentRepository
    {
        Task BookAppointmentAsync(Appointment appointment);

        Task CancelAppointmentAsync(int appointmentId);

        Task<List<Appointment>> GetUpcomingAppointmentsAsync();

        Task<List<Appointment>> GetAppointmentsByDoctorAsync(int doctorId);
    }
}