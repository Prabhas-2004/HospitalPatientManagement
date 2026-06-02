using HospitalAppManagement.Models;
using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Interfaces
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllActivePatientsAsync();
        Task AddPatientAsync(Patient patient);
        Task UpdatePatientAsync(int id, Patient patient);
        Task DeletePatientAsync(int id);
    }
}
