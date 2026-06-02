using HospitalAppManagement.Models;
using HospitalAppointmentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HospitalAppointmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly PatientService _patientService;

        public PatientsController(PatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllActivePatientsAsync()
        {
            var patients = await _patientService.GetAllActivePatientsAsync();
            return Ok(patients);
        }

        [HttpPost]
        public async Task<IActionResult> AddPatientAsync([FromBody] Patient patient)
        {
            try
            {
                await _patientService.AddPatientAsync(patient);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Patient Added Successfully."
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
        public async Task<IActionResult> UpdatePatientAsync(int id, Patient patient)
        {
            try
            {
                await _patientService.UpdatePatientAsync(id, patient);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Patient Updated Successfully."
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientAsync(int id)
        {
            try
            {
                await _patientService.DeletePatientAsync(id);

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Patient Deleted Successfully."
                });
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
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
    }
}