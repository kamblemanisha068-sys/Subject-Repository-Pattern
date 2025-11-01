using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SSC_subjects.Models;

public partial class SscdbContext : DbContext
{
    public SscdbContext()
    {
    }

    public SscdbContext(DbContextOptions<SscdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Subject> Subjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-5D1PDTE\\SQLEXPRESS01; database=SSCDB; Trusted_Connection=True; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubId);

            entity.Property(e => e.SubId).HasColumnName("Sub_ID");
            entity.Property(e => e.ExamDate)
                .HasColumnType("datetime")
                .HasColumnName("Exam_Date");
            entity.Property(e => e.SubMarks).HasColumnName("Sub_Marks");
            entity.Property(e => e.SubName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Sub_Name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
