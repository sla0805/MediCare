using Microsoft.AspNetCore.Mvc;
using MediCare.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly MediCareContext _context;

        public DoctorsController(MediCareContext context)
        {
            _context = context;
        }

        // Doctor Dashboard
        public IActionResult Index()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            int userId = int.Parse(userIdClaim.Value);

            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == userId);
            ViewBag.HasProfile = doctor != null;

            return View(doctor ?? new Doctor());
        }


        public IActionResult PatientAppointments(string searchName, string searchLocation, string searchStatus, DateTime? searchDate)
        {
            // 1️⃣ Get logged-in UserId from session
            int? loggedInUserId = HttpContext.Session.GetInt32("Userid");
            if (loggedInUserId == null || loggedInUserId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2️⃣ Map UserId to DoctorId
            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == loggedInUserId.Value);
            if (doctor == null)
            {
                TempData["Error"] = "Doctor record not found for this user.";
                return RedirectToAction("Index", "Home");
            }

            int doctorId = doctor.Doctorid;

            // 3️⃣ Base query for this doctor
            var appointmentsQuery = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Payments)
                .Where(a => a.Doctorid == doctorId)
                .AsQueryable();

            // 4️⃣ Apply filters
            if (!string.IsNullOrWhiteSpace(searchName))
            {
                appointmentsQuery = appointmentsQuery
                    .Where(a => a.Patient.Fullname.Contains(searchName));
            }

            if (!string.IsNullOrWhiteSpace(searchLocation))
            {
                appointmentsQuery = appointmentsQuery
                    .Where(a => a.Location == searchLocation);
            }

            if (!string.IsNullOrWhiteSpace(searchStatus))
            {
                appointmentsQuery = appointmentsQuery
                    .Where(a => a.Status == searchStatus);
            }

            if (searchDate != null)
            {
                appointmentsQuery = appointmentsQuery
                    .Where(a => a.Appointmentdate.Date == searchDate.Value.Date);
            }

            var appointments = appointmentsQuery
                .OrderByDescending(a => a.Appointmentdate)
                .ThenBy(a => a.Appointmenttime)
                .ToList();

            // 5️⃣ Populate dropdown lists
            ViewBag.LocationList = _context.Appointments
                .Where(a => a.Doctorid == doctorId)
                .Select(a => a.Location)
                .Distinct()
                .ToList();

            ViewBag.StatusList = _context.Appointments
                .Where(a => a.Doctorid == doctorId)
                .Select(a => a.Status)
                .Distinct()
                .ToList();

            // Preserve current filter values in ViewBag
            ViewBag.SearchName = searchName;
            ViewBag.SearchLocation = searchLocation;
            ViewBag.SearchStatus = searchStatus;
            ViewBag.SearchDate = searchDate?.ToString("yyyy-MM-dd");

            return View(appointments);
        }

        // GET: Doctors/AppointmentDetails/5
        public IActionResult AppointmentDetails(int id)
        {
            int? loggedInUserId = HttpContext.Session.GetInt32("Userid");
            if (loggedInUserId == null || loggedInUserId == 0)
                return RedirectToAction("Login", "Account");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == loggedInUserId);
            if (doctor == null)
            {
                TempData["Error"] = "Doctor record not found for this user.";
                return RedirectToAction("Index", "Doctors");
            }

            var appointment = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Consultationnotes.Where(c => c.Doctorid == doctor.Doctorid))
                .FirstOrDefault(a => a.Appointmentid == id && a.Doctorid == doctor.Doctorid);

            if (appointment == null)
            {
                TempData["Error"] = "Appointment not found.";
                return RedirectToAction("PatientAppointments");
            }

            // Only take the first note by this doctor if exists
            var existingNote = appointment.Consultationnotes.FirstOrDefault();

            ViewBag.ExistingNote = existingNote;

            return View(appointment);
        }

        // POST: Doctors/AppointmentDetails/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AppointmentDetails(int id, string doctornotes, string prescription, string status)
        {
            int? loggedInUserId = HttpContext.Session.GetInt32("Userid");
            if (loggedInUserId == null || loggedInUserId == 0)
                return RedirectToAction("Login", "Account");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == loggedInUserId);
            if (doctor == null)
            {
                TempData["Error"] = "Doctor record not found for this user.";
                return RedirectToAction("Index", "Doctors");
            }

            var appointment = _context.Appointments
                .Include(a => a.Consultationnotes)
                .FirstOrDefault(a => a.Appointmentid == id && a.Doctorid == doctor.Doctorid);

            if (appointment == null)
            {
                TempData["Error"] = "Appointment not found.";
                return RedirectToAction("PatientAppointments");
            }

            // Check if note exists for this doctor
            var note = appointment.Consultationnotes.FirstOrDefault(n => n.Doctorid == doctor.Doctorid);

            if (note != null)
            {
                // Overwrite
                note.Doctornotes = doctornotes;
                note.Prescription = prescription;
                note.Updatedat = DateTime.Now;
            }
            else
            {
                // Create new
                note = new Consultationnote
                {
                    Appointmentid = appointment.Appointmentid,
                    Doctorid = doctor.Doctorid,
                    Patientid = appointment.Patientid,
                    Doctornotes = doctornotes,
                    Prescription = prescription,
                    Updatedat = DateTime.Now
                };
                _context.Consultationnotes.Add(note);
            }

            // Update appointment status
            appointment.Status = status;

            _context.SaveChanges();
            TempData["Success"] = "Appointment and consultation note updated successfully.";

            return RedirectToAction("PatientAppointments", new { id = appointment.Appointmentid });
        }


        // GET: Doctor Profile (Register or Update)
        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null) return RedirectToAction("Login", "Account");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == userId);
            if (doctor == null) doctor = new Doctor { Userid = userId.Value };

            return View(doctor);
        }

        // POST: Doctor Profile (Register or Update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Doctor doctor)
        {
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null) return RedirectToAction("Login", "Account");

            var existingDoctor = _context.Doctors.FirstOrDefault(d => d.Userid == userId);

            if (existingDoctor == null)
            {
                doctor.Userid = userId.Value;
                _context.Doctors.Add(doctor);
            }
            else
            {
                existingDoctor.Fullname = doctor.Fullname;
                existingDoctor.Briefprofile = doctor.Briefprofile;
                existingDoctor.Specialty = doctor.Specialty;
                existingDoctor.Location = doctor.Location;
                existingDoctor.Status = doctor.Status;

                _context.Doctors.Update(existingDoctor);
            }

            _context.SaveChanges();
            TempData["Success"] = "Profile saved successfully!";

            return RedirectToAction("Index");
        }

        public IActionResult PatientProfile(int id)
        {
            var patient = _context.Patients
                .Include(p => p.Appointments)
                .ThenInclude(a => a.Doctor)
                .FirstOrDefault(p => p.Patientid == id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }

        public IActionResult DownloadMedicalDocument(int id)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.Patientid == id);
            if (patient == null || patient.Medicaldocuments == null)
                return NotFound();

            return File(patient.Medicaldocuments, "application/pdf", $"{patient.Fullname}_MedicalRecord.pdf");
        }



        // ================== Doctor Schedule Management ==================

        // GET: List schedules for logged-in doctor
        public IActionResult Schedules()
        {
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null) return RedirectToAction("Login", "Account");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == userId);
            if (doctor == null) return RedirectToAction("Index");

            var schedules = _context.Doctorschedules
                .Where(s => s.Doctorid == doctor.Doctorid)
                .OrderBy(s => s.Dayofweek)
                .ToList();

            return View(schedules);
        }

        // GET: Create new schedule
        public IActionResult CreateSchedule()
        {
            return View();
        }

        // POST: Create new schedule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSchedule(Doctorschedule schedule)
        {
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null) return RedirectToAction("Login", "Account");

            var doctor = _context.Doctors.FirstOrDefault(d => d.Userid == userId);
            if (doctor == null) return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                schedule.Doctorid = doctor.Doctorid;
                schedule.Isactive = true;

                _context.Doctorschedules.Add(schedule);
                _context.SaveChanges();
                TempData["Success"] = "Schedule added successfully!";
                return RedirectToAction("Schedules");
            }

            return View(schedule);
        }

        // GET: Edit schedule
        public IActionResult EditSchedule(int id)
        {
            var schedule = _context.Doctorschedules.Find(id);
            if (schedule == null) return NotFound();
            return View(schedule);
        }

        // POST: Edit schedule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSchedule(int id, Doctorschedule model)
        {
            var schedule = _context.Doctorschedules.Find(id);
            if (schedule == null) return NotFound();

            if (ModelState.IsValid)
            {
                schedule.Dayofweek = model.Dayofweek;
                schedule.Starttime = model.Starttime;
                schedule.Endtime = model.Endtime;
                schedule.Isactive = model.Isactive;

                _context.Doctorschedules.Update(schedule);
                _context.SaveChanges();
                TempData["Success"] = "Schedule updated successfully!";
                return RedirectToAction("Schedules");
            }

            return View(model);
        }

        // POST: Delete schedule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSchedule(int id)
        {
            var schedule = _context.Doctorschedules.Find(id);
            if (schedule == null) return NotFound();

            _context.Doctorschedules.Remove(schedule);
            _context.SaveChanges();
            TempData["Success"] = "Schedule deleted successfully!";
            return RedirectToAction("Schedules");
        }
    }
}
