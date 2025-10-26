namespace MediCare.Models
{
    public class DoctorManagementViewModel
    {
        public IEnumerable<Doctor> Doctors { get; set; } = new List<Doctor>();
        public IEnumerable<Doctorschedule> DoctorSchedules { get; set; } = new List<Doctorschedule>();
        public string SearchDoctor { get; set; } = "";
        public string SearchSchedule { get; set; } = "";
    }
}
