using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NPJL.Domain.Entities;

namespace NPJL.Infrastructure.Persistence.Configurations
{
    public class ScheduledAssignmentConfiguration
        : IEntityTypeConfiguration<ScheduledAssignment>
    {
        public void Configure(EntityTypeBuilder<ScheduledAssignment> builder)
        {
            // Tabellnamn
            builder.ToTable("ScheduledAssignment", table =>
            {
                table.HasCheckConstraint(
                    "CK_ScheduledAssignment_TimeRange",
                    "[End] > [Start]");
            });

            // Primärnyckel
            builder.HasKey(s => s.Id);

            builder.HasOne(assignment => assignment.Employee)
                .WithMany(employee => employee.ScheduledAssignments)
                .HasForeignKey(assignment => assignment.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(assignment => assignment.Booking)
                .WithMany(booking => booking.ScheduledAssignments)
                .HasForeignKey(assignment => assignment.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.Date)
                .IsRequired();

            // Schemalagd dygnsperiod
            builder.Property(s => s.Start)
                .HasColumnType("time(0)")
                .IsRequired();

            builder.Property(s => s.End)
                .HasColumnType("time(0)")
                .IsRequired();
        }
    }
}