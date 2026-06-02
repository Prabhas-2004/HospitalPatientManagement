using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Interfaces
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllDoctorsAsync();

        Task<List<Doctor>> GetDoctorsBySpecializationAsync(string specialization);

        Task<List<Doctor>> GetAvailableDoctorsAsync();

        Task AddDoctorAsync(Doctor doctor);

        Task UpdateDoctorAsync(int id, Doctor doctor);
    }
}