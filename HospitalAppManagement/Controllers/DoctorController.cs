using HospitalAppointmentAPI.Models;
using HospitalAppointmentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HospitalAppManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly DoctorService _doctorService;

        public DoctorsController(DoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDoctorsAsync()
        {
            try
            {
                var doctors = await _doctorService.GetAllDoctorsAsync();

                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("specialization/{specialization}")]
        public async Task<IActionResult> GetDoctorsBySpecializationAsync(string specialization)
        {
            try
            {
                var doctors = await _doctorService
                    .GetDoctorsBySpecializationAsync(specialization);

                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableDoctorsAsync()
        {
            try
            {
                var doctors = await _doctorService
                    .GetAvailableDoctorsAsync();

                return Ok(doctors);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctorAsync([FromBody] Doctor doctor)
        {
            try
            {
                await _doctorService.AddDoctorAsync(doctor);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Doctor Added Successfully."
                });
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already exists"))
                {
                    return Conflict(new
                    {
                        StatusCode = 409,
                        Message = ex.Message
                    });
                }

                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctorAsync(int id, Doctor doctor)
        {
            try
            {
                await _doctorService.UpdateDoctorAsync(id, doctor);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Doctor Updated Successfully."
                });
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already exists"))
                {
                    return Conflict(new
                    {
                        StatusCode = 409,
                        Message = ex.Message
                    });
                }

                return BadRequest(new
                {
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }
    }
}