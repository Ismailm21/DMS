using System.Data.Entity;
using task5_vanrise.Models;

public class AppDbContext : DbContext
{
    public DbSet<Device> Devices { get; set; }
    public DbSet<Client> Clients { get; set; }


    public System.Data.Entity.DbSet<task5_vanrise.Models.Phone> Phones { get; set; }

    public System.Data.Entity.DbSet<task5_vanrise.Models.PhoneNumberReservation> PhoneNumberReservations { get; set; }

    public System.Data.Entity.DbSet<task5_vanrise.Models.User> Users { get; set; }
    // Add other DbSet properties for your models
}