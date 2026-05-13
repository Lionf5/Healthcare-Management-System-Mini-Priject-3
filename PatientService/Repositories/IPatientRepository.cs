using PatientService.Models;

namespace PatientService.Repositories
{
    public interface IPatientRepository
    {
        Task<Patient> CreatePatientAsync(Patient patient);
        Task<Patient?> GetPatientByUserIdAsync(int userId);
        Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task UpdatePatientAsync(Patient patient);
    }
}
