using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class QuyenSd
{
    public int IdUser { get; set; }

    public string TenUser { get; set; } = null!;

    public string? MaNv { get; set; }

    public int? MaPb { get; set; }

    public string? Password { get; set; }

    public string? PhanQuyen { get; set; }

    public bool TruyCap { get; set; }

    public string? GhiChu { get; set; }

    public byte? LoaiPm { get; set; }

    public string? QuyenTruyCap { get; set; }

    public string? PhanNhomQl { get; set; }

    public int? DuocPhep { get; set; }

    public string? Idud { get; set; }

    public string? TaiLieuUser { get; set; }

    public string? ShareFile { get; set; }

    public string? StDayOff { get; set; }

    public string? ChiNhanh { get; set; }

    public string? SendPassWord { get; set; }

    public string? SendUserName { get; set; }

    public int? SmtpServerPort { get; set; }

    public string? SmtpServer { get; set; }

    public string? QuyenTruyCapWeb { get; set; }

    public byte? SmtpDeadline { get; set; }

    public string? UyQuyen { get; set; }

    public byte? AutSale { get; set; }

    public string? PathDataFile { get; set; }

    public string? PathImg { get; set; }

    public int? IdMay { get; set; }

    public string? TapTinCc { get; set; }

    public string? KeyDoticom { get; set; }

    public string? LuuTru { get; set; }

    public string? FontSys { get; set; }

    public string? PhanQuyenPos { get; set; }

    public string? FontMenu { get; set; }

    public byte? LockCong { get; set; }

    public bool? Status { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }

    public virtual BoPhan? MaPbNavigation { get; set; }
}
