using HospitalAppointmentAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(
            ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("appointment-summary")]
        public async Task<IActionResult>
            GetAppointmentSummary()
        {
            return Ok(
                await _reportService
                    .GetAppointmentSummaryAsync());
        }

        [HttpGet("revenue")]
        public async Task<IActionResult>
            GetRevenueReport()
        {
            return Ok(
                await _reportService
                    .GetRevenueReportAsync());
        }

        [HttpGet("doctor-count")]
        public async Task<IActionResult>
            GetDoctorAppointmentCount()
        {
            return Ok(
                await _reportService
                    .GetDoctorAppointmentCountAsync());
        }

        [HttpGet("duplicate-bookings")]
        public async Task<IActionResult>
            GetDuplicateBookings()
        {
            return Ok(
                await _reportService
                    .GetDuplicateBookingsAsync());
        }
    }
}