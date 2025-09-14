using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Job.Models;

public partial class JobDbContext : DbContext
{
    public JobDbContext()
    {
    }

    public JobDbContext(DbContextOptions<JobDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Manager> Managers { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<UserManagerMent> UserManagerMents { get; set; }

    public virtual DbSet<UserRecord> UserRecords { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=JobDB;Integrated Security=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Manager>(entity =>
        {
            entity.ToTable("Manager");

            entity.Property(e => e.ManagerId).HasColumnName("ManagerID");
            entity.Property(e => e.Account).HasMaxLength(50);
            entity.Property(e => e.ManagerName).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.PermissionName).HasMaxLength(50);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.Account)
                .HasMaxLength(10)
                .HasColumnName("account");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .HasColumnName("password");
            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.PermissionName).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Permission");

            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.PermissionName).HasMaxLength(50);
        });

        modelBuilder.Entity<UserManagerMent>(entity =>
        {
            entity.HasKey(e => e.ManagerMentId);

            entity.Property(e => e.ManagerMentId).HasColumnName("ManagerMentID");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.HonorTitle).HasMaxLength(50);
            entity.Property(e => e.MemberId).HasColumnName("MemberID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.PermissionId).HasColumnName("PermissionID");
            entity.Property(e => e.Points).HasColumnName("points");
            entity.Property(e => e.UserRecordId).HasColumnName("UserRecordID");
        });

        modelBuilder.Entity<UserRecord>(entity =>
        {
            entity.Property(e => e.UserRecordId).HasColumnName("UserRecordID");
            entity.Property(e => e.ApplicationRecord).HasMaxLength(50);
            entity.Property(e => e.LoginIprecord)
                .HasMaxLength(50)
                .HasColumnName("LoginIPRecord");
            entity.Property(e => e.MemberId).HasColumnName("MemberID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
