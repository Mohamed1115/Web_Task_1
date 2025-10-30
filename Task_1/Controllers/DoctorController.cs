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
        var Doctor = _db.Doctors.ToList();
        return View(Doctor);
    }

    [HttpPost]
    public IActionResult Add(Doctor doctor, IFormFile Imag)
    {
        if ( Imag.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Imag.FileName) ;
            
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

                
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                Imag.CopyTo(stream);
            }

            doctor.ImageUrl = fileName;
        }
        _db.Add(doctor);
        _db.SaveChanges();
        return RedirectToAction(nameof(GetAll));
    }

    [HttpGet]
    public IActionResult Creat()
    {
        return View();
    }
// صفحة التأكيد
    [HttpGet]
    public IActionResult Delete(int Id)
    {
        var doc = _db.Doctors.Find(Id);
        if (doc == null)
        {
            return NotFound();
        }
        return View(doc); // صفحة تأكيد الحذف
    }

// الحذف الفعلي
    [HttpPost]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int Id)
    {
        var doc = _db.Doctors.Find(Id);
    
        if (doc == null)
        {
            return NotFound();
        }
    
        // مسح الصورة
        if (!string.IsNullOrEmpty(doc.ImageUrl))
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", doc.ImageUrl);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    
        _db.Doctors.Remove(doc);
        _db.SaveChanges();
    
        TempData["Success"] = "Doctor deleted successfully!";
        return RedirectToAction(nameof(GetAll));
    }
    [HttpGet]
    public IActionResult Edit(int Id)
    {
        var doc = _db.Doctors.Find(Id);
        if (doc == null)
        {
            return NotFound();
        }
        // TempData["doc_id"] = doc.DoctorId;
        
        return View(doc);
    }

    [HttpPost]
    public IActionResult Edit_D(Doctor d,IFormFile Imag)
    {
        var dbDoc = _db.Doctors.Find(d.Id);
        if (dbDoc == null)
        {
            return NotFound();
        }
        if ( Imag is not null && Imag.Length > 0)
        {
            var oldfilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", dbDoc.ImageUrl);
            if (System.IO.File.Exists(oldfilePath))
            {
                System.IO.File.Delete(oldfilePath);
            }
            
            
            
            
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Imag.FileName) ;
            
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

                
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                Imag.CopyTo(stream);
            }

            dbDoc.ImageUrl = fileName;
        }
        dbDoc.Name = d.Name;
        dbDoc.Specialization = d.Specialization;
        dbDoc.Description = d.Description;
        _db.SaveChanges();
        return RedirectToAction(nameof(GetAll));
    }

}