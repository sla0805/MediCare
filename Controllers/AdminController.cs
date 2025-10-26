using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using MediCare.Models;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace MediCare.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly MediCareContext _context;

        public AdminController(MediCareContext context)
        {
            _context = context;
        }

        // GET: /Admin/Index
        public IActionResult Index()
        {
            // You can add stats here for dashboard
            ViewBag.TotalDoctors = _context.Doctors.Count();
            ViewBag.TotalPatients = _context.Patients.Count();
            ViewBag.TotalAppointments = _context.Appointments.Count();
            ViewBag.TotalPayments = _context.Payments.Count();

            return View();
        }

        // GET: /Admin/DoctorList
        public IActionResult DoctorList(string searchDoctor = "")
        {
            var doctors = _context.Doctors.Include(d => d.User).AsQueryable();
            if (!string.IsNullOrEmpty(searchDoctor))
            {
                doctors = doctors.Where(d =>
                    d.Fullname.Contains(searchDoctor) ||
                    d.Specialty.Contains(searchDoctor) ||
                    d.Location.Contains(searchDoctor));
            }

            var model = new DoctorManagementViewModel
            {
                Doctors = doctors.ToList(),
                DoctorSchedules = _context.Doctorschedules.Include(s => s.Doctor).ToList(), // full list on page load
                SearchDoctor = searchDoctor
            };

            return View(model);
        }


        // GET: /Admin/CreateDoctorAccount
        [HttpGet]
        public IActionResult CreateDoctorAccount()
        {
            return View();
        }

        // POST: /Admin/CreateDoctorAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateDoctorAccount(string Username, string Email, string Phone, string Password)
        {
            if (ModelState.IsValid)
            {
                if (_context.Users.Any(u => u.Username == Username))
                {
                    ModelState.AddModelError("", "Username already exists.");
                    return View();
                }

                using (SHA256 sha256 = SHA256.Create())
                {
                    string hashedPassword = BitConverter.ToString(
                        sha256.ComputeHash(Encoding.UTF8.GetBytes(Password))
                    ).Replace("-", "").ToLower();

                    var user = new User
                    {
                        Username = Username,
                        Email = Email,
                        Phone = Phone,
                        Passwordhash = hashedPassword,
                        Role = "Doctor",
                        Createdat = DateTime.Now
                    };

                    _context.Users.Add(user);
                    _context.SaveChanges();

                    TempData["Success"] = "Doctor account created successfully!";
                    return RedirectToAction("Index");
                }
            }

            return View();
        }

        // GET
        public IActionResult EditDoctor(int id)
        {
            var doctor = _context.Doctors.Include(d => d.User)
                                         .FirstOrDefault(d => d.Doctorid == id);
            if (doctor == null) return NotFound();

            var vm = new EditDoctorViewModel
            {
                DoctorId = doctor.Doctorid,
                Username = doctor.User?.Username,
                Email = doctor.User?.Email,
                Fullname = doctor.Fullname,
                Specialty = doctor.Specialty,
                Consultationfee = doctor.Consultationfee,
                Contactnumber = doctor.Contactnumber,
                Location = doctor.Location,
                Status = doctor.Status
            };

            return View(vm);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditDoctor(EditDoctorViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var doctor = _context.Doctors.Include(d => d.User)
                                         .FirstOrDefault(d => d.Doctorid == vm.DoctorId);
            if (doctor == null) return NotFound();

            // Update doctor fields
            doctor.Fullname = vm.Fullname;
            doctor.Specialty = vm.Specialty;
            doctor.Consultationfee = vm.Consultationfee;
            doctor.Contactnumber = vm.Contactnumber;
            doctor.Location = vm.Location;
            doctor.Status = vm.Status;

            // Update linked User fields
            if (doctor.User != null)
            {
                doctor.User.Username = vm.Username;
                doctor.User.Email = vm.Email;
            }

            _context.SaveChanges();
            TempData["Success"] = $"Doctor '{doctor.Fullname}' updated successfully!";

            return RedirectToAction("DoctorList");
        }




        // GET: Admin/DeleteDoctor/5
        public IActionResult DeleteDoctor(int id)
        {
            var doctor = _context.Doctors.Include(d => d.User)
                                         .FirstOrDefault(d => d.Doctorid == id);
            if (doctor == null) return NotFound();

            // Delete linked User and Doctor records 
            _context.Doctors.Remove(doctor);
            _context.Users.Remove(doctor.User);
            _context.SaveChanges();

            TempData["Success"] = $"Doctor '{doctor.Fullname}' deleted successfully!";
            return RedirectToAction("DoctorList");
        }

        // View all schedules
        // GET: /Admin/DoctorScheduleSearch
        public IActionResult DoctorScheduleSearch(string searchSchedule = "")
        {
            var schedules = _context.Doctorschedules.Include(s => s.Doctor).AsQueryable();

            if (!string.IsNullOrEmpty(searchSchedule))
            {
                schedules = schedules.Where(s =>
                    s.Doctor.Fullname.Contains(searchSchedule) ||
                    s.Dayofweek.Contains(searchSchedule));
            }

            // Convert to list BEFORE passing to PartialView
            var filteredList = schedules.ToList();

            return PartialView("_DoctorSchedulePartial", filteredList);
        }




        // Create GET
        public IActionResult CreateDoctorSchedule()
        {
            ViewBag.Doctors = new SelectList(_context.Doctors, "Doctorid", "Fullname");
            return View();
        }

        // Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateDoctorSchedule(Doctorschedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.Doctorschedules.Add(schedule);
                _context.SaveChanges();
                TempData["Success"] = "Doctor schedule added successfully.";

                return RedirectToAction("DoctorList");
            }

            ViewBag.Doctors = new SelectList(_context.Doctors, "Doctorid", "Fullname", schedule.Doctorid);
            return View(schedule);
        }


        // Edit GET
        public IActionResult EditDoctorSchedule(int id)
        {
            var schedule = _context.Doctorschedules.Find(id);
            if (schedule == null) return NotFound();

            ViewBag.Doctors = new SelectList(_context.Doctors, "Doctorid", "Fullname", schedule.Doctorid);
            return View(schedule);
        }

        // Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditDoctorSchedule(Doctorschedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.Doctorschedules.Update(schedule);
                _context.SaveChanges();
                TempData["Success"] = "Schedule updated successfully.";
                return RedirectToAction("DoctorList");
            }

            ViewBag.Doctors = new SelectList(_context.Doctors, "Doctorid", "Fullname", schedule.Doctorid);
            return View(schedule);
        }

        // Delete
        public IActionResult DeleteDoctorSchedule(int id)
        {
            var schedule = _context.Doctorschedules.Find(id);
            if (schedule == null) return NotFound();

            _context.Doctorschedules.Remove(schedule);
            _context.SaveChanges();

            TempData["Success"] = "Schedule deleted successfully.";
            return RedirectToAction("DoctorList");
        }

        // GET: Patients List
        public IActionResult PatientsList(string searchTerm)
        {
            // Store the search term in ViewBag for UI
            ViewBag.SearchTerm = searchTerm;

            // Query patients
            var patientsQuery = _context.Patients.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                patientsQuery = patientsQuery.Where(p =>
                    (!string.IsNullOrEmpty(p.Fullname) && p.Fullname.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Gender) && p.Gender.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Contactnumber) && p.Contactnumber.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Address) && p.Address.ToLower().Contains(searchTerm))
                );
            }

            var patients = patientsQuery.ToList();
            return View(patients);
        }

        // GET: Download CSV
        public IActionResult DownloadPatientsCsv(string searchTerm)
        {
            var patientsQuery = _context.Patients.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                patientsQuery = patientsQuery.Where(p =>
                    (!string.IsNullOrEmpty(p.Fullname) && p.Fullname.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Gender) && p.Gender.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Contactnumber) && p.Contactnumber.ToLower().Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Address) && p.Address.ToLower().Contains(searchTerm))
                );
            }

            var patients = patientsQuery.ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Full Name,Date of Birth,Gender,Contact,Address");

            foreach (var p in patients)
            {
                csv.AppendLine($"{p.Fullname},{p.Dateofbirth?.ToString("yyyy-MM-dd")},{p.Gender},{p.Contactnumber},{p.Address}");
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "Patient_List_Report.csv");
        }


        // GET: Appointments List
        public IActionResult AppointmentsList(string searchTerm, DateTime? searchDate, string searchStatus, string searchPaymentMethod, string searchPaymentStatus)
        {
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SearchDate = searchDate?.ToString("yyyy-MM-dd");
            ViewBag.SearchStatus = searchStatus;
            ViewBag.SearchPaymentMethod = searchPaymentMethod;
            ViewBag.SearchPaymentStatus = searchPaymentStatus;

            // Status and payment lists for dropdowns
            ViewBag.StatusList = new List<string> { "Pending", "Confirmed", "Completed", "Cancelled" };
            ViewBag.PaymentMethodList = _context.Payments
                .Select(p => p.Paymentmethod)
                .Where(m => !string.IsNullOrEmpty(m))
                .Distinct()
                .ToList();

            ViewBag.PaymentStatusList = _context.Payments
                .Select(p => p.Paymentstatus)
                .Where(s => !string.IsNullOrEmpty(s))
                .Distinct()
                .ToList();

            var query = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.Payments)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(a =>
                    a.Doctor.Fullname.ToLower().Contains(searchTerm) ||
                    a.Patient.Fullname.ToLower().Contains(searchTerm) ||
                    a.Location.ToLower().Contains(searchTerm)
                );
            }

            if (searchDate.HasValue)
                query = query.Where(a => a.Appointmentdate.Date == searchDate.Value.Date);

            if (!string.IsNullOrEmpty(searchStatus))
                query = query.Where(a => a.Status == searchStatus);

            if (!string.IsNullOrEmpty(searchPaymentMethod))
                query = query.Where(a => a.Payments.Any(p => p.Paymentmethod == searchPaymentMethod));

            if (!string.IsNullOrEmpty(searchPaymentStatus))
                query = query.Where(a => a.Payments.Any(p => p.Paymentstatus == searchPaymentStatus));

            var appointments = query.ToList();
            return View(appointments);
        }

        // GET: Download CSV
        public IActionResult DownloadAppointmentsCsv(string searchTerm, DateTime? searchDate, string searchStatus, string searchPaymentMethod, string searchPaymentStatus)
        {
            var query = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Include(a => a.Payments)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(a =>
                    a.Doctor.Fullname.ToLower().Contains(searchTerm) ||
                    a.Patient.Fullname.ToLower().Contains(searchTerm) ||
                    a.Location.ToLower().Contains(searchTerm)
                );
            }

            if (searchDate.HasValue)
                query = query.Where(a => a.Appointmentdate.Date == searchDate.Value.Date);

            if (!string.IsNullOrEmpty(searchStatus))
                query = query.Where(a => a.Status == searchStatus);

            if (!string.IsNullOrEmpty(searchPaymentMethod))
                query = query.Where(a => a.Payments.Any(p => p.Paymentmethod == searchPaymentMethod));

            if (!string.IsNullOrEmpty(searchPaymentStatus))
                query = query.Where(a => a.Payments.Any(p => p.Paymentstatus == searchPaymentStatus));

            var appointments = query.ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Doctor Name,Patient Name,Appointment Date,Location,Status,Payment Methods,Payment Statuses");

            foreach (var a in appointments)
            {
                // Concatenate all payment methods and statuses
                var methods = string.Join(" | ", a.Payments.Select(p => p.Paymentmethod));
                var statuses = string.Join(" | ", a.Payments.Select(p => p.Paymentstatus));

                csv.AppendLine($"{a.Doctor.Fullname},{a.Patient.Fullname},{a.Appointmentdate:yyyy-MM-dd},{a.Location},{a.Status},{methods},{statuses}");
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "Appointment_List_Report.csv");
        }

        // POST: Delete Appointment
        [HttpPost]
        public IActionResult DeleteAppointment(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Payments)
                .FirstOrDefault(a => a.Appointmentid == id);

            if (appointment != null)
            {
                // Remove all payments first
                if (appointment.Payments.Any())
                {
                    _context.Payments.RemoveRange(appointment.Payments);
                }

                _context.Appointments.Remove(appointment);
                _context.SaveChanges();
            }

            return RedirectToAction("AppointmentsList");
        }

        public IActionResult Dashboard()
        {
            // ------------------ Feedback Chart ------------------
            var feedbackData = _context.Feedbacks
                .GroupBy(f => f.Rating)
                .Select(g => new
                {
                    Rating = g.Key == true ? "Positive" : "Negative",
                    Count = g.Count()
                })
                .ToList();

            // ------------------ Patient Chart ------------------
            var today = DateTime.Today;

            var patients = _context.Patients
                .Where(p => p.Dateofbirth.HasValue)
                .Select(p => new
                {
                    Gender = p.Gender ?? "Unknown",
                    Age = today.Year - p.Dateofbirth.Value.Year -
                          (p.Dateofbirth.Value.Date > today.AddYears(-(today.Year - p.Dateofbirth.Value.Year)) ? 1 : 0)
                })
                .ToList();

            // Group by Gender
            var patientByGender = patients
                .GroupBy(p => p.Gender)
                .Select(g => new { Gender = g.Key, Count = g.Count() })
                .ToList();

            // Group by Age
            var patientByAge = patients
                .GroupBy(p => (p.Age / 10) * 10)
                .Select(g => new { AgeRange = $"{g.Key}s", Count = g.Count() })
                .ToList();

            // Group by both Gender and Age for stacked display
            var patientByGenderAndAge = patients
                .GroupBy(p => new { p.Gender, AgeGroup = $"{(p.Age / 10) * 10}s" })
                .Select(g => new { g.Key.Gender, g.Key.AgeGroup, Count = g.Count() })
                .ToList();

            // ------------------ Doctor Chart (full dataset for JS filtering) ------------------
            var doctorData = _context.Doctors
                .Select(d => new
                {
                    d.Specialty,
                    d.Location,
                    Status = d.Status ?? "Unavailable"
                })
                .ToList();

            // ------------------ Appointment Chart (full dataset for JS filtering) ------------------
            var appointmentData = _context.Appointments
                .Select(a => new
                {
                    a.Location,
                    Status = a.Status ?? "Pending"
                })
                .ToList();

            // ------------------ Pass JSON to view ------------------
            ViewBag.FeedbackDataJson = JsonSerializer.Serialize(feedbackData);
            ViewBag.PatientGenderDataJson = JsonSerializer.Serialize(patientByGender);
            ViewBag.PatientAgeDataJson = JsonSerializer.Serialize(patientByAge);
            ViewBag.PatientGenderAgeDataJson = JsonSerializer.Serialize(patientByGenderAndAge);
            ViewBag.DoctorDataJson = JsonSerializer.Serialize(doctorData);
            ViewBag.AppointmentDataJson = JsonSerializer.Serialize(appointmentData);

            return View();
        }
    }
}
