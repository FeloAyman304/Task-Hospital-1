using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Task_Hospital_1.dataAccess;
using Task_Hospital_1.dataModel;
using Task_Hospital_1.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task_Hospital_1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDbContext _context = new();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }



        public ViewResult BookAppointent(FilterVm filterVm)
        {
            var doctors = _context.Doctors.AsQueryable();

            if (filterVm.DoctorName != null && filterVm.DoctorName != "")
            {
                doctors = doctors.Where(e => e.Name.Contains(filterVm.DoctorName));
            }

            if (filterVm.Specialization is not null && filterVm.Specialization != "")
            {
                doctors = doctors.Where(e => e.Specialization.Contains(filterVm.Specialization));
            }

            ViewBag.FilterName = filterVm.DoctorName;
            ViewBag.FilterSpecialization = filterVm.Specialization;

            return View(doctors.ToList());
        }

        public ViewResult CompleteAppointment(int doctorId, string doctorName)
        {

            var doctor = _context.Doctors.FirstOrDefault(e => e.DoctorId == doctorId);

            if (doctor is not null)
            {
                ViewBag.DoctorName = doctor.Name;
                ViewBag.DoctorId = doctor.DoctorId;
            }
            else
            {
                ViewBag.DoctorName = doctorName;
                ViewBag.DoctorId = doctorId;
            }


            return View();
        }



        [HttpPost]
        public IActionResult CompleteAppointment(Appointment appointment, string PatientName)
        {
            if (appointment.AppointmentDate.DayOfWeek == DayOfWeek.Friday ||
                appointment.AppointmentDate.DayOfWeek == DayOfWeek.Saturday)
            {
                ModelState.AddModelError("", "Reservations are available from Sunday to Thursday only..");
                return View(appointment);
            }

            var startTime = new TimeSpan(8, 0, 0); 
            var endTime = new TimeSpan(17, 0, 0); 
            if (appointment.AppointmentTime < startTime || appointment.AppointmentTime > endTime)
            {
                ModelState.AddModelError("", "Reservations are allowed from 8 AM to 5 PM only..");
                return View(appointment);
            }

            bool isDuplicate = _context.Appointments.Any(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate.Date == appointment.AppointmentDate.Date &&
                a.AppointmentTime == appointment.AppointmentTime);
            if (isDuplicate)
            {
                ModelState.AddModelError("", "This appointment is already booked with the same doctor..");
                return View(appointment);
            }

            var patient = _context.Patients.FirstOrDefault(p => p.Name == PatientName);
            if (patient == null)
            {
                patient = new Patient { Name = PatientName };
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }

            appointment.PatientId = patient.PatientId;
            appointment.IsCompleted = false;

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "success!";
            return RedirectToAction("ReservationsManagement");
        }



        public ViewResult ReservationsManagement()
        {
            var appointments = _context.Appointments
                .Include(e => e.Doctor)
                .Include(e => e.Patient)
                .Select(e => new ReservationVm
                {
                    DoctorName = e.Doctor.Name,
                    PatientName = e.Patient != null ? e.Patient.Name : "Unknown"
,
                    AppointmentDate = e.AppointmentDate,
                    AppointmentTime = e.AppointmentTime
                }).ToList();

            return View(appointments);
        }


    }
}



