using System.ComponentModel.DataAnnotations;

namespace MediCare.Models
{
    public class AppointmentCreateViewModel
    {
        public int Doctorid { get; set; }

        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime Appointmentdate { get; set; }

        [Required(ErrorMessage = "Appointment time is required.")]
        public string Appointmenttime { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
