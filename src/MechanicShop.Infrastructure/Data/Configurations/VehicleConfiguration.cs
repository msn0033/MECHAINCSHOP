using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.Data.Configurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.HasKey(x => x.Id).IsClustered(false);

            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Make).IsRequired().HasMaxLength(100);

            builder.Property(x => x.Model).IsRequired().HasMaxLength(100);

            builder.Property(x => x.Year).IsRequired();

            builder.Property(x => x.LicensePlate).IsRequired().HasMaxLength(20);

            builder.HasOne(x => x.Customer)
                .WithMany(x => x.Vehicles)
                .HasForeignKey(x => x.CustomerId);

        }
    }
}
