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
        public DbSet<SinhVien> SinhViens => Set<SinhVien>();
        public DbSet<LopHoc> LopHocs => Set<LopHoc>();
        public DbSet<BoMon> BoMons => Set<BoMon>();
        public DbSet<BaoCaoChiTietSinhVien> BaoCaoChiTietSinhViens { get; set; }
        public DbSet<ThongKeTheoLop> ThongKeTheoLops { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình mối quan hệ giữa LopHoc và BoMon
            modelBuilder.Entity<LopHoc>()
                .HasOne(lh => lh.BoMon)          // LopHoc có một BoMon
                .WithMany(bm => bm.lopHocs)      // BoMon có nhiều LopHocs
                .HasForeignKey(lh => lh.BoMonId);   // Khóa ngoại ở bảng LopHoc là cột MaBM (string)

            modelBuilder.Entity<SinhVien>()
            .HasOne(sv => sv.lopHoc)
            .WithMany(lh => lh.SinhViens)
            .HasForeignKey(sv => sv.LopHocId);

            modelBuilder.Entity<BoMon>(entity =>
            {
                entity.HasKey(x => x.id);
                entity.Property(x => x.id).ValueGeneratedOnAdd();
                entity.Property(x => x.maBM).ValueGeneratedOnAddOrUpdate();
            }
            );


            modelBuilder.Entity<LopHoc>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).ValueGeneratedOnAdd();
                entity.Property(x => x.MaLop).ValueGeneratedOnAddOrUpdate();
                entity.HasIndex(lh => lh.BoMonId)
               .HasDatabaseName("IX_LopHoc_boMonId");
            }
            );
            modelBuilder.Entity<SinhVien>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).ValueGeneratedOnAdd();
                entity.Property(x => x.MaSV).ValueGeneratedOnAddOrUpdate();
                entity.HasIndex(sv => sv.LopHocId)
               .HasDatabaseName("IX_SinhVien_lopHocId");
            }
            );
            modelBuilder.Entity<BaoCaoChiTietSinhVien>().HasNoKey().ToView("vw_BaoCao_ChiTietSinhVien");
            modelBuilder.Entity<ThongKeTheoLop>().HasNoKey().ToView("vw_BaoCao_ThongKeTheoLop");
        }

    }


}