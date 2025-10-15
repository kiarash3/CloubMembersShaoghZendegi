using System;
using ClubShoghZendegi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;


namespace ClubMembersApp.Data
{
    public class ClubMembersContext : DbContext
    {
        
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=ClubMembersApp;Trusted_Connection=True;TrustServerCertificate=True");
            base.OnConfiguring(optionsBuilder);
        }
        
        public DbSet<User> Users { get; set; }
    }
}

