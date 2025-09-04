using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class NhanVien
{
    public int Id { get; set; }

    public string MaNv { get; set; } = null!;

    public int? MaPb { get; set; }

    public string? HoVaTen { get; set; }

    public string? TenKhongDau { get; set; }

    public string? SoCmnd { get; set; }

    public DateTime? NgaySinh { get; set; }

    public string? DienThoai { get; set; }

    public string? DiaChi { get; set; }

    public string? Email { get; set; }

    public int? MaChucVu { get; set; }

    public string? ChucVu { get; set; }

    public float? TonDau { get; set; }

    public float? NgayNghiCb { get; set; }

    public DateTime? NgayDauLamViec { get; set; }

    public string? Gio { get; set; }

    public string? GhiChu { get; set; }

    public bool Act { get; set; }

    public string? QuanHe { get; set; }

    public float? HeSo { get; set; }

    public string? GioiTinh { get; set; }

    public DateTime? NgayKetThuc { get; set; }

    public DateTime? NgayVaoCongTy { get; set; }

    public DateTime? NgayHetHd { get; set; }

    public string? BiDanh { get; set; }

    public string? Tmp { get; set; }

    public bool QuanLyGt { get; set; }

    public bool DongPhuc { get; set; }

    public DateTime? NgayNhanDp { get; set; }

    public byte? ThoiHanDp { get; set; }

    public DateTime? NgayNghiViec { get; set; }

    public bool? EditTf { get; set; }

    public bool? NotKpis { get; set; }

    public DateTime? NgayCapNhat { get; set; }

    public int MaCc { get; set; }

    public int? MaPbDc { get; set; }

    public DateTime? NgayDc { get; set; }

    public byte? MaTinhLuong { get; set; }

    public bool? AddBkr { get; set; }

    public string? StDuyetMaNv { get; set; }

    public string? StDuyetMaPb { get; set; }

    public string? StNhomMaNv { get; set; }

    public string? StNhomMaPb { get; set; }

    public int? MaBluong { get; set; }

    public string? TenUserSd { get; set; }

    public DateTime? LockKpis { get; set; }

    public short? SoTt5phutNv { get; set; }

    public string? TapTinCv { get; set; }

    public short? DuyetHs { get; set; }

    public string? TrinhDo { get; set; }

    public string? ChoOhienTai { get; set; }

    public DateOnly? NgayBoNhiem { get; set; }

    public int? UsrRole { get; set; }

    public virtual BoPhan? MaPbNavigation { get; set; }

    public virtual ICollection<MngEqEquipment> MngEqEquipments { get; set; } = new List<MngEqEquipment>();

    public virtual ICollection<MngEqLiquidation> MngEqLiquidationLiqApproveByNavigations { get; set; } = new List<MngEqLiquidation>();

    public virtual ICollection<MngEqLiquidation> MngEqLiquidationLiqIdUserNavigations { get; set; } = new List<MngEqLiquidation>();

    public virtual ICollection<MngEqRepairHistory> MngEqRepairHistories { get; set; } = new List<MngEqRepairHistory>();

    public virtual ICollection<MngEqRepairRequest> MngEqRepairRequests { get; set; } = new List<MngEqRepairRequest>();

    public virtual ICollection<QuyenSd> QuyenSds { get; set; } = new List<QuyenSd>();

    public virtual MngEqRole? UsrRoleNavigation { get; set; }
}
