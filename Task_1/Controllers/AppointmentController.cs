using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_1.Data;
using Task_1.Models;

namespace Task_1.Controllers;

public class AppointmentController:Controller
{
    ApplicationDbContext _db;
    public AppointmentController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Book(int id)
    {
        var book = _db.Doctors.Find(id);
        if (book == null) return NotFound();
        TempData["doc_id"] = id;
        TempData["doc_name"]= book.Name;
        return View();

    }

    [HttpPost]
    public IActionResult Add(Appointment appointment)
    {
       
            // 1️⃣ check if this time is booked BEFORE saving
            var isBooked = _db.Appointments.Any(a =>
                a.DoctorId == appointment.DoctorId && a.AppointmentDate == appointment.AppointmentDate &&
                a.AppointmentTime == appointment.AppointmentTime
            );

            if (isBooked)
            {
                var doctor = _db.Doctors.Find(appointment.DoctorId);
                if (doctor != null)
                {
                    TempData["doc_id"] = appointment.DoctorId;
                    TempData["doc_name"] = doctor.Name;
                }

                TempData["Err"] = "⚠️ Appointment already booked!";
                return View("Book", appointment);
            }

            // 2️⃣ save now ONLY if no conflict
            _db.Appointments.Add(appointment);
            _db.SaveChanges();

            return RedirectToAction(nameof(GetAll));

    }


    [HttpGet]
    public IActionResult GetAll()
    {
        var appointments = _db.Appointments.Include(a => a.Doctor).ToList();
        return View(appointments);
    }
    
}