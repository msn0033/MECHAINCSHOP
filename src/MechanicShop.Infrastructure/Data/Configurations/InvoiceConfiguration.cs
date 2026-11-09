using MechanicShop.Domain.Workorders.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.Data.Configurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");

            builder.HasKey(i => i.Id).IsClustered(false);

            builder.Property(i => i.Id)
                .ValueGeneratedNever();

            builder.Property(i => i.DiscountAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.TaxAmount)
                .HasPrecision(18, 2)
                .IsRequired();
            builder.Property(i => i.Subtotal)
              .HasPrecision(18, 2)
              .IsRequired();

            builder.Property(i => i.Total)
                .HasPrecision(18, 2)
                .IsRequired();


            builder.Property(i => i.IssuedAtUtc)
                .IsRequired();

            builder.Property(i => i.PaidAt)
                .IsRequired();

            builder.Property(i => i.Status)
                .HasConversion<string>()
                .IsRequired();

            builder.Navigation(i => i.LineItems)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.OwnsMany(i => i.LineItems, x =>
            {
                x.ToTable("InvoiceLineItems");

                x.WithOwner().HasForeignKey(i => i.InvoiceId);

                x.HasKey(i => new { i.LineNumber, i.InvoiceId });

                x.Property(i => i.LineNumber)
                    .ValueGeneratedNever();



                x.Property(li => li.Description)
                    .HasMaxLength(200)
                    .IsRequired();

                x.Property(li => li.Quantity)
                 .IsRequired();

                x.Property(li => li.UnitPrice)
                 .HasPrecision(18, 2)
                 .IsRequired();

            });


        }
    }
}
