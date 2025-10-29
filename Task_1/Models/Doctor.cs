using System.ComponentModel.DataAnnotations;

namespace Task_1.Models;

public class Doctor
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [StringLength(200)]
    public string? ImageUrl { get; set; }
    //
    // [Required]
    // [StringLength(20)]
    // public string PhoneNumber { get; set; } = string.Empty;
    //
    // [Required]
    // [EmailAddress]
    // [StringLength(100)]
    // public string Email { get; set; } = string.Empty;
    //
    // public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    //
    // public bool IsActive { get; set; } = true;
    //
    // Navigation property
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
