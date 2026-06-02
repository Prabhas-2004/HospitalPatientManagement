using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Interfaces
{
    public interface IReportRepository
    {
        Task<List<AppointmentSummaryDto>>
            GetAppointmentSummaryAsync();

        Task<List<RevenueReportDto>>
            GetRevenueReportAsync();

        Task<List<DoctorAppointmentCountDto>>
            GetDoctorAppointmentCountAsync();

        Task<List<DuplicateBookingDto>>
            GetDuplicateBookingsAsync();
    }
}