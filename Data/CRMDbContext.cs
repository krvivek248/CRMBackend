using CRMBackend.Models;
using CRMBackend.TempModels;
using Microsoft.EntityFrameworkCore;

namespace CRMBackend.Data
{
    public partial class CRMDbContext : DbContext
    {
        public CRMDbContext()
        {
        }

        public CRMDbContext(DbContextOptions<CRMDbContext> options)
            : base(options)
        {
        }

        // Add DbSets for your tables
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<Departmentmaster> Departmentmasters { get; set; } = null!;
        public virtual DbSet<Complainphase> Complainphases { get; set; }

        public virtual DbSet<Complaint> Complaints { get; set; }

        public virtual DbSet<Complaintype> Complaintypes { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Complainphase>(entity =>
            {
                entity.HasKey(e => e.Complainphasesl).HasName("complainphase_pkey");

                entity.ToTable("complainphase");

                entity.HasIndex(e => e.Complainphase1, "complainphase_complainphase_key").IsUnique();

                entity.Property(e => e.Complainphasesl).HasColumnName("complainphasesl");
                entity.Property(e => e.Active)
                    .HasDefaultValue(true)
                    .HasColumnName("active");
                entity.Property(e => e.Complainphase1)
                    .HasMaxLength(50)
                    .HasColumnName("complainphase");
                entity.Property(e => e.Createdby)
                    .HasMaxLength(30)
                    .HasColumnName("createdby");
                entity.Property(e => e.Createddate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("createddate");
                entity.Property(e => e.Modifiedby)
                    .HasMaxLength(50)
                    .HasColumnName("modifiedby");
                entity.Property(e => e.Modifieddate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("modifieddate");
                entity.Property(e => e.Modifyat)
                    .HasMaxLength(25)
                    .HasColumnName("modifyat");
            });
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.HasKey(e => e.Complainsl).HasName("complaints_pkey");

                entity.ToTable("complaints");

                entity.Property(e => e.Complainsl).HasColumnName("complainsl");
                entity.Property(e => e.Address).HasColumnName("address");
                entity.Property(e => e.City)
                    .HasMaxLength(50)
                    .HasColumnName("city");
                entity.Property(e => e.Complaindatetime).HasColumnName("complaindatetime");
                entity.Property(e => e.Complainid)
                    .HasMaxLength(20)
                    .HasColumnName("complainid");
                entity.Property(e => e.Complainphase).HasColumnName("complainphase");
                entity.Property(e => e.Complaintype).HasColumnName("complaintype");
                entity.Property(e => e.Createdate)
                    .HasDefaultValueSql("now()")
                    .HasColumnName("createdate");
                entity.Property(e => e.Createdby).HasColumnName("createdby");
                entity.Property(e => e.Customername)
                    .HasMaxLength(50)
                    .HasColumnName("customername");
                entity.Property(e => e.Department).HasColumnName("department");
                entity.Property(e => e.Modifyby).HasColumnName("modifyby");
                entity.Property(e => e.Modifydate).HasColumnName("modifydate");
                entity.Property(e => e.Othernotes).HasColumnName("othernotes");
                entity.Property(e => e.Phonenumber)
                    .HasMaxLength(20)
                    .HasColumnName("phonenumber");
                entity.Property(e => e.State)
                    .HasMaxLength(50)
                    .HasColumnName("state");
                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .HasDefaultValueSql("1")
                    .HasColumnName("status");
            });

            modelBuilder.Entity<Complaintype>(entity =>
            {
                entity.HasKey(e => e.Complaintypesl).HasName("complaintype_pkey");

                entity.ToTable("complaintype");

                entity.HasIndex(e => e.Complaintype1, "complaintype_complaintype_key").IsUnique();

                entity.Property(e => e.Complaintypesl).HasColumnName("complaintypesl");
                entity.Property(e => e.Active)
                    .HasDefaultValue(true)
                    .HasColumnName("active");
                entity.Property(e => e.Complaintype1)
                    .HasMaxLength(50)
                    .HasColumnName("complaintype");
                entity.Property(e => e.Createdat)
                    .HasMaxLength(25)
                    .HasColumnName("createdat");
                entity.Property(e => e.Createdby)
                    .HasMaxLength(30)
                    .HasColumnName("createdby");
                entity.Property(e => e.Createddate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("createddate");
                entity.Property(e => e.Modifiedby)
                    .HasMaxLength(25)
                    .HasColumnName("modifiedby");
                entity.Property(e => e.Modifieddate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnName("modifieddate");
            });





















            // Map 'users' table
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Userid);
                entity.ToTable("users");

                entity.Property(e => e.Userid).HasColumnName("userid");
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.Password).HasColumnName("password");
                entity.Property(e => e.Role).HasColumnName("role");
                entity.Property(e => e.Departmentid).HasColumnName("departmentid");
                entity.Property(e => e.Lastlogin).HasColumnName("lastlogin");
                entity.Property(e => e.Isblocked).HasColumnName("isblocked");
                entity.Property(e => e.Modifyby).HasColumnName("modifyby");
                entity.Property(e => e.Modifydate).HasColumnName("modifydate");
                entity.Property(e => e.Modifyat).HasColumnName("modifyat");
                entity.Property(e => e.Createdby).HasColumnName("createdby");
                entity.Property(e => e.Createdat).HasColumnName("createdat");
            });

            // Map 'departmentmaster' table
            modelBuilder.Entity<Departmentmaster>(entity =>
            {
                entity.HasKey(e => e.Departmentid);
                entity.ToTable("departmentmaster");

                entity.Property(e => e.Departmentid).HasColumnName("departmentid");
                entity.Property(e => e.Departmentname).HasColumnName("departmentname");
                entity.Property(e => e.Departmentno).HasColumnName("departmentno");
                entity.Property(e => e.Parentdepartmentid).HasColumnName("parentdepartmentid");
                entity.Property(e => e.Departmenttype).HasColumnName("departmenttype");
                entity.Property(e => e.Departmentidentification).HasColumnName("departmentidentification");
                entity.Property(e => e.Modifyby).HasColumnName("modifyby");
                entity.Property(e => e.Modifydate).HasColumnName("modifydate");
                entity.Property(e => e.Modifyat).HasColumnName("modifyat");
                entity.Property(e => e.Createdby).HasColumnName("createdby");
                entity.Property(e => e.Createdat).HasColumnName("createdat");

                entity.HasOne(d => d.Parentdepartment)
                    .WithMany(p => p.InverseParentdepartment)
                    .HasForeignKey(d => d.Parentdepartmentid)
                    .HasConstraintName("fk_department_parent");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
