using CleanTeeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.Configurations
{
    public class PatientConfig : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(prop => prop.Name)
                .HasMaxLength(250)
                .IsRequired();
            builder.OwnsOne(p => p.Email, e =>
            {
                e.Property(x => x.Value).HasColumnName("Email");
                e.Property(x => x.Value).HasMaxLength(254);
            });
            //builder.ComplexProperty(prop => prop.Email, action =>
            //action.Property(e => e.Value).HasColumnName("Email").HasMaxLength(254));
        }
    }
}
