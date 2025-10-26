using Microsoft.AspNetCore.Mvc;
using MediCare.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Controllers
{
    public class HomeController : Controller
    {
        private readonly MediCareContext _context;

        public HomeController(MediCareContext context)
        {
            _context = context;
        }

        // Home Page
        public IActionResult Index()
        {
            // Example: Show total doctors, patients, and appointments
            var model = new HomeViewModel
            {
                TotalDoctors = _context.Doctors.Count(),
                TotalPatients = _context.Patients.Count(),
                TotalAppointments = _context.Appointments.Count()
            };

            return View(model);
        }

        // About Page
        public IActionResult About()
        {
            return View();
        }

        // Contact Page
        public IActionResult Contact()
        {
            return View();
        }

        // Privacy Policy Page
        public IActionResult Privacy()
        {
            return View();
        }

        //feedback page
        public IActionResult Feedbacks(bool? rating)
        {
            var feedbacks = _context.Feedbacks
                                    .Include(f => f.Patient)
                                    .AsQueryable();

            if (rating.HasValue)
                feedbacks = feedbacks.Where(f => f.Rating == rating.Value);

            return View(feedbacks.OrderByDescending(f => f.Feedbackdate).ToList());
        }

    }
}
