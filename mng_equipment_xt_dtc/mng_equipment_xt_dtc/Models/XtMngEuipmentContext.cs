using Microsoft.EntityFrameworkCore;
using mng_equipment_xt_dtc.Models.Entities;
using mng_equipment_xt_dtc.Models.ViewModels.Dashboard;
using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models;

public partial class XtMngEuipmentContext : DbContext
{
    public XtMngEuipmentContext()
    {
    }

    public XtMngEuipmentContext(DbContextOptions<XtMngEuipmentContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BoPhan> BoPhans { get; set; }

    public virtual DbSet<MngEqEquipment> MngEqEquipments { get; set; }

    public virtual DbSet<MngEqEquipmentType> MngEqEquipmentTypes { get; set; }

    public virtual DbSet<MngEqLiquidation> MngEqLiquidations { get; set; }

    public virtual DbSet<MngEqLiquidationDetail> MngEqLiquidationDetails { get; set; }

    public virtual DbSet<MngEqRepairHistory> MngEqRepairHistories { get; set; }

    public virtual DbSet<MngEqRepairRequest> MngEqRepairRequests { get; set; }

    public virtual DbSet<MngEqRepairSparepart> MngEqRepairSpareparts { get; set; }

    public virtual DbSet<MngEqRole> MngEqRoles { get; set; }

    public virtual DbSet<MngEqSupplier> MngEqSuppliers { get; set; }

    public virtual DbSet<MngEqTransfer> MngEqTransfers { get; set; }

    public virtual DbSet<MngEqUsageHistory> MngEqUsageHistories { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<QuyenSd> QuyenSds { get; set; }

    //add test
    public DbSet<UserViewModel> UserVm { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DES-IT-10;Database=XT_MNG_EUIPMENT;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //add test
        modelBuilder.Entity<UserViewModel>().HasNoKey();
        //add test
        modelBuilder.Entity<BoPhan>(entity =>
        {
            entity.HasKey(e => e.MaPb).HasName("PK__BoPhan__2725E7E41C340F95");

            entity.ToTable("BoPhan");

            entity.Property(e => e.MaPb).HasColumnName("MaPB");
            entity.Property(e => e.FullTuBk).HasColumnName("FullTuBK");
            entity.Property(e => e.LuongCb)
                .HasMaxLength(300)
                .HasColumnName("LuongCB");
            entity.Property(e => e.MaBravo).HasMaxLength(30);
            entity.Property(e => e.MaPbtb).HasColumnName("MaPBTB");
            entity.Property(e => e.MailPb)
                .HasMaxLength(150)
                .HasColumnName("MailPB");
            entity.Property(e => e.PhanLoai).HasMaxLength(30);
            entity.Property(e => e.SoTt).HasColumnName("SoTT");
            entity.Property(e => e.SoTt5phut).HasColumnName("SoTT5Phut");
            entity.Property(e => e.StKeyP).HasMaxLength(100);
            entity.Property(e => e.TaiLieuBp).HasColumnName("TaiLieuBP");
            entity.Property(e => e.TenBoPhan).HasMaxLength(100);
            entity.Property(e => e.TenUser).HasMaxLength(50);
            entity.Property(e => e.TenVietTat).HasMaxLength(20);
        });

        modelBuilder.Entity<MngEqEquipment>(entity =>
        {
            entity.HasKey(e => e.EquipId).HasName("PK__MNG_EQ_E__8C95A5B32D42ACCB");

            entity.ToTable("MNG_EQ_EQUIPMENT");

            entity.Property(e => e.EquipId).HasColumnName("EQUIP_ID");
            entity.Property(e => e.EquipIdDept).HasColumnName("EQUIP_ID_DEPT");
            entity.Property(e => e.EquipIdUser)
                .HasMaxLength(50)
                .HasColumnName("EQUIP_ID_USER");
            entity.Property(e => e.EquipName)
                .HasMaxLength(200)
                .HasColumnName("EQUIP_NAME");
            entity.Property(e => e.EquipOriginalCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EQUIP_ORIGINAL_COST");
            entity.Property(e => e.EquipPurchaseDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("EQUIP_PURCHASE_DATE");
            entity.Property(e => e.EquipQrCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("EQUIP_QR_CODE");
            entity.Property(e => e.EquipResidualVal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EQUIP_RESIDUAL_VAL");
            entity.Property(e => e.EquipStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))")
                .HasColumnName("EQUIP_STATUS");
            entity.Property(e => e.EquipSupplier).HasColumnName("EQUIP_SUPPLIER");
            entity.Property(e => e.EquipType).HasColumnName("EQUIP_TYPE");
            entity.Property(e => e.EquipUsefulTime).HasColumnName("EQUIP_USEFUL_TIME");
            entity.Property(e => e.EquipWarrantyEndDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("EQUIP_WARRANTY_END_DATE");

            entity.HasOne(d => d.EquipIdDeptNavigation).WithMany(p => p.MngEqEquipments)
                .HasForeignKey(d => d.EquipIdDept)
                .HasConstraintName("FK_Equipment_BoPhan");

            entity.HasOne(d => d.EquipIdUserNavigation).WithMany(p => p.MngEqEquipments)
                .HasForeignKey(d => d.EquipIdUser)
                .HasConstraintName("FK_Equipment_NhanVien");

            entity.HasOne(d => d.EquipSupplierNavigation).WithMany(p => p.MngEqEquipments)
                .HasForeignKey(d => d.EquipSupplier)
                .HasConstraintName("FK_Equipment_Supplier");

            entity.HasOne(d => d.EquipTypeNavigation).WithMany(p => p.MngEqEquipments)
                .HasForeignKey(d => d.EquipType)
                .HasConstraintName("FK_Equipment_EquipmentType");
        });

        modelBuilder.Entity<MngEqEquipmentType>(entity =>
        {
            entity.HasKey(e => e.EqTypeId).HasName("PK__MNG_EQ_E__DF1C4A58EA35CD75");

            entity.ToTable("MNG_EQ_EQUIPMENT_TYPE");

            entity.HasIndex(e => e.EqTypeName, "UQ__MNG_EQ_E__610367B685B50B7C").IsUnique();

            entity.Property(e => e.EqTypeId).HasColumnName("EQ_TYPE_ID");
            entity.Property(e => e.EqTypeName)
                .HasMaxLength(200)
                .HasColumnName("EQ_TYPE_NAME");
        });

        modelBuilder.Entity<MngEqLiquidation>(entity =>
        {
            entity.HasKey(e => e.LiqId).HasName("PK__MNG_EQ_L__89D0F64A25DCBC95");

            entity.ToTable("MNG_EQ_LIQUIDATION");

            entity.Property(e => e.LiqId).HasColumnName("LIQ_ID");
            entity.Property(e => e.LiqApproveBy)
                .HasMaxLength(50)
                .HasColumnName("LIQ_APPROVE_BY");
            entity.Property(e => e.LiqCreatedDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("LIQ_CREATED_DATE");
            entity.Property(e => e.LiqIdUser)
                .HasMaxLength(50)
                .HasColumnName("LIQ_ID_USER");
            entity.Property(e => e.LisNote).HasColumnName("LIS_NOTE");

            entity.HasOne(d => d.LiqApproveByNavigation).WithMany(p => p.MngEqLiquidationLiqApproveByNavigations)
                .HasForeignKey(d => d.LiqApproveBy)
                .HasConstraintName("FK_Liquidation_User_Approve");

            entity.HasOne(d => d.LiqIdUserNavigation).WithMany(p => p.MngEqLiquidationLiqIdUserNavigations)
                .HasForeignKey(d => d.LiqIdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Liquidation_User_Create");
        });

        modelBuilder.Entity<MngEqLiquidationDetail>(entity =>
        {
            entity.HasKey(e => e.LdtlId).HasName("PK__MNG_EQ_L__2C503451D5A14B69");

            entity.ToTable("MNG_EQ_LIQUIDATION_DETAIL");

            entity.Property(e => e.LdtlId).HasColumnName("LDTL_ID");
            entity.Property(e => e.LdtlIdEquip).HasColumnName("LDTL_ID_EQUIP");
            entity.Property(e => e.LdtlIdLiq).HasColumnName("LDTL_ID_LIQ");
            entity.Property(e => e.LdtlNumber).HasColumnName("LDTL_NUMBER");
            entity.Property(e => e.LdtlPriceEstimate)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LDTL_PRICE_ESTIMATE");
            entity.Property(e => e.LdtlPriceSell)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LDTL_PRICE_SELL");
            entity.Property(e => e.LdtlReason).HasColumnName("LDTL_REASON");

            entity.HasOne(d => d.LdtlIdEquipNavigation).WithMany(p => p.MngEqLiquidationDetails)
                .HasForeignKey(d => d.LdtlIdEquip)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Liquidation_Dtl_Equipment");

            entity.HasOne(d => d.LdtlIdLiqNavigation).WithMany(p => p.MngEqLiquidationDetails)
                .HasForeignKey(d => d.LdtlIdLiq)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Liquidation_Dtl_Liq");
        });

        modelBuilder.Entity<MngEqRepairHistory>(entity =>
        {
            entity.HasKey(e => e.RhId).HasName("PK__MNG_EQ_R__D87C6C59A8C2355D");

            entity.ToTable("MNG_EQ_REPAIR_HISTORY");

            entity.Property(e => e.RhId).HasColumnName("RH_ID");
            entity.Property(e => e.RhApproveBy)
                .HasMaxLength(50)
                .HasColumnName("RH_APPROVE_BY");
            entity.Property(e => e.RhCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RH_COST");
            entity.Property(e => e.RhCreatedDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("RH_CREATED_DATE");
            entity.Property(e => e.RhDescription).HasColumnName("RH_DESCRIPTION");
            entity.Property(e => e.RhEstimateDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("RH_ESTIMATE_DATE");
            entity.Property(e => e.RhIdEquip).HasColumnName("RH_ID_EQUIP");
            entity.Property(e => e.RhIdReq).HasColumnName("RH_ID_REQ");
            entity.Property(e => e.RhIdTechnical)
                .HasMaxLength(50)
                .HasColumnName("RH_ID_TECHNICAL");
            entity.Property(e => e.RhRepairDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("RH_REPAIR_DATE");
            entity.Property(e => e.RhStatus)
                .HasDefaultValue(false)
                .HasColumnName("RH_STATUS");
            entity.Property(e => e.RhTypeRepair).HasColumnName("RH_TYPE_REPAIR");

            entity.HasOne(d => d.RhIdEquipNavigation).WithMany(p => p.MngEqRepairHistories)
                .HasForeignKey(d => d.RhIdEquip)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairHis_Equipment");

            entity.HasOne(d => d.RhIdReqNavigation).WithMany(p => p.MngEqRepairHistories)
                .HasForeignKey(d => d.RhIdReq)
                .HasConstraintName("FK_RepairHis_Request");

            entity.HasOne(d => d.RhIdTechnicalNavigation).WithMany(p => p.MngEqRepairHistories)
                .HasForeignKey(d => d.RhIdTechnical)
                .HasConstraintName("FK_RepairHis_User");
        });

        modelBuilder.Entity<MngEqRepairRequest>(entity =>
        {
            entity.HasKey(e => e.ReqId).HasName("PK__MNG_EQ_R__06143B5B6DC64EC4");

            entity.ToTable("MNG_EQ_REPAIR_REQUEST");

            entity.Property(e => e.ReqId).HasColumnName("REQ_ID");
            entity.Property(e => e.ReqDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("REQ_DATE");
            entity.Property(e => e.ReqDescription)
                .HasMaxLength(200)
                .HasColumnName("REQ_DESCRIPTION");
            entity.Property(e => e.ReqIdEquip).HasColumnName("REQ_ID_EQUIP");
            entity.Property(e => e.ReqIdUser)
                .HasMaxLength(50)
                .HasColumnName("REQ_ID_USER");
            entity.Property(e => e.ReqImgPath)
                .IsUnicode(false)
                .HasColumnName("REQ_IMG_PATH");
            entity.Property(e => e.ReqStatus)
                .HasDefaultValue(0)
                .HasColumnName("REQ_STATUS");
            entity.Property(e => e.ReqSupplier).HasColumnName("REQ_SUPPLIER");
            entity.Property(e => e.ReqUrgencyLevel)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("REQ_URGENCY_LEVEL");

            entity.HasOne(d => d.ReqIdEquipNavigation).WithMany(p => p.MngEqRepairRequests)
                .HasForeignKey(d => d.ReqIdEquip)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_Equipment");

            entity.HasOne(d => d.ReqIdUserNavigation).WithMany(p => p.MngEqRepairRequests)
                .HasForeignKey(d => d.ReqIdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Request_User");

            entity.HasOne(d => d.ReqSupplierNavigation).WithMany(p => p.MngEqRepairRequests)
                .HasForeignKey(d => d.ReqSupplier)
                .HasConstraintName("FK_Request_Supplier");
        });

        modelBuilder.Entity<MngEqRepairSparepart>(entity =>
        {
            entity.HasKey(e => e.RspId).HasName("PK__MNG_EQ_R__92DDBB1CE9FA773E");

            entity.ToTable("MNG_EQ_REPAIR_SPAREPART");

            entity.Property(e => e.RspId).HasColumnName("RSP_ID");
            entity.Property(e => e.RspIdRepair).HasColumnName("RSP_ID_REPAIR");
            entity.Property(e => e.RspNote).HasColumnName("RSP_NOTE");
            entity.Property(e => e.RspPartName)
                .HasMaxLength(200)
                .HasColumnName("RSP_PART_NAME");
            entity.Property(e => e.RspQuantity)
                .HasDefaultValue(1)
                .HasColumnName("RSP_QUANTITY");
            entity.Property(e => e.RspUnitPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RSP_UNIT_PRICE");

            entity.HasOne(d => d.RspIdRepairNavigation).WithMany(p => p.MngEqRepairSpareparts)
                .HasForeignKey(d => d.RspIdRepair)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SparePart_Repair");
        });

        modelBuilder.Entity<MngEqRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__MNG_EQ_R__5AC4D222CDEA64DA");

            entity.ToTable("MNG_EQ_ROLE");

            entity.Property(e => e.RoleId).HasColumnName("ROLE_ID");
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .HasColumnName("ROLE_NAME");
        });

        modelBuilder.Entity<MngEqSupplier>(entity =>
        {
            entity.HasKey(e => e.SupId).HasName("PK__MNG_EQ_S__F7818086ED8D4A02");

            entity.ToTable("MNG_EQ_SUPPLIER");

            entity.Property(e => e.SupId).HasColumnName("SUP_ID");
            entity.Property(e => e.SupAddress)
                .HasMaxLength(200)
                .HasColumnName("SUP_ADDRESS");
            entity.Property(e => e.SupContact)
                .HasMaxLength(100)
                .HasColumnName("SUP_CONTACT");
            entity.Property(e => e.SupName)
                .HasMaxLength(100)
                .HasColumnName("SUP_NAME");
            entity.Property(e => e.SupPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUP_PHONE");
        });

        modelBuilder.Entity<MngEqTransfer>(entity =>
        {
            entity.HasKey(e => e.TrnId).HasName("PK__MNG_EQ_T__28FEE0859F5D0771");

            entity.ToTable("MNG_EQ_TRANSFER");

            entity.Property(e => e.TrnId).HasColumnName("TRN_ID");
            entity.Property(e => e.TrnApproveBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TRN_APPROVE_BY");
            entity.Property(e => e.TrnDateFrom)
                .HasColumnType("smalldatetime")
                .HasColumnName("TRN_DATE_FROM");
            entity.Property(e => e.TrnDateTo)
                .HasColumnType("smalldatetime")
                .HasColumnName("TRN_DATE_TO");
            entity.Property(e => e.TrnIdDeptFrom).HasColumnName("TRN_ID_DEPT_FROM");
            entity.Property(e => e.TrnIdDeptTo).HasColumnName("TRN_ID_DEPT_TO");
            entity.Property(e => e.TrnIdEquip).HasColumnName("TRN_ID_EQUIP");
            entity.Property(e => e.TrnStatus)
                .HasDefaultValue(0)
                .HasColumnName("TRN_STATUS");

            entity.HasOne(d => d.TrnIdDeptFromNavigation).WithMany(p => p.MngEqTransferTrnIdDeptFromNavigations)
                .HasForeignKey(d => d.TrnIdDeptFrom)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfer_Dept_From");

            entity.HasOne(d => d.TrnIdDeptToNavigation).WithMany(p => p.MngEqTransferTrnIdDeptToNavigations)
                .HasForeignKey(d => d.TrnIdDeptTo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfer_Dept_To");

            entity.HasOne(d => d.TrnIdEquipNavigation).WithMany(p => p.MngEqTransfers)
                .HasForeignKey(d => d.TrnIdEquip)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfer_Equipment");
        });

        modelBuilder.Entity<MngEqUsageHistory>(entity =>
        {
            entity.HasKey(e => e.UhId).HasName("PK__MNG_EQ_U__DE5C7A5FF79A9DD7");

            entity.ToTable("MNG_EQ_USAGE_HISTORY");

            entity.Property(e => e.UhId).HasColumnName("UH_ID");
            entity.Property(e => e.UhEndDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("UH_END_DATE");
            entity.Property(e => e.UhIdDept).HasColumnName("UH_ID_DEPT");
            entity.Property(e => e.UhIdEquip).HasColumnName("UH_ID_EQUIP");
            entity.Property(e => e.UhStartDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("UH_START_DATE");

            entity.HasOne(d => d.UhIdDeptNavigation).WithMany(p => p.MngEqUsageHistories)
                .HasForeignKey(d => d.UhIdDept)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsageHis_PhongBan");

            entity.HasOne(d => d.UhIdEquipNavigation).WithMany(p => p.MngEqUsageHistories)
                .HasForeignKey(d => d.UhIdEquip)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsageHis_Equipment");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NhanVien__2725D70A94B4AFA1");

            entity.ToTable("NhanVien");

            entity.Property(e => e.MaNv)
                .HasMaxLength(50)
                .HasColumnName("MaNV");
            entity.Property(e => e.AddBkr).HasColumnName("Add_Bkr");
            entity.Property(e => e.BiDanh).HasMaxLength(50);
            entity.Property(e => e.ChoOhienTai)
                .HasMaxLength(300)
                .HasColumnName("ChoOHienTai");
            entity.Property(e => e.ChucVu).HasMaxLength(50);
            entity.Property(e => e.DiaChi).HasMaxLength(225);
            entity.Property(e => e.DienThoai).HasMaxLength(50);
            entity.Property(e => e.DuyetHs).HasColumnName("DuyetHS");
            entity.Property(e => e.EditTf).HasColumnName("EditTF");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.Gio).HasMaxLength(12);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoVaTen).HasMaxLength(50);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.LockKpis)
                .HasColumnType("datetime")
                .HasColumnName("LockKPIs");
            entity.Property(e => e.MaBluong).HasColumnName("MaBLuong");
            entity.Property(e => e.MaCc).HasColumnName("MaCC");
            entity.Property(e => e.MaPb).HasColumnName("MaPB");
            entity.Property(e => e.MaPbDc).HasColumnName("MaPB_DC");
            entity.Property(e => e.NgayCapNhat).HasColumnType("datetime");
            entity.Property(e => e.NgayDauLamViec).HasColumnType("datetime");
            entity.Property(e => e.NgayDc)
                .HasColumnType("datetime")
                .HasColumnName("Ngay_DC");
            entity.Property(e => e.NgayHetHd)
                .HasColumnType("datetime")
                .HasColumnName("NgayHetHD");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.NgayNghiCb).HasColumnName("NgayNghiCB");
            entity.Property(e => e.NgayNghiViec).HasColumnType("datetime");
            entity.Property(e => e.NgayNhanDp)
                .HasColumnType("datetime")
                .HasColumnName("NgayNhanDP");
            entity.Property(e => e.NgaySinh).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoCongTy).HasColumnType("datetime");
            entity.Property(e => e.NotKpis).HasColumnName("NotKPIs");
            entity.Property(e => e.QuanHe).HasMaxLength(100);
            entity.Property(e => e.QuanLyGt).HasColumnName("QuanLyGT");
            entity.Property(e => e.SoCmnd)
                .HasMaxLength(30)
                .HasColumnName("SoCMND");
            entity.Property(e => e.SoTt5phutNv).HasColumnName("SoTT5PhutNV");
            entity.Property(e => e.StDuyetMaNv).HasColumnName("StDuyet_MaNV");
            entity.Property(e => e.StDuyetMaPb).HasColumnName("StDuyet_MaPB");
            entity.Property(e => e.StNhomMaNv).HasColumnName("StNhom_MaNV");
            entity.Property(e => e.StNhomMaPb)
                .HasMaxLength(250)
                .HasColumnName("StNhom_MaPB");
            entity.Property(e => e.TapTinCv)
                .HasMaxLength(500)
                .HasColumnName("TapTinCV");
            entity.Property(e => e.TenKhongDau).HasMaxLength(50);
            entity.Property(e => e.TenUserSd)
                .HasMaxLength(50)
                .HasColumnName("TenUserSD");
            entity.Property(e => e.ThoiHanDp).HasColumnName("ThoiHanDP");
            entity.Property(e => e.Tmp).HasMaxLength(255);
            entity.Property(e => e.TrinhDo).HasMaxLength(30);
            entity.Property(e => e.UsrRole).HasColumnName("USR_ROLE");

            entity.HasOne(d => d.MaPbNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaPb)
                .HasConstraintName("FK_NhanVien_BoPhan");

            entity.HasOne(d => d.UsrRoleNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.UsrRole)
                .HasConstraintName("FK_NhanVien_Role");
        });

        modelBuilder.Entity<QuyenSd>(entity =>
        {
            entity.HasKey(e => e.TenUser).HasName("PK__QuyenSD__2C131FEBBE0C4A6F");

            entity.ToTable("QuyenSD");

            entity.Property(e => e.TenUser).HasMaxLength(50);
            entity.Property(e => e.ChiNhanh).HasMaxLength(250);
            entity.Property(e => e.FontMenu).HasMaxLength(150);
            entity.Property(e => e.FontSys).HasMaxLength(150);
            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.IdUser).ValueGeneratedOnAdd();
            entity.Property(e => e.Idud)
                .HasMaxLength(50)
                .HasColumnName("IDUD");
            entity.Property(e => e.KeyDoticom)
                .HasMaxLength(250)
                .HasColumnName("KeyDOTICOM");
            entity.Property(e => e.LoaiPm).HasColumnName("LoaiPM");
            entity.Property(e => e.LockCong).HasColumnName("Lock_Cong");
            entity.Property(e => e.LuuTru).HasMaxLength(150);
            entity.Property(e => e.MaNv)
                .HasMaxLength(50)
                .HasColumnName("MaNV");
            entity.Property(e => e.MaPb).HasColumnName("MaPB");
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.PathDataFile).HasMaxLength(150);
            entity.Property(e => e.PathImg).HasMaxLength(150);
            entity.Property(e => e.PhanNhomQl).HasColumnName("PhanNhomQL");
            entity.Property(e => e.PhanQuyenPos).HasColumnName("PhanQuyenPOS");
            entity.Property(e => e.QuyenTruyCap)
                .HasMaxLength(350)
                .IsUnicode(false);
            entity.Property(e => e.QuyenTruyCapWeb)
                .HasMaxLength(350)
                .IsUnicode(false);
            entity.Property(e => e.SendPassWord).HasMaxLength(50);
            entity.Property(e => e.SendUserName).HasMaxLength(50);
            entity.Property(e => e.SmtpServer).HasMaxLength(50);
            entity.Property(e => e.StDayOff).HasMaxLength(250);
            entity.Property(e => e.TapTinCc)
                .HasMaxLength(150)
                .HasColumnName("TapTinCC");
            entity.Property(e => e.UyQuyen).HasMaxLength(50);

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.QuyenSds)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK_Account_NhanVien");

            entity.HasOne(d => d.MaPbNavigation).WithMany(p => p.QuyenSds)
                .HasForeignKey(d => d.MaPb)
                .HasConstraintName("FK_Account_BoPhan");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
