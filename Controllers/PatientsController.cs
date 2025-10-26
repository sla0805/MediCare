using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediCare.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;

namespace MediCare.Controllers
{
    public class PatientsController : Controller
    {
        private readonly MediCareContext _context;
        private const long MaxFileSize = 50 * 1024 * 1024; // 50 MB

        public PatientsController(MediCareContext context)
        {
            _context = context;
        }

        // GET: Patient Home Page
        public IActionResult Index()
        {
            var username = User.Identity.Name;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var patient = _context.Patients.Include(p => p.User)
                .FirstOrDefault(p => p.User.Username == username);

            return View(patient);
        }

        // GET: Patient Profile
        // ==========================
        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Find patient record for this user
            var patient = _context.Patients.FirstOrDefault(p => p.Userid == userId);

            // If not found, create a new empty model (first-time setup)
            if (patient == null)
            {
                patient = new Patient
                {
                    Userid = userId.Value
                };
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }

            return View(patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Patient model, bool removeExistingFile = false)
        {
            var userId = HttpContext.Session.GetInt32("Userid"); // correct session key
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get the patient record
            var patient = _context.Patients.FirstOrDefault(p => p.Userid == userId);
            if (patient == null)
            {
                // If first time, create a new patient
                patient = new Patient { Userid = userId.Value };
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }

            try
            {
                // Handle file removal
                if (removeExistingFile)
                {
                    patient.Medicaldocuments = null;
                    _context.SaveChanges();
                    TempData["Success"] = "Existing medical document removed successfully.";
                    return RedirectToAction("Profile");
                }

                // Handle PDF upload
                var file = Request.Form.Files["MedicalDocumentFile"];
                if (file != null && file.Length > 0)
                {
                    if (!Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        TempData["Error"] = "Only PDF files are allowed.";
                        return View(patient);
                    }

                    using (var memoryStream = new MemoryStream())
                    {
                        file.CopyTo(memoryStream);
                        patient.Medicaldocuments = memoryStream.ToArray();
                    }
                }

                // Update patient fields from form
                patient.Fullname = model.Fullname;
                patient.Gender = model.Gender;
                patient.Dateofbirth = model.Dateofbirth;
                patient.Address = model.Address;
                patient.Contactnumber = model.Contactnumber;
                patient.Medicalhistory = model.Medicalhistory;

                // Save to database
                _context.Update(patient);
                _context.SaveChanges();

                TempData["Success"] = "Profile saved successfully!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error saving profile: " + ex.Message;
                return View(patient);
            }
        }


        // ==========================
        // DOWNLOAD: Medical Document
        // ==========================
        public IActionResult DownloadMedicalDocument(int id)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.Patientid == id);
            if (patient == null || patient.Medicaldocuments == null)
            {
                return NotFound("No medical document found.");
            }

            return File(patient.Medicaldocuments, "application/pdf", "MedicalDocument.pdf");
        }

        // GET: Doctors List
        public IActionResult DoctorsList(string searchName, string searchSpecialty, string searchLocation, string searchStatus,
                                         string searchDay, string searchStart, string searchEnd)
        {
            int? userId = HttpContext.Session.GetInt32("Userid");
            Patient currentPatient = null;

            if (userId != null && userId != 0)
            {
                currentPatient = _context.Patients.FirstOrDefault(p => p.Userid == userId.Value);
            }

            ViewBag.CurrentPatient = currentPatient;
            var doctorsQuery = _context.Doctors
                .Include(d => d.Doctorschedules)
                .AsQueryable();

            // Filter by doctor properties
            if (!string.IsNullOrEmpty(searchName))
                doctorsQuery = doctorsQuery.Where(d => d.Fullname.Contains(searchName));
            if (!string.IsNullOrEmpty(searchSpecialty))
                doctorsQuery = doctorsQuery.Where(d => d.Specialty.Contains(searchSpecialty));
            if (!string.IsNullOrEmpty(searchLocation))
                doctorsQuery = doctorsQuery.Where(d => d.Location.Contains(searchLocation));
            if (!string.IsNullOrEmpty(searchStatus))
                doctorsQuery = doctorsQuery.Where(d => d.Status == searchStatus);

            // Filter by schedule properties
            if (!string.IsNullOrEmpty(searchDay))
                doctorsQuery = doctorsQuery.Where(d => d.Doctorschedules.Any(s => s.Dayofweek == searchDay));
            if (!string.IsNullOrEmpty(searchStart))
                doctorsQuery = doctorsQuery.Where(d => d.Doctorschedules.Any(s => s.Starttime.CompareTo(searchStart) >= 0));
            if (!string.IsNullOrEmpty(searchEnd))
                doctorsQuery = doctorsQuery.Where(d => d.Doctorschedules.Any(s => s.Endtime.CompareTo(searchEnd) <= 0));

            var doctors = doctorsQuery.ToList();

            // Pass search values back for form persistence
            ViewBag.SearchName = searchName;
            ViewBag.SearchSpecialty = searchSpecialty;
            ViewBag.SearchLocation = searchLocation;
            ViewBag.SearchStatus = searchStatus;
            ViewBag.SearchDay = searchDay;
            ViewBag.SearchStart = searchStart;
            ViewBag.SearchEnd = searchEnd;

            ViewBag.StatusList = new SelectList(new[] { "Available", "Unavailable" }, searchStatus);
            ViewBag.SpecialtyList = _context.Doctors.Select(d => d.Specialty).Distinct().ToList();
            ViewBag.LocationList = _context.Doctors.Select(d => d.Location).Distinct().ToList();
            ViewBag.DayList = _context.Doctorschedules.Select(s => s.Dayofweek).Distinct().ToList();

            return View(doctors);
        }

        //Get: Create Appointment
        public IActionResult CreateAppointment(int doctorId, int scheduleId)
        {
            var doctor = _context.Doctors
                .Include(d => d.Doctorschedules)
                .FirstOrDefault(d => d.Doctorid == doctorId);

            var schedule = _context.Doctorschedules.FirstOrDefault(s => s.Scheduleid == scheduleId);

            if (doctor == null || schedule == null)
                return NotFound();

            var viewModel = new AppointmentCreateViewModel
            {
                Doctorid = doctorId,
                Appointmentdate = DateTime.Today,
                Appointmenttime = schedule.Starttime,
                Location = doctor.Location,
                Status = "Pending"
            };

            ViewBag.DoctorName = doctor.Fullname;
            ViewBag.AllowedDay = schedule.Dayofweek; // for flatpickr
            return View(viewModel);
        }


        // POST: Create Appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAppointment(AppointmentCreateViewModel model)
        {
            // 1. Get logged-in User ID
            var userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            // 2. Map User ID to Patient
            var patient = _context.Patients.FirstOrDefault(p => p.Userid == userId.Value);
            if (patient == null)
                return BadRequest("No patient record exists for the logged-in user.");

            if (!ModelState.IsValid)
                return View(model);

            // 3. Map ViewModel to Appointment
            var appointment = new Appointment
            {
                Doctorid = model.Doctorid,
                Patientid = patient.Patientid, // use actual Patientid
                Appointmentdate = model.Appointmentdate,
                Appointmenttime = model.Appointmenttime,
                Location = model.Location,
                Status = model.Status,
                Bookedat = DateTime.Now
            };

            _context.Appointments.Add(appointment);
            try
            {
                _context.SaveChanges();
                TempData["Success"] = "Appointment booked successfully!";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error saving appointment: {ex.Message}");
                return View(model);
            }

            return RedirectToAction("Payment", new { appointmentId = appointment.Appointmentid });

        }

        // GET: Payment
        public IActionResult Payment(int appointmentId)
        {
            var appointment = _context.Appointments
                .Include(a => a.Doctor) // include doctor to get ConsultationFee
                .FirstOrDefault(a => a.Appointmentid == appointmentId);

            if (appointment == null)
                return NotFound();

            ViewBag.Appointment = appointment;

            return View(new Payment
            {
                Appointmentid = appointmentId,
                Amount = appointment.Doctor?.Consultationfee ?? 0, // set amount dynamically
                Paymentstatus = "Pending"
            });
        }


        // POST: Payment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Payment(Payment model, string paymentType, string CardNumber, string Expiry, string CVV)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.Appointmentid == model.Appointmentid);
            if (appointment == null) return NotFound();

            model.Appointmentid = appointment.Appointmentid;
            model.Amount = model.Amount ?? appointment.Doctor.Consultationfee;

            if (paymentType == "Cash")
            {
                // Manual payment
                model.Paymentmethod = "Cash";
                model.Paymentstatus = "Not Paid"; // manual payment not yet completed
                model.Paymentdate = DateTime.Now;

                _context.Payments.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Manual payment recorded. Please pay in cash at the clinic.";
                return RedirectToAction("Index"); 
            }
            else if (paymentType == "Card")
            {
                // Validate card inputs
                if (string.IsNullOrEmpty(CardNumber) || string.IsNullOrEmpty(Expiry) || string.IsNullOrEmpty(CVV))
                {
                    TempData["Error"] = "Card information is required.";
                    ViewBag.Appointment = appointment;
                    return View(model);
                }

                // Simulate successful online payment
                model.Paymentmethod = "Card";
                model.Paymentstatus = "Completed";
                model.Paymentdate = DateTime.Now;

                _context.Payments.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Payment completed successfully.";
                return RedirectToAction("Index"); 
            }

            // Fallback
            TempData["Error"] = "Invalid payment method.";
            ViewBag.Appointment = appointment;
            return View(model);
        }


        // GET: /Patient/MyAppointments
        public IActionResult MyAppointments()
        {
            // 1️⃣ Get logged-in UserId from session
            int? loggedInUserId = HttpContext.Session.GetInt32("Userid");
            if (loggedInUserId == null || loggedInUserId == 0)
            {
                return RedirectToAction("Login", "Account"); // Not logged in
            }

            // 2️⃣ Map UserId to PatientId
            var patient = _context.Patients.FirstOrDefault(p => p.Userid == loggedInUserId.Value);
            if (patient == null)
            {
                TempData["Error"] = "Patient record not found for this user.";
                return RedirectToAction("DoctorsList", "Patient");
            }

            int patientId = patient.Patientid;

            // 3️⃣ Fetch appointments for this patient
            var appointments = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Payments)
                .Where(a => a.Patientid == patientId)
                .OrderBy(a => a.Appointmentdate)
                .ToList();

            return View(appointments);
        }

        // GET: /Patient/DeleteAppointment/5
        public IActionResult DeleteAppointment(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Payments)
                .FirstOrDefault(a => a.Appointmentid == id);

            if (appointment == null)
                return NotFound();

            // Optional: prevent deletion if payment is completed
            if (appointment.Payments.Any(p => p.Paymentstatus == "Completed"))
            {
                TempData["Error"] = "Cannot delete an appointment with completed payment.";
                return RedirectToAction("MyAppointments");
            }

            _context.Appointments.Remove(appointment);
            _context.SaveChanges();

            TempData["Success"] = "Appointment deleted successfully.";
            return RedirectToAction("MyAppointments");
        }

        // GET: Write Feedback
        public IActionResult WriteFeedback()
        {
            return View();
        }

        // POST: Write Feedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WriteFeedback(Feedback model)
        {
            // 1️⃣ Verify login
            int? userId = HttpContext.Session.GetInt32("Userid");
            if (userId == null || userId == 0)
            {
                ModelState.AddModelError("", "You must be logged in to submit feedback.");
                return View(model);
            }

            // 2️⃣ Find the corresponding patient
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Userid == userId.Value);
            if (patient == null)
            {
                ModelState.AddModelError("", "Patient record not found.");
                return View(model);
            }

            // 3️⃣ Explicit new object (avoids stale mappings)
            var feedback = new Feedback
            {
                Patientid = patient.Patientid,
                Comments = model.Comments?.Trim(),
                Rating = model.Rating,
                Feedbackdate = DateTime.Now // optional, SYSDATE also works
            };

            try
            {
                _context.Feedbacks.Add(feedback);
                await _context.SaveChangesAsync();

                // 4️⃣ Success feedback
                ModelState.Clear();
                ViewBag.SuccessMessage = "Thank you for your feedback!";
                return View();
            }
            catch (DbUpdateException dbEx)
            {
                // Capture database-level error details (e.g., Oracle constraint issues)
                var message = dbEx.InnerException?.Message ?? dbEx.Message;
                ModelState.AddModelError("", $"Database error while saving feedback: {message}");
                return View(model);
            }
            catch (Exception ex)
            {
                // Handle any unexpected app errors
                ModelState.AddModelError("", $"Unexpected error: {ex.Message}");
                return View(model);
            }
        }


        public IActionResult AppointmentDetails(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Payments)
                .Include(a => a.Consultationnotes)
                .FirstOrDefault(a => a.Appointmentid == id);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }

        public IActionResult DownloadPrescription(int id)
        {
            var note = _context.Consultationnotes
                .Include(n => n.Appointment)
                .ThenInclude(a => a.Patient)
                .Include(n => n.Doctor)
                .FirstOrDefault(n => n.Appointmentid == id);

            if (note == null || string.IsNullOrEmpty(note.Prescription))
                return Content("No prescription available for this appointment.");

            var fileName = $"Prescription_{note.Appointment.Appointmentid}.txt";

            // Build file content with proper formatting
            var prescriptionContent =
        $@"Doctor: {note.Doctor.Fullname}
        Patient: {note.Appointment.Patient.Fullname}
        Appointment Date: {note.Appointment.Appointmentdate:yyyy-MM-dd}
        Time: {note.Appointment.Appointmenttime}
        Location: {note.Appointment.Location}

        Doctor Note:
        {(string.IsNullOrWhiteSpace(note.Doctornotes) ? "N/A" : note.Doctornotes)}

        Prescription:
        {note.Prescription}";

            var bytes = System.Text.Encoding.UTF8.GetBytes(prescriptionContent);
            return File(bytes, "text/plain", fileName);
        }


    }
}
