using CleanTeeth.Application.Contracts.Security;
using CleanTeeth.Domain.Common;
using CleanTeeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence
{
    public class CleanTeethDbContext : DbContext
    {
        private readonly IUserService userService;

        public DbSet<DentalOffice> DentalOffices { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public CleanTeethDbContext(DbContextOptions<CleanTeethDbContext> options, IUserService userService) : base(options)
        {
            this.userService = userService;
        }

        protected CleanTeethDbContext()
        {
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (userService is not null)
            {
                foreach (EntityEntry<Auditable> entry in ChangeTracker.Entries<Auditable>())
                {
                    switch (entry.State)
                    {
                        case EntityState.Modified:
                            entry.Entity.LastModifiedTime = DateTime.UtcNow;
                            entry.Entity.LastModifiedBy = userService.GetUserId();
                            break;
                        case EntityState.Added:
                            entry.Entity.CreationTime = DateTime.UtcNow;
                            entry.Entity.CreatedBy = userService.GetUserId();
                            break;
                    }
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CleanTeethDbContext).Assembly);
        }
    }
}
