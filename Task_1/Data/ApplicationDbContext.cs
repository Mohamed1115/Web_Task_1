using Microsoft.EntityFrameworkCore;
using Task_1.Models;

namespace Task_1.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // SQL Server specific configurations can be added here if needed
    }
    
    public DbSet<Doctor> Doctors { get; set; }
   
    public DbSet<Appointment> Appointments { get; set; }
    
   
        
    
    
    
}
