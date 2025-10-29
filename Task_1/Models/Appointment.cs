using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task_1.Models;

public class Appointment
{
    public int Id { get; set; }
    
    // [Required]
    // [StringLength(100)]
    public string PName { get; set; } = string.Empty;
    
    // [Required]
    public int DoctorId { get; set; }
    
    // [Required]
    public DateTime AppointmentDate { get; set; }
    
    // [Required]
    public TimeSpan AppointmentTime { get; set; }
    

    
    // Navigation properties
    [ForeignKey("DoctorId")]
    public virtual Doctor Doctor { get; set; } = null!;
    
    // [ForeignKey("PatientId")]

    
    // Computed property for appointment datetime
    // [NotMapped]
    public DateTime AppointmentDateTime => AppointmentDate.Date.Add(AppointmentTime);
}
