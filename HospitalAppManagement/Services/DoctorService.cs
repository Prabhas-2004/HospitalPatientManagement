using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;

public class DoctorService
{
    private readonly IDoctorRepository _doctorRepository;

    public DoctorService(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public Task<List<Doctor>> GetAllDoctorsAsync()
    {
        return _doctorRepository.GetAllDoctorsAsync();
    }

    public Task<List<Doctor>> GetDoctorsBySpecializationAsync(string specialization)
    {
        return _doctorRepository.GetDoctorsBySpecializationAsync(specialization);
    }

    public Task<List<Doctor>> GetAvailableDoctorsAsync()
    {
        return _doctorRepository.GetAvailableDoctorsAsync();
    }

    public async Task AddDoctorAsync(Doctor doctor)
    {
        if (string.IsNullOrWhiteSpace(doctor.DoctorCode))
            throw new Exception("Doctor Code is required.");

        if (string.IsNullOrWhiteSpace(doctor.FullName))
            throw new Exception("Doctor Name is required.");

        if (doctor.ConsultationFee < 0)
            throw new Exception("Consultation Fee cannot be negative.");

        await _doctorRepository.AddDoctorAsync(doctor);
    }

    public async Task UpdateDoctorAsync(int id, Doctor doctor)
    {
        if (id <= 0)
            throw new Exception("Invalid Doctor Id.");

        await _doctorRepository.UpdateDoctorAsync(id, doctor);
    }
}