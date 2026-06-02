using HospitalAppManagement.Models;
using HospitalAppointmentAPI.Helpers;
using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;
using Microsoft.Data.SqlClient;
//using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HospitalAppointmentAPI.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly DbHelper _dbHelper;
        public PatientRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public async Task<List<Patient>> GetAllActivePatientsAsync()
        {
            try
            {
                List<Patient> patients = new();

                using SqlConnection connection = _dbHelper.GetConnection();
                using SqlCommand command = new SqlCommand("sp_GetAllActivePatients", connection);

                command.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();

                using SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    patients.Add(new Patient
                    {
                        PatientCode = reader["PatientCode"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        Gender = reader["Gender"].ToString(),
                        PhoneNumber = reader["PhoneNumber"].ToString(),
                        Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                        //Age = Convert.ToInt32(reader["Age"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                            ? null
                            : Convert.ToDateTime(reader["UpdatedAt"])
                    });
                }

                return patients;
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task AddPatientAsync(Patient patient)
        {
            try
            {
                using SqlConnection connection = _dbHelper.GetConnection();
                using SqlCommand command = new SqlCommand("sp_AddPatient", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@PatientCode", patient.PatientCode);
                command.Parameters.AddWithValue("@FullName", patient.FullName);
                command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                command.Parameters.AddWithValue("@Gender", patient.Gender);
                command.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber);
                command.Parameters.AddWithValue("@Email", (object?)patient.Email ?? DBNull.Value);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task UpdatePatientAsync(int id, Patient patient)
        {
            try
            {
                using SqlConnection connection = _dbHelper.GetConnection();
                using SqlCommand command = new SqlCommand("sp_UpdatePatient", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@PatientId", id);
                command.Parameters.AddWithValue("@FullName", patient.FullName);
                command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                command.Parameters.AddWithValue("@Gender", patient.Gender);
                command.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber);
                command.Parameters.AddWithValue("@Email", (object?)patient.Email ?? DBNull.Value);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task DeletePatientAsync(int id)
        {
            try
            {
                using SqlConnection connection = _dbHelper.GetConnection();
                using SqlCommand command = new SqlCommand("sp_DeletePatient", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PatientId", id);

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