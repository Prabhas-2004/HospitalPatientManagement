using HospitalAppointmentAPI.Interfaces;
using HospitalAppointmentAPI.Models;

namespace HospitalAppointmentAPI.Services
{
    public class ReportService
    {
        private readonly IReportRepository
            _reportRepository;

        public ReportService(
            IReportRepository reportRepository)
        {
            _reportRepository =
                reportRepository;
        }

        public Task<List<AppointmentSummaryDto>>
            GetAppointmentSummaryAsync()
        {
            return _reportRepository
                .GetAppointmentSummaryAsync();
        }

        public Task<List<RevenueReportDto>>
            GetRevenueReportAsync()
        {
            return _reportRepository
                .GetRevenueReportAsync();
        }

        public Task<List<DoctorAppointmentCountDto>>
            GetDoctorAppointmentCountAsync()
        {
            return _reportRepository
                .GetDoctorAppointmentCountAsync();
        }

        public Task<List<DuplicateBookingDto>>
            GetDuplicateBookingsAsync()
        {
            return _reportRepository
                .GetDuplicateBookingsAsync();
        }
    }
}