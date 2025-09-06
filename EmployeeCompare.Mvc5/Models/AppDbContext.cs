using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace EmployeeCompare.Mvc5.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection") { }
        public DbSet<EmployeeA> EmployeesA { get; set; }
        public DbSet<EmployeeB> EmployeesB { get; set; }
        
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeA>().ToTable("EmployeesA");
            modelBuilder.Entity<EmployeeB>().ToTable("EmployeesB");
        }
    }
}