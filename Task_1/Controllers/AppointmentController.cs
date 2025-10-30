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

    [HttpPost]
    public IActionResult Delete(int Id)
    {
        var appointment = _db.Appointments.Find(Id);
        if (appointment == null)
        {
            return NotFound();
        }
        _db.Appointments.Remove(appointment);
        _db.SaveChanges();
        return RedirectToAction(nameof(GetAll));
    }

    [HttpGet]
    public IActionResult Edit(int Id)
    {
        var appointment = _db.Appointments.Find(Id);
        if (appointment == null)
        {
            return NotFound();
        }
        TempData["doc_id"] = appointment.DoctorId;
        
        return View(appointment);
    }

    [HttpPost]
    public IActionResult Edit_D(Appointment appointment)
    {
        var dbAppointment = _db.Appointments.Find(appointment.Id);
        if (dbAppointment == null)
        {
            return NotFound();
        }
        dbAppointment.AppointmentDate = appointment.AppointmentDate;
        dbAppointment.AppointmentTime = appointment.AppointmentTime;
        dbAppointment.PName = appointment.PName;
        _db.SaveChanges();
        return RedirectToAction(nameof(GetAll));
    }


}