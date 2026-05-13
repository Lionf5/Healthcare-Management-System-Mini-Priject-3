using AppointmentService.Models;

namespace AppointmentService.Services
{
    public interface IAppointmentServiceLogic
    {
        Task<Appointment?> BookAppointmentAsync(Appointment appointment);
        Task<bool> CancelAppointmentAsync(int id, int userId, string userRole);
        Task<bool> CompleteAppointmentAsync(int id, int doctorUserId);
        Task<IEnumerable<Appointment>> GetAppointmentsAsync(int userId, string userRole);
    }
}
