using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using StudentAPIw6.Model;
using StudentAPIw6.Model.Views;

namespace StudentAPIw6.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Classes> Classess => Set<Classes>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<DetailReportStudent> DetailReportStudents { get; set; }
        public DbSet<StatisticsByClass> StatisticsByClasss { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình mối quan hệ giữa Classes và Subject
            modelBuilder.Entity<Classes>()
                .HasOne(lh => lh.Subject)          // Classes có một Subject
                .WithMany(bm => bm.Classess)      // Subject có nhiều Classess
                .HasForeignKey(lh => lh.SubjectId);   // Khóa ngoại ở bảng Classes là cột MaBM (string)

            modelBuilder.Entity<Student>()
            .HasOne(sv => sv.Classes)
            .WithMany(lh => lh.Students)
            .HasForeignKey(sv => sv.ClassesId);

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(x => x.id);
                entity.Property(x => x.id).ValueGeneratedOnAdd();
                entity.Property(x => x.maBM).ValueGeneratedOnAddOrUpdate();
            }
            );


            modelBuilder.Entity<Classes>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).ValueGeneratedOnAdd();
                entity.Property(x => x.ClassCode).ValueGeneratedOnAddOrUpdate();
                entity.HasIndex(lh => lh.SubjectId)
               .HasDatabaseName("IX_Classes_SubjectId");
            }
            );
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).ValueGeneratedOnAdd();
                entity.Property(x => x.StudentCode).ValueGeneratedOnAddOrUpdate();
                entity.HasIndex(sv => sv.ClassesId)
               .HasDatabaseName("IX_Student_ClassesId");
            }
            );
            modelBuilder.Entity<DetailReportStudent>().HasNoKey().ToView("vw_DashBoard_ChiTietStudent");
            modelBuilder.Entity<StatisticsByClass>().HasNoKey().ToView("vw_DashBoard_StatisticsByClass");
        }

    }


}