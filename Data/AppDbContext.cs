using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MatieShopApp.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Balancetransaction> Balancetransactions { get; set; }

    public virtual DbSet<Collection> Collections { get; set; }

    public virtual DbSet<Master> Masters { get; set; }

    public virtual DbSet<Qualificationrequest> Qualificationrequests { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Servicecollection> Servicecollections { get; set; }

    public virtual DbSet<Servicemaster> Servicemasters { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseNpgsql("Host=localhost;Port=6666;Database=MatieShop;Username=postgres;Password=111");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("appointment_status", new[] { "pending", "confirmed", "completed", "cancelled" })
            .HasPostgresEnum("request_status", new[] { "pending", "approved", "rejected" })
            .HasPostgresEnum("review_target", new[] { "service", "master" })
            .HasPostgresEnum("transaction_type", new[] { "topup", "payment" });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("appointments_pkey");

            entity.ToTable("appointments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Appointmentdatetime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("appointmentdatetime");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Queuenumber).HasColumnName("queuenumber");
            entity.Property(e => e.Serviceid).HasColumnName("serviceid");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Master).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.Masterid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("appointments_masterid_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.Serviceid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("appointments_serviceid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("appointments_userid_fkey");
        });

        modelBuilder.Entity<Balancetransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("balancetransactions_pkey");

            entity.ToTable("balancetransactions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Paymentmethod)
                .HasMaxLength(50)
                .HasDefaultValueSql("'card'::character varying")
                .HasColumnName("paymentmethod");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("timestamp");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.Balancetransactions)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("balancetransactions_userid_fkey");
        });

        modelBuilder.Entity<Collection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("collections_pkey");

            entity.ToTable("collections");

            entity.HasIndex(e => e.Name, "collections_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("masters_pkey");

            entity.ToTable("masters");

            entity.HasIndex(e => e.Userid, "masters_userid_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Qualificationlevel)
                .HasDefaultValue(1)
                .HasColumnName("qualificationlevel");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithOne(p => p.Master)
                .HasForeignKey<Master>(d => d.Userid)
                .HasConstraintName("masters_userid_fkey");
        });

        modelBuilder.Entity<Qualificationrequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("qualificationrequests_pkey");

            entity.ToTable("qualificationrequests");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Requestedlevel).HasColumnName("requestedlevel");
            entity.Property(e => e.Submittedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("submittedat");

            entity.HasOne(d => d.Master).WithMany(p => p.Qualificationrequests)
                .HasForeignKey(d => d.Masterid)
                .HasConstraintName("qualificationrequests_masterid_fkey");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reviews_pkey");

            entity.ToTable("reviews");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Targetid).HasColumnName("targetid");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reviews_userid_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "roles_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("services_pkey");

            entity.ToTable("services");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Durationminutes).HasColumnName("durationminutes");
            entity.Property(e => e.Lastmodified)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastmodified");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
        });

        modelBuilder.Entity<Servicecollection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("servicecollection_pkey");

            entity.ToTable("servicecollection");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Collectionid).HasColumnName("collectionid");
            entity.Property(e => e.Serviceid).HasColumnName("serviceid");

            entity.HasOne(d => d.Collection).WithMany(p => p.Servicecollections)
                .HasForeignKey(d => d.Collectionid)
                .HasConstraintName("servicecollection_collectionid_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Servicecollections)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("servicecollection_serviceid_fkey");
        });

        modelBuilder.Entity<Servicemaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("servicemaster_pkey");

            entity.ToTable("servicemaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.Masterid).HasColumnName("masterid");
            entity.Property(e => e.Serviceid).HasColumnName("serviceid");

            entity.HasOne(d => d.Master).WithMany(p => p.Servicemasters)
                .HasForeignKey(d => d.Masterid)
                .HasConstraintName("servicemaster_masterid_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Servicemasters)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("servicemaster_serviceid_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Balance)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0.00")
                .HasColumnName("balance");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(150)
                .HasColumnName("fullname");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(255)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Roleid).HasColumnName("roleid");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.Roleid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_roleid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
