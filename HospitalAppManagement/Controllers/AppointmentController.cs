using HospitalAppointmentAPI.Models;
using HospitalAppointmentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HospitalAppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;
        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointmentAsync(
            [FromBody] Appointment appointment)
        {
            try
            {
                await _appointmentService.BookAppointmentAsync(appointment);
                return Ok("Appointment Booked Successfully.");
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("cancel/{id}")]
        public async Task<IActionResult>
            CancelAppointmentAsync(int id)
        {
            try
            {
                await _appointmentService.CancelAppointmentAsync(id);
                return Ok("Appointment Cancelled Successfully.");
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("upcoming")]
        public async Task<IActionResult>GetUpcomingAppointmentsAsync()
        {
            var appointments = await _appointmentService.GetUpcomingAppointmentsAsync();
            return Ok(appointments);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetAppointmentsByDoctorAsync(int doctorId)
        {
            var appointments = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId);
            return Ok(appointments);
        }
    }
}