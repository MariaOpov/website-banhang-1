using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _FHS_Library_Management.Models;

public partial class FHS_DB_LibraryManagementContext : DbContext
{
    public FHS_DB_LibraryManagementContext()
    {
    }

    public FHS_DB_LibraryManagementContext(DbContextOptions<FHS_DB_LibraryManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<ChatLieu> ChatLieus { get; set; }

    public virtual DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    public virtual DbSet<ChiTietSach> ChiTietSaches { get; set; }

    public virtual DbSet<ChiTietSanPhamVpp> ChiTietSanPhamVpps { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

    public virtual DbSet<LoaiVppham> LoaiVpphams { get; set; }

    public virtual DbSet<MauSac> MauSacs { get; set; }

    public virtual DbSet<NhaSanXuat> NhaSanXuats { get; set; }

    public virtual DbSet<NhaXuatBan> NhaXuatBans { get; set; }

    public virtual DbSet<Sach> Saches { get; set; }

    public virtual DbSet<SanPhamVpp> SanPhamVpps { get; set; }

    public virtual DbSet<TacGium> TacGia { get; set; }

    public virtual DbSet<TheLoaiSach> TheLoaiSaches { get; set; }

    public virtual DbSet<ThuongHieu> ThuongHieus { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Midway,1433;Database=_FHS_LIBRARY_MANAGEMENT;User Id=sa;Password=123123123;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Accounts__3214EC279C5682D6");

            entity.HasIndex(e => e.Gmail, "IX_Accounts_Gmail");

            entity.HasIndex(e => e.Gmail, "UQ__Accounts__B488B103301BE70F").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AvatarNguoiDung).HasMaxLength(255);
            entity.Property(e => e.Gmail).HasMaxLength(100);
            entity.Property(e => e.IdnguoiDung)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasComputedColumnSql("('USER'+right('000'+CONVERT([varchar](3),[ID]),(3)))", true)
                .HasColumnName("IDNguoiDung");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("User");
            entity.Property(e => e.TenNguoiDung).HasMaxLength(100);
        });

        modelBuilder.Entity<ChatLieu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatLieu__3214EC27E783B29F");

            entity.ToTable("ChatLieu");

            entity.HasIndex(e => e.TenChatLieu, "UQ__ChatLieu__7FE6CCCA9F17FCF1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaChatLieu)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComputedColumnSql("('CL'+right('00'+CONVERT([varchar](2),[ID]),(2)))", true);
            entity.Property(e => e.TenChatLieu).HasMaxLength(50);
        });

        modelBuilder.Entity<ChiTietHoaDon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietH__3214EC27C6C1318F");

            entity.ToTable("ChiTietHoaDon");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.HoaDonId).HasColumnName("HoaDonID");
            entity.Property(e => e.LoaiSanPham).HasMaxLength(10);
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

            entity.HasOne(d => d.HoaDon).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.HoaDonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHo__HoaDo__4F7CD00D");
        });

        modelBuilder.Entity<ChiTietSach>(entity =>
        {
            entity.HasKey(e => e.SachId).HasName("PK__ChiTiet___F3005E3A966070ED");

            entity.ToTable("ChiTiet_Sach");

            entity.Property(e => e.SachId)
                .ValueGeneratedNever()
                .HasColumnName("SachID");
            entity.Property(e => e.KichThuoc).HasMaxLength(50);
            entity.Property(e => e.LoaiBia).HasMaxLength(50);
            entity.Property(e => e.SoLuongDaBan).HasDefaultValue(0);

            entity.HasOne(d => d.Sach).WithOne(p => p.ChiTietSach)
                .HasForeignKey<ChiTietSach>(d => d.SachId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTiet_S__SachI__76969D2E");
        });

        modelBuilder.Entity<ChiTietSanPhamVpp>(entity =>
        {
            entity.HasKey(e => e.Idspvpp).HasName("PK__ChiTiet___DFD51FF3682D0DEF");

            entity.ToTable("ChiTiet_SanPhamVPP");

            entity.Property(e => e.Idspvpp)
                .ValueGeneratedNever()
                .HasColumnName("IDSPVPP");
            entity.Property(e => e.ChatLieuId).HasColumnName("ChatLieuID");
            entity.Property(e => e.DanhGiaSpvpp).HasColumnName("DanhGiaSPVPP");
            entity.Property(e => e.MauSacId).HasColumnName("MauSacID");
            entity.Property(e => e.NgayDangSpvpp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("NgayDangSPVPP");
            entity.Property(e => e.SoLuongDaBanSpvpp)
                .HasDefaultValue(0)
                .HasColumnName("SoLuongDaBanSPVPP");

            entity.HasOne(d => d.ChatLieu).WithMany(p => p.ChiTietSanPhamVpps)
                .HasForeignKey(d => d.ChatLieuId)
                .HasConstraintName("FK__ChiTiet_S__ChatL__3C69FB99");

            entity.HasOne(d => d.IdspvppNavigation).WithOne(p => p.ChiTietSanPhamVpp)
                .HasForeignKey<ChiTietSanPhamVpp>(d => d.Idspvpp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTiet_S__IDSPV__3A81B327");

            entity.HasOne(d => d.MauSac).WithMany(p => p.ChiTietSanPhamVpps)
                .HasForeignKey(d => d.MauSacId)
                .HasConstraintName("FK__ChiTiet_S__MauSa__3B75D760");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HoaDon__3214EC2726F1D789");

            entity.ToTable("HoaDon");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(500);
            entity.Property(e => e.HoTenNguoiNhan).HasMaxLength(100);
            entity.Property(e => e.NgayDatHang)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(20);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(100)
                .HasDefaultValue("Chờ xử lý");

            entity.HasOne(d => d.Account).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoaDon__AccountI__4BAC3F29");
        });

        modelBuilder.Entity<LoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LoaiSanP__3214EC27D6F96E53");

            entity.ToTable("LoaiSanPham");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdloaiSp)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasComputedColumnSql("('L'+right('00'+CONVERT([varchar](2),[ID]),(2)))", true)
                .HasColumnName("IDLoaiSP");
            entity.Property(e => e.TenLoaiSp)
                .HasMaxLength(100)
                .HasColumnName("TenLoaiSP");
        });

        modelBuilder.Entity<LoaiVppham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LoaiVPPh__3214EC273D14F564");

            entity.ToTable("LoaiVPPham");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdloaiVpp)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('LVP'+right('00'+CONVERT([varchar](2),[ID]),(2)))", true)
                .HasColumnName("IDLoaiVPP");
            entity.Property(e => e.LoaiSanPhamId)
                .HasDefaultValue(1)
                .HasColumnName("LoaiSanPhamID");
            entity.Property(e => e.TenLoaiVpp)
                .HasMaxLength(100)
                .HasColumnName("TenLoaiVPP");

            entity.HasOne(d => d.LoaiSanPham).WithMany(p => p.LoaiVpphams)
                .HasForeignKey(d => d.LoaiSanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LoaiVPPha__LoaiS__2A4B4B5E");
        });

        modelBuilder.Entity<MauSac>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MauSac__3214EC27771CA3E2");

            entity.ToTable("MauSac");

            entity.HasIndex(e => e.TenMauSac, "UQ__MauSac__23D774004F1DEBF5").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaMauSac)
                .HasMaxLength(4)
                .HasComputedColumnSql("('MS'+right('00'+CONVERT([nvarchar](2),[ID]),(2)))", true);
            entity.Property(e => e.TenMauSac).HasMaxLength(20);
        });

        modelBuilder.Entity<NhaSanXuat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NhaSanXu__3214EC2772679BCB");

            entity.ToTable("NhaSanXuat");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaNsx)
                .HasMaxLength(6)
                .HasComputedColumnSql("('NSX'+right('000'+CONVERT([nvarchar](3),[ID]),(3)))", true)
                .HasColumnName("MaNSX");
            entity.Property(e => e.TenNsx)
                .HasMaxLength(100)
                .HasColumnName("TenNSX");
        });

        modelBuilder.Entity<NhaXuatBan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NhaXuatB__3214EC27CA0FA0A2");

            entity.ToTable("NhaXuatBan");

            entity.HasIndex(e => e.TenNxb, "UQ__NhaXuatB__CCE3868D60E198AD").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaNxb)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('NXB'+right('000'+CONVERT([varchar](3),[ID]),(3)))", true)
                .HasColumnName("MaNXB");
            entity.Property(e => e.TenNxb)
                .HasMaxLength(100)
                .HasColumnName("TenNXB");
        });

        modelBuilder.Entity<Sach>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sach__3214EC271EC8A789");

            entity.ToTable("Sach");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.HinhAnh).HasMaxLength(255);
            entity.Property(e => e.MaSach)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComputedColumnSql("('S'+right('000'+CONVERT([varchar](3),[ID]),(3)))", true);
            entity.Property(e => e.NhaXuatBanId).HasColumnName("NhaXuatBanID");
            entity.Property(e => e.TacGiaId).HasColumnName("TacGiaID");
            entity.Property(e => e.TenSach).HasMaxLength(200);
            entity.Property(e => e.TheLoaiId).HasColumnName("TheLoaiID");
            entity.Property(e => e.TrongLuong).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.NhaXuatBan).WithMany(p => p.Saches)
                .HasForeignKey(d => d.NhaXuatBanId)
                .HasConstraintName("FK__Sach__NhaXuatBan__6FE99F9F");

            entity.HasOne(d => d.TacGia).WithMany(p => p.Saches)
                .HasForeignKey(d => d.TacGiaId)
                .HasConstraintName("FK__Sach__TacGiaID__6EF57B66");

            entity.HasOne(d => d.TheLoai).WithMany(p => p.Saches)
                .HasForeignKey(d => d.TheLoaiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sach__TheLoaiID__6E01572D");
        });

        modelBuilder.Entity<SanPhamVpp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPhamV__3214EC275EBBD339");

            entity.ToTable("SanPhamVPP");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GiaSpvpp)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("GiaSPVPP");
            entity.Property(e => e.HinhAnhSpvpp)
                .HasMaxLength(255)
                .HasColumnName("HinhAnhSPVPP");
            entity.Property(e => e.IdloaiVpp).HasColumnName("IDLoaiVPP");
            entity.Property(e => e.Idspvpp)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('VPP'+right('000'+CONVERT([varchar](3),[ID]),(3)))", true)
                .HasColumnName("IDSPVPP");
            entity.Property(e => e.MoTaSpvpp).HasColumnName("MoTaSPVPP");
            entity.Property(e => e.NhaSanXuatId).HasColumnName("NhaSanXuatID");
            entity.Property(e => e.TenSpvpp)
                .HasMaxLength(100)
                .HasColumnName("TenSPVPP");
            entity.Property(e => e.ThuongHieuId).HasColumnName("ThuongHieuID");
            entity.Property(e => e.TrongLuongSpvpp)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("TrongLuongSPVPP");

            entity.HasOne(d => d.IdloaiVppNavigation).WithMany(p => p.SanPhamVpps)
                .HasForeignKey(d => d.IdloaiVpp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPhamVP__IDLoa__2D27B809");

            entity.HasOne(d => d.NhaSanXuat).WithMany(p => p.SanPhamVpps)
                .HasForeignKey(d => d.NhaSanXuatId)
                .HasConstraintName("FK__SanPhamVP__NhaSa__2F10007B");

            entity.HasOne(d => d.ThuongHieu).WithMany(p => p.SanPhamVpps)
                .HasForeignKey(d => d.ThuongHieuId)
                .HasConstraintName("FK__SanPhamVP__Thuon__2E1BDC42");
        });

        modelBuilder.Entity<TacGium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TacGia__3214EC270FCB4BB5");

            entity.HasIndex(e => e.TenTacGia, "UQ__TacGia__2D926E30A236C85B").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaTacGia)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('TG'+right('000'+CONVERT([varchar](3),[ID]),(3)))", true);
            entity.Property(e => e.TenTacGia).HasMaxLength(100);
        });

        modelBuilder.Entity<TheLoaiSach>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TheLoaiS__3214EC275F25F9D3");

            entity.ToTable("TheLoaiSach");

            entity.HasIndex(e => e.TenTheLoai, "UQ__TheLoaiS__327F958F337BB8CA").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LoaiSanPhamId)
                .HasDefaultValue(2)
                .HasColumnName("LoaiSanPhamID");
            entity.Property(e => e.MaTheLoai)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('TLS'+right('00'+CONVERT([varchar](2),[ID]),(2)))", true);
            entity.Property(e => e.TenTheLoai).HasMaxLength(100);
        });

        modelBuilder.Entity<ThuongHieu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ThuongHi__3214EC275E440F22");

            entity.ToTable("ThuongHieu");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaThuongHieu)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('TT'+right('000'+CONVERT([varchar](3),[ID]),(3)))", true);
            entity.Property(e => e.TenThuongHieu).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
