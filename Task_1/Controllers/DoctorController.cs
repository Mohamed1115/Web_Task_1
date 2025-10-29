using Microsoft.AspNetCore.Mvc;
using Task_1.Data;
using Task_1.Models;

namespace Task_1.Controllers;

public class DoctorController:Controller
{
    ApplicationDbContext _db;
    public DoctorController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var Doctors = _db.Doctors.ToList();
        return View(Doctors);
    }

    [HttpPost]
    public IActionResult Add(Doctor doctor)
    {
        var doc = _db.Add(doctor);
        _db.SaveChanges();
        return RedirectToAction(nameof(GetAll));
    }

    [HttpGet]
    public IActionResult Creat()
    {
        return View();
    }
}