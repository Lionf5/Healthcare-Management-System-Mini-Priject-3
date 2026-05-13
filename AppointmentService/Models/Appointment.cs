namespace AppointmentService.Models
{
    public enum AppointmentStatus
    {
        Booked = 1,
        Cancelled = 2,
        Completed = 3
    }

    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; } // Can map to UserId of Patient for simplicity or actual PatientId
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
    }
}
