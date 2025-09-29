using Microsoft.EntityFrameworkCore;

namespace CoreMVC_App.Models
{
    public class Context :DbContext //context classı DContex ten Kalıtım almak zorundadır 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer
           ("server=DESKTOP-MD57CH6;database=BirimDB;integrated security=true;TrustServerCertificate=True");  
        }

        public DbSet<Birim> Birims { get; set; }//sonuna s takısı almalı 
        public DbSet<Personel> Personels { get; set; }
        public DbSet<Admin> Admins { get; set; }
    }
}
