using HospitalAppointmentAPI.Helpers;
using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAppointmentAPI.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DbHelper _dbHelper;
        public DoctorRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            try
            {
                List<Doctor> doctors = new();

                using SqlConnection connection = _dbHelper.GetConnection();

                using SqlCommand command =
                    new SqlCommand("sp_GetAllDoctors", connection);

                command.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();

                using SqlDataReader reader =
                    await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorCode = reader["DoctorCode"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        Specialization = reader["Specialization"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        ConsultationFee = Convert.ToDecimal(reader["ConsultationFee"]),
                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                            ? null
                            : Convert.ToDateTime(reader["UpdatedAt"])
                    });
                }

                return doctors;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching doctors.");
            }
        }
        public async Task<List<Doctor>> GetDoctorsBySpecializationAsync(string specialization)
        {
            try
            {
                List<Doctor> doctors = new();

                using SqlConnection connection = _dbHelper.GetConnection();

                using SqlCommand command =
                    new SqlCommand("sp_GetDoctorsBySpecialization", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Specialization", specialization);

                await connection.OpenAsync();

                using SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorCode = reader["DoctorCode"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        Specialization = reader["Specialization"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        ConsultationFee = Convert.ToDecimal(reader["ConsultationFee"]),
                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"])
                    });
                }
                return doctors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<Doctor>> GetAvailableDoctorsAsync()
        {
            try
            {
                List<Doctor> doctors = new();

                using SqlConnection connection = _dbHelper.GetConnection();

                using SqlCommand command =
                    new SqlCommand("sp_GetAvailableDoctors", connection);

                command.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();

                using SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorCode = reader["DoctorCode"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        Specialization = reader["Specialization"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        ConsultationFee = Convert.ToDecimal(reader["ConsultationFee"]),
                        IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                            ? null
                            : Convert.ToDateTime(reader["UpdatedAt"])
                    });
                }

                return doctors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task AddDoctorAsync(Doctor doctor)
        {
            try
            {
                using SqlConnection connection = _dbHelper.GetConnection();

                using SqlCommand command =
                    new SqlCommand("sp_AddDoctor", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@DoctorCode", doctor.DoctorCode);
                command.Parameters.AddWithValue("@FullName", doctor.FullName);
                command.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                command.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber);
                command.Parameters.AddWithValue("@ConsultationFee", doctor.ConsultationFee);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task UpdateDoctorAsync(int id, Doctor doctor)
        {
            try
            {
                using SqlConnection connection = _dbHelper.GetConnection();

                using SqlCommand command =
                    new SqlCommand("sp_UpdateDoctor", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@DoctorId", id);
                command.Parameters.AddWithValue("@FullName", doctor.FullName);
                command.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                command.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber);
                command.Parameters.AddWithValue("@ConsultationFee", doctor.ConsultationFee);
                command.Parameters.AddWithValue("@IsAvailable", doctor.IsAvailable);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}