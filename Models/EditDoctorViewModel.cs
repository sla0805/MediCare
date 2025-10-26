
using System.ComponentModel.DataAnnotations;

namespace MediCare.Models
{
    public class EditDoctorViewModel
    {
        public int DoctorId { get; set; }

        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string Fullname { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public decimal? Consultationfee { get; set; }
        public string? Contactnumber { get; set; }
        public string? Location { get; set; }
        public string? Status { get; set; }
    }
}