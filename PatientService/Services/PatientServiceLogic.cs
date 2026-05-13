using PatientService.Models;
using PatientService.Repositories;

namespace PatientService.Services
{
    public class PatientServiceLogic : IPatientService
    {
        private readonly IPatientRepository _repository;

        public PatientServiceLogic(IPatientRepository repository)
        {
            _repository = repository;
        }

        public async Task<Patient> CreateProfileAsync(Patient patient)
        {
            return await _repository.CreatePatientAsync(patient);
        }

        public async Task<Patient?> GetProfileAsync(int userId)
        {
            return await _repository.GetPatientByUserIdAsync(userId);
        }

        public async Task<IEnumerable<Patient>> GetAllProfilesAsync()
        {
            return await _repository.GetAllPatientsAsync();
        }

        public async Task UpdateProfileAsync(Patient patient)
        {
            await _repository.UpdatePatientAsync(patient);
        }
    }
}
