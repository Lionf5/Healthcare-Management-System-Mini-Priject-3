using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatientService.Models;
using PatientService.Services;
using System.Security.Claims;

namespace PatientService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost("profile")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreateProfile(Patient patient)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(int.TryParse(userIdStr, out int userId))
            {
                patient.UserId = userId;
            }
            var created = await _patientService.CreateProfileAsync(patient);
            return Ok(created);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (role == "Admin")
            {
                var all = await _patientService.GetAllProfilesAsync();
                return Ok(all);
            }
            else if (role == "Patient")
            {
                if(int.TryParse(userIdStr, out int userId))
                {
                    var profile = await _patientService.GetProfileAsync(userId);
                    if (profile == null) return NotFound();
                    return Ok(profile);
                }
            }
            return Forbid();
        }

        [HttpPut("profile")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> UpdateProfile(Patient patient)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int userId))
            {
                var existing = await _patientService.GetProfileAsync(userId);
                if (existing == null || existing.Id != patient.Id) return BadRequest();
                patient.UserId = userId;
                await _patientService.UpdateProfileAsync(patient);
                return Ok();
            }
            return BadRequest();
        }
    }
}
