using PatientService.Models;

namespace PatientService.Services
{
    public interface IPatientService
    {
        Task<Patient> CreateProfileAsync(Patient patient);
        Task<Patient?> GetProfileAsync(int userId);
        Task<IEnumerable<Patient>> GetAllProfilesAsync();
        Task UpdateProfileAsync(Patient patient);
    }
}
