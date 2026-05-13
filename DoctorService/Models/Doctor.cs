namespace DoctorService.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Reference to User if doctors also log in
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
    }
}
