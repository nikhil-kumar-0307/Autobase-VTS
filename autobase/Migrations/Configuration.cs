namespace autobase.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using autobase.Models;
    using autobase.Helpers;
    using autobase.Data;

    internal sealed class Configuration : DbMigrationsConfiguration<AutobaseDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(AutobaseDbContext context)
        {
            if (!context.Employees.Any())
            {
                context.Employees.AddOrUpdate(e => e.EmployeeNumber,
                    new Employee
                    {
                        EmployeeNumber = "1001",
                        FullName = "Admin User",
                        Email = "admin@autobase.com",
                        PasswordHash = PasswordHelper.HashPassword("Admin@1234"),
                        Role = "Admin",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                );
                context.SaveChanges();
            }
        }
    }
}