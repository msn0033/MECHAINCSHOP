using MechanicShop.Domain.Workorders;
using MechanicShop.Domain.Workorders.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.Data.Configurations
{
    public class WorkOrderConfiguration : IEntityTypeConfiguration<WorkOrder>
    {
        public void Configure(EntityTypeBuilder<WorkOrder> builder)
        {
            builder.HasKey(wo => wo.Id).IsClustered(false);

            builder.Property(wo => wo.LaborId)
                .IsRequired();

            builder.Property(wo => wo.State)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(wo => wo.Spot)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(wo => wo.StartAtUtc)
                .IsRequired();

            builder.Property(wo => wo.EndAtUtc)
                .IsRequired();

            builder.Property(wo => wo.DiscountAmount)
                .HasPrecision(18, 2);

            builder.Property(wo => wo.Tax)
                .HasPrecision(18, 2);

            builder.Ignore(wo => wo.Total);
            builder.Ignore(wo => wo.TotalLaborCost);
            builder.Ignore(wo => wo.TotalPartsCost);

            builder.HasIndex(wo => wo.LaborId);
            builder.HasIndex(wo => wo.VehicleId);
            builder.HasIndex(wo => wo.State);
            builder.HasIndex(a => new { a.StartAtUtc, a.EndAtUtc });



            builder.HasOne(wo => wo.Labor)
                .WithMany()
                .HasForeignKey(wo => wo.LaborId)
                .IsRequired();

            builder.HasOne(wo => wo.Invoice)
             .WithOne(i => i.WorkOrder)
             .HasForeignKey<Invoice>(i => i.WorkOrderId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(w => w.Vehicle)
                .WithMany()
                .HasForeignKey(w => w.VehicleId);

            builder
              .HasMany(w => w.RepairTasks)
              .WithMany()
              .UsingEntity(j => j.ToTable("WorkOrderRepairTasks"));

        }



    }
}

