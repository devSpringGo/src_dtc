using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class BoPhan
{
    public int MaPb { get; set; }

    public string? TenBoPhan { get; set; }

    public string? TenVietTat { get; set; }

    public int? KeyP { get; set; }

    public int? KeyC { get; set; }

    public int? TyTrong1 { get; set; }

    public int? TyTrong2 { get; set; }

    public int? TyTrong3 { get; set; }

    public DateOnly? NgayApDung { get; set; }

    public string? TenUser { get; set; }

    public string? TaiLieuBp { get; set; }

    public int? SoTt { get; set; }

    public int? MaCaLamViec { get; set; }

    public string? PhanLoai { get; set; }

    public string? LuongCb { get; set; }

    public string? StKeyP { get; set; }

    public bool? UnAct { get; set; }

    public string? MailPb { get; set; }

    public int? MaPbtb { get; set; }

    public string? MaBravo { get; set; }

    public short? NhomDinhBien { get; set; }

    public short? FullTuBk { get; set; }

    public short? SoTt5phut { get; set; }

    public bool? DoiThuCanhTranh { get; set; }

    public byte? ChuyenXe { get; set; }

    public virtual ICollection<MngEqEquipment> MngEqEquipments { get; set; } = new List<MngEqEquipment>();

    public virtual ICollection<MngEqTransfer> MngEqTransferTrnIdDeptFromNavigations { get; set; } = new List<MngEqTransfer>();

    public virtual ICollection<MngEqTransfer> MngEqTransferTrnIdDeptToNavigations { get; set; } = new List<MngEqTransfer>();

    public virtual ICollection<MngEqUsageHistory> MngEqUsageHistories { get; set; } = new List<MngEqUsageHistory>();

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();

    public virtual ICollection<QuyenSd> QuyenSds { get; set; } = new List<QuyenSd>();
}
