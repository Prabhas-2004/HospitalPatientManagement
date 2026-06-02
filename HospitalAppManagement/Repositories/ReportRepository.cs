using HospitalAppointmentAPI.Helpers;
using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAppManagement.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly DbHelper _dbHelper;
        public ReportRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public async Task<List<AppointmentSummaryDto>> GetAppointmentSummaryAsync()
        {
            List<AppointmentSummaryDto> reports = new();
            using SqlConnection connection = _dbHelper.GetConnection();
            using SqlCommand command = new SqlCommand("sp_GetAppointmentSummary", connection);
            command.CommandType = CommandType.StoredProcedure;
            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                reports.Add(new AppointmentSummaryDto
                {
                    PatientName = reader["PatientName"].ToString(),

                    DoctorName = reader["DoctorName"].ToString(),

                    Specialization = reader["Specialization"].ToString(),

                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),

                    Status = reader["Status"].ToString(),

                    ConsultationFee = Convert.ToDecimal(reader["ConsultationFee"])
                });
            }

            return reports;
        }
        public async Task<List<RevenueReportDto>> GetRevenueReportAsync()
        {
            List<RevenueReportDto> reports = new();
            using SqlConnection connection = _dbHelper.GetConnection();
            using SqlCommand command = new SqlCommand("sp_GetRevenueBySpecialization", connection);
            command.CommandType = CommandType.StoredProcedure;
            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                reports.Add(new RevenueReportDto
                {
                    Specialization = reader["Specialization"].ToString(),
                    TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                });
            }

            return reports;
        }

        public async Task<List<DoctorAppointmentCountDto>> GetDoctorAppointmentCountAsync()
        {
            List<DoctorAppointmentCountDto> reports = new List<DoctorAppointmentCountDto>();
            using SqlConnection connection = _dbHelper.GetConnection();
            using SqlCommand command = new SqlCommand("sp_GetDoctorAppointmentCount", connection);
            command.CommandType = CommandType.StoredProcedure;
            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                DoctorAppointmentCountDto report = new DoctorAppointmentCountDto
                    {
                        DoctorId = Convert.ToInt32(reader["DoctorId"]),
                        DoctorName = reader["DoctorName"].ToString(),
                        AppointmentCount = Convert.ToInt32(reader["AppointmentCount"])
                    };
                reports.Add(report);
            }
            return reports;
        }

        public async Task<List<DuplicateBookingDto>> GetDuplicateBookingsAsync()
        {
            List<DuplicateBookingDto> reports = new List<DuplicateBookingDto>();
            using SqlConnection connection = _dbHelper.GetConnection();
            using SqlCommand command = new SqlCommand("sp_GetDuplicateBookings", connection);
            command.CommandType = CommandType.StoredProcedure;
            await connection.OpenAsync();
            using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                DuplicateBookingDto report = new DuplicateBookingDto
                    {
                        PatientName = reader["PatientName"].ToString(),
                        DoctorName = reader["DoctorName"].ToString(),
                        AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                        BookingCount = Convert.ToInt32(reader["BookingCount"])
                    };
                reports.Add(report);
            }
            return reports;
        }
    }
}
