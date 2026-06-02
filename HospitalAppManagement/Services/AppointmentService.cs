using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Services
{
    public class AppointmentService
    {
        private readonly IAppointmentRepository
            _appointmentRepository;

        public AppointmentService(
            IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository =
                appointmentRepository;
        }

        public async Task BookAppointmentAsync(
            Appointment appointment)
        {
            if (appointment.PatientId <= 0)
                throw new Exception("Invalid Patient Id.");

            if (appointment.DoctorId <= 0)
                throw new Exception("Invalid Doctor Id.");

            if (appointment.AppointmentDate < DateTime.Now)
                throw new Exception(
                    "Appointment Date cannot be in the past.");

            await _appointmentRepository
                .BookAppointmentAsync(appointment);
        }

        public async Task CancelAppointmentAsync(
            int appointmentId)
        {
            if (appointmentId <= 0)
                throw new Exception(
                    "Invalid Appointment Id.");

            await _appointmentRepository
                .CancelAppointmentAsync(appointmentId);
        }

        public Task<List<Appointment>>
            GetUpcomingAppointmentsAsync()
        {
            return _appointmentRepository
                .GetUpcomingAppointmentsAsync();
        }

        public Task<List<Appointment>>
            GetAppointmentsByDoctorAsync(int doctorId)
        {
            return _appointmentRepository
                .GetAppointmentsByDoctorAsync(doctorId);
        }
    }
}