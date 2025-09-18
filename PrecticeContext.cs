using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebAPI1;

public partial class PrecticeContext : DbContext
{
    public PrecticeContext()
    {
    }

    public PrecticeContext(DbContextOptions<PrecticeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblStudent> TblStudents { get; set; }

    public virtual DbSet<TbleCourse> TbleCourses { get; set; }

    public virtual DbSet<TbleDept> TbleDepts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SRKI-165;Database=PRECTICE;UID=sa;PWD=admin;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblStudent>(entity =>
        {
            entity.HasKey(e => e.StudId).HasName("PK__Tbl_Stud__09AEAD513CE7F429");

            entity.ToTable("Tbl_Student");

            entity.Property(e => e.StudId).HasColumnName("Stud_ID");
            entity.Property(e => e.CourseId).HasColumnName("Course_id");
            entity.Property(e => e.DeptId).HasColumnName("Dept_id");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.StudeName)
                .HasMaxLength(100)
                .HasColumnName("Stude_name");

            entity.HasOne(d => d.Course).WithMany(p => p.TblStudents)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK__Tbl_Stude__Cours__29572725");

            entity.HasOne(d => d.Dept).WithMany(p => p.TblStudents)
                .HasForeignKey(d => d.DeptId)
                .HasConstraintName("FK__Tbl_Stude__Dept___2A4B4B5E");
        });

        modelBuilder.Entity<TbleCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Tble_Cou__37E309C3E91A170E");

            entity.ToTable("Tble_Course");

            entity.Property(e => e.CourseId).HasColumnName("Course_id");
            entity.Property(e => e.CourseName)
                .HasMaxLength(100)
                .HasColumnName("Course_name");
            entity.Property(e => e.DeptId).HasColumnName("Dept_id");

            entity.HasOne(d => d.Dept).WithMany(p => p.TbleCourses)
                .HasForeignKey(d => d.DeptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Tble_Cour__Dept___267ABA7A");
        });

        modelBuilder.Entity<TbleDept>(entity =>
        {
            entity.HasKey(e => e.DeptId).HasName("PK__Tble_Dep__72A8C6A433341E7E");

            entity.ToTable("Tble_Dept");

            entity.Property(e => e.DeptId).HasColumnName("Dept_id");
            entity.Property(e => e.DeptName)
                .HasMaxLength(100)
                .HasColumnName("Dept_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
