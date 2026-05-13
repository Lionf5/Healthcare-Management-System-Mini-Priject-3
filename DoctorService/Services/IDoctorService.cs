using DoctorService.Models;

namespace DoctorService.Services
{
    public interface IDoctorService
    {
        Task<Doctor> AddDoctorAsync(Doctor doctor);
        Task<IEnumerable<Doctor>> GetAllDoctorsAsync();
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task UpdateDoctorAsync(Doctor doctor);
    }
}
