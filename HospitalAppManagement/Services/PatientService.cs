using HospitalAppManagement.Models;
using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Services
{
    public class PatientService
    {
        private readonly IPatientRepository _patientRepository;
        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public Task<List<Patient>> GetAllActivePatientsAsync()
        {
            return _patientRepository.GetAllActivePatientsAsync();
        }
        public async Task AddPatientAsync(Patient patient)
        {
            if (string.IsNullOrWhiteSpace(patient.PatientCode))
                throw new Exception("Patient Code is required.");
            if (string.IsNullOrWhiteSpace(patient.FullName))
                throw new Exception("Patient Name is required.");
            if (patient.DateOfBirth > DateTime.Now)
                throw new Exception("Date Of Birth cannot be in the future.");
            if (string.IsNullOrWhiteSpace(patient.PhoneNumber))
                throw new Exception("Phone Number is required.");
            if (string.IsNullOrWhiteSpace(patient.Gender))
                throw new Exception("Gender is required.");
            await _patientRepository.AddPatientAsync(patient);
        }
        public async Task UpdatePatientAsync(int id, Patient patient)
        {
            if (id <= 0)
                throw new Exception("Invalid Patient Id.");
            if (string.IsNullOrWhiteSpace(patient.FullName))
                throw new Exception("Patient Name is required.");
            if (patient.DateOfBirth > DateTime.Now)
                throw new Exception("Date Of Birth cannot be in the future.");
            if (string.IsNullOrWhiteSpace(patient.PhoneNumber))
                throw new Exception("Phone Number is required.");

            await _patientRepository.UpdatePatientAsync(id, patient);
        }
        public async Task DeletePatientAsync(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Patient Id.");

            await _patientRepository.DeletePatientAsync(id);
        }
    }
}