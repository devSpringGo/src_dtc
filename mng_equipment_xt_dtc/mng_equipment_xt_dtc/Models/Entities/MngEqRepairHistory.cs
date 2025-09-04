using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqRepairHistory
{
    public int RhId { get; set; }

    public int RhIdEquip { get; set; }

    public string? RhIdTechnical { get; set; }

    public int? RhIdReq { get; set; }

    public DateTime? RhCreatedDate { get; set; }

    public DateTime? RhEstimateDate { get; set; }

    public DateTime? RhRepairDate { get; set; }

    public string? RhDescription { get; set; }

    public decimal? RhCost { get; set; }

    public int? RhTypeRepair { get; set; }

    public string? RhApproveBy { get; set; }

    public bool? RhStatus { get; set; }

    public virtual ICollection<MngEqRepairSparepart> MngEqRepairSpareparts { get; set; } = new List<MngEqRepairSparepart>();

    public virtual MngEqEquipment RhIdEquipNavigation { get; set; } = null!;

    public virtual MngEqRepairRequest? RhIdReqNavigation { get; set; }

    public virtual NhanVien? RhIdTechnicalNavigation { get; set; }
}
