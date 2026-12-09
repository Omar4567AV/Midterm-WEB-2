using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace UMS.BILL.Services
{
    internal class RegestrionService
    {
        public class RegistrationConfiguration
    : IEntityTypeConfiguration<Registration>
        {
            public void Configure(EntityTypeBuilder<Registration> builder)
            {
                builder.HasKey(r => r.Id);

                builder.HasIndex(r => new
                {
                    r.StudentId,
                    r.CourseId,
                    r.SemesterId
                }).IsUnique();

                builder.HasOne(r => r.Student)
                    .WithMany()
                    .HasForeignKey(r => r.StudentId);

                builder.HasOne(r => r.Course)
                    .WithMany()
                    .HasForeignKey(r => r.CourseId);

                builder.HasOne(r => r.Semester)
                    .WithMany()
                    .HasForeignKey(r => r.SemesterId);
            }
        }
    }
}
