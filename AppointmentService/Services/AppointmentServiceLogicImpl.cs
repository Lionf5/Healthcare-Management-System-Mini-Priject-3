using AppointmentService.Models;
using AppointmentService.Repositories;

namespace AppointmentService.Services
{
    public class AppointmentServiceLogicImpl : IAppointmentServiceLogic
    {
        private readonly IAppointmentRepository _repository;
        private readonly HttpClient _httpClient;

        public AppointmentServiceLogicImpl(IAppointmentRepository repository, HttpClient httpClient)
        {
            _repository = repository;
            _httpClient = httpClient;
        }

        public async Task<Appointment?> BookAppointmentAsync(Appointment appointment)
        {
            appointment.Status = AppointmentStatus.Booked;
            return await _repository.CreateAppointmentAsync(appointment);
        }

        public async Task<bool> CancelAppointmentAsync(int id, int userId, string userRole)
        {
            var appointment = await _repository.GetAppointmentByIdAsync(id);
            if (appointment == null) return false;

            if (appointment.Status == AppointmentStatus.Completed) return false;

            if (userRole == "Patient" && appointment.PatientId != userId) return false;
            if (userRole == "Doctor" && appointment.DoctorId != userId) return false;

            appointment.Status = AppointmentStatus.Cancelled;
            await _repository.UpdateAppointmentAsync(appointment);
            return true;
        }

        public async Task<bool> CompleteAppointmentAsync(int id, int doctorUserId)
        {
            var appointment = await _repository.GetAppointmentByIdAsync(id);
            if (appointment == null) return false;

            if (appointment.Status == AppointmentStatus.Cancelled) return false;
            
            if (appointment.DoctorId != doctorUserId) return false;

            appointment.Status = AppointmentStatus.Completed;
            await _repository.UpdateAppointmentAsync(appointment);
            return true;
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsAsync(int userId, string userRole)
        {
            if (userRole == "Admin")
                return await _repository.GetAllAppointmentsAsync();
            else if (userRole == "Doctor")
                return await _repository.GetAppointmentsByDoctorIdAsync(userId);
            else
                return await _repository.GetAppointmentsByPatientIdAsync(userId);
        }
    }
}
