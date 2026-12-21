namespace Mvc_Hosptail.Models
{
    public class ViewModel_for_Appointment
    {
        public int AppointmentId { get; set; }


        public DateTime Date { get; set; }
        public string Notes { get; set; } 




        public int DoctorId { get; set; }
        public int PatientId { get; set; }


        public ICollection<Patient> Patients { get; set; }
        public ICollection<Doctor> Doctors { get; set; }
    }
}
