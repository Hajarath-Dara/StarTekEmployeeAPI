using System;
using Microsoft.EntityFrameworkCore;
using StarTekEmployeeAPI.Models;

namespace StarTekEmployeeAPI.Context
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }


        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; } = null!;
        public virtual DbSet<Country> Countries { get; set; } = null!;

        public virtual DbSet<State> States { get; set; } = null!;

        public virtual DbSet<City> Cities { get; set; } = null!;
        public DbSet<EmployeeDetailsDto> EmployeeDetailsDto { get; set; }
        public DbSet<EmpListDto> EmpListDto { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeID);
                entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();


            });

            //modelBuilder.Entity<State>().HasNoKey();
            modelBuilder.Entity<State>().ToTable("State");
            modelBuilder.Entity<City>().ToTable("City");
            modelBuilder.Entity<EmployeeDetailsDto>().HasNoKey();
            modelBuilder.Entity<EmpListDto>().HasNoKey();


            base.OnModelCreating(modelBuilder);
        }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<State>().HasNoKey();
        //}
    }
}
