namespace Mvc_Hosptail.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Specialty { get; set; } 

        public ICollection<Appointment> Appointments { get; set; }
    }
}
