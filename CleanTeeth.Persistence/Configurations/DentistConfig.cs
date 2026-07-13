using CleanTeeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.Configurations
{
    public class DentistConfig : IEntityTypeConfiguration<Dentist>
    {
        public void Configure(EntityTypeBuilder<Dentist> builder)
        {
            builder.OwnsOne(p => p.Email, e =>
            {
                e.Property(x => x.Value).HasColumnName("Email");
                e.Property(x => x.Value).HasMaxLength(254);
            });
        }
    }
}
