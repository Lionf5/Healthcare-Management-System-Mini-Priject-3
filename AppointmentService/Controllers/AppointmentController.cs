using AppointmentService.Models;
using AppointmentService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentServiceLogic _appointmentService;

        public AppointmentController(IAppointmentServiceLogic appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> BookAppointment(Appointment appointment)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int userId))
            {
                appointment.PatientId = userId;
                var created = await _appointmentService.BookAppointmentAsync(appointment);
                if (created != null) return Ok(created);
            }
            return BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            
            if (int.TryParse(userIdStr, out int userId) && role != null)
            {
                var appointments = await _appointmentService.GetAppointmentsAsync(userId, role);
                return Ok(appointments);
            }
            return Unauthorized();
        }

        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Patient,Doctor")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (int.TryParse(userIdStr, out int userId) && role != null)
            {
                var success = await _appointmentService.CancelAppointmentAsync(id, userId, role);
                if (success) return Ok();
            }
            return BadRequest();
        }

        [HttpPut("{id}/complete")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CompleteAppointment(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int userId))
            {
                var success = await _appointmentService.CompleteAppointmentAsync(id, userId);
                if (success) return Ok();
            }
            return BadRequest();
        }
    }
}
