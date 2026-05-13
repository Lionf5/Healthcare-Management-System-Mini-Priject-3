using DoctorService.Models;
using DoctorService.Repositories;

namespace DoctorService.Services
{
    public class DoctorServiceLogic : IDoctorService
    {
        private readonly IDoctorRepository _repository;

        public DoctorServiceLogic(IDoctorRepository repository)
        {
            _repository = repository;
        }

        public async Task<Doctor> AddDoctorAsync(Doctor doctor)
        {
            return await _repository.AddDoctorAsync(doctor);
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            return await _repository.GetAllDoctorsAsync();
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            return await _repository.GetDoctorByIdAsync(id);
        }

        public async Task UpdateDoctorAsync(Doctor doctor)
        {
            await _repository.UpdateDoctorAsync(doctor);
        }
    }
}
