using DoctorService.Models;
using DoctorService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddDoctor(Doctor doctor)
        {
            var created = await _doctorService.AddDoctorAsync(doctor);
            return Ok(created);
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            var all = await _doctorService.GetAllDoctorsAsync();
            return Ok(all);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctor(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null) return NotFound();
            return Ok(doctor);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDoctor(int id, Doctor doctor)
        {
            if (id != doctor.Id) return BadRequest();
            var existing = await _doctorService.GetDoctorByIdAsync(id);
            if (existing == null) return NotFound();

            await _doctorService.UpdateDoctorAsync(doctor);
            return Ok();
        }
    }
}
