using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DataAccessAirport.Models;

namespace DataAccessAirport.Context
{
    public class AirportDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<Country> Countries { get; set; }

        public DbSet<Airplane> Airplanes { get; set; }

        public DbSet<AirplaneType> AirplaneTypes { get; set; }

        public DbSet<Flight> Flights { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=AirportDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.CountryId);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.FromCity)
                .WithMany(c => c.FlightsFrom)
                .HasForeignKey(f => f.FromCityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.ToCity)
                .WithMany(c => c.FlightsTo)
                .HasForeignKey(f => f.ToCityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Airplane>()
                .HasOne(a => a.AirplaneType)
                .WithMany(t => t.Airplanes)
                .HasForeignKey(a => a.AirplaneTypeId);
        }
    }
}