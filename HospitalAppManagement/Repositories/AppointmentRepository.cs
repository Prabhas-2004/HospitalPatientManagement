using HospitalAppointmentAPI.Helpers;
using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAppManagement.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly DbHelper _dbHelper;
        public AppointmentRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public async Task BookAppointmentAsync(Appointment appointment)
        {
            using SqlConnection connection = _dbHelper.GetConnection();

            using SqlCommand command = new SqlCommand("sp_BookAppointment", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@PatientId", appointment.PatientId);
            command.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
            command.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);

            command.Parameters.AddWithValue("@Notes",
                (object?)appointment.Notes ?? DBNull.Value);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();
        }
        public async Task CancelAppointmentAsync(int appointmentId)
        {
            using SqlConnection connection = _dbHelper.GetConnection();

            using SqlCommand command = new SqlCommand("sp_CancelAppointment", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@AppointmentId", appointmentId);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<Appointment>> GetUpcomingAppointmentsAsync()
        {
            List<Appointment> appointments = new();

            using SqlConnection connection = _dbHelper.GetConnection();

            using SqlCommand command = new SqlCommand("sp_GetUpcomingAppointments", connection);

            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new Appointment
                {
                    AppointmentId = Convert.ToInt32(reader["AppointmentId"]),

                    PatientId = Convert.ToInt32(reader["PatientId"]),

                    DoctorId = Convert.ToInt32(reader["DoctorId"]),

                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),

                    Status = reader["Status"].ToString(),

                    CancellationTime = reader["CancellationTime"] == DBNull.Value? null
                        : Convert.ToDateTime(reader["CancellationTime"]),

                    Notes = reader["Notes"] == DBNull.Value ? null: reader["Notes"].ToString(),

                    CreatedAt =
                        Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return appointments;
        }

        public async Task<List<Appointment>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            List<Appointment> appointments = new();

            using SqlConnection connection = _dbHelper.GetConnection();

            using SqlCommand command =
                new SqlCommand("sp_GetAppointmentsByDoctor", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new Appointment
                {
                    AppointmentId = Convert.ToInt32(reader["AppointmentId"]),

                    PatientId = Convert.ToInt32(reader["PatientId"]),

                    DoctorId = Convert.ToInt32(reader["DoctorId"]),

                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),

                    Status = reader["Status"].ToString(),

                    CancellationTime = reader["CancellationTime"] == DBNull.Value ? null
                        : Convert.ToDateTime(reader["CancellationTime"]),

                    Notes = reader["Notes"] == DBNull.Value? null: reader["Notes"].ToString(),

                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return appointments;
        }

    }
}
