using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqRepairRequest
{
    public int ReqId { get; set; }

    public int ReqIdEquip { get; set; }

    public string ReqIdUser { get; set; } = null!;

    public DateTime? ReqDate { get; set; }

    public string? ReqUrgencyLevel { get; set; }

    public string? ReqDescription { get; set; }

    public string? ReqImgPath { get; set; }

    public int? ReqSupplier { get; set; }

    public int? ReqStatus { get; set; }

    public virtual ICollection<MngEqRepairHistory> MngEqRepairHistories { get; set; } = new List<MngEqRepairHistory>();

    public virtual MngEqEquipment ReqIdEquipNavigation { get; set; } = null!;

    public virtual NhanVien ReqIdUserNavigation { get; set; } = null!;

    public virtual MngEqSupplier? ReqSupplierNavigation { get; set; }
}
