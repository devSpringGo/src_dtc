using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqTransfer
{
    public int TrnId { get; set; }

    public int TrnIdEquip { get; set; }

    public int TrnIdDeptFrom { get; set; }

    public int TrnIdDeptTo { get; set; }

    public DateTime? TrnDateFrom { get; set; }

    public DateTime? TrnDateTo { get; set; }

    public string? TrnApproveBy { get; set; }

    public int? TrnStatus { get; set; }

    public virtual BoPhan TrnIdDeptFromNavigation { get; set; } = null!;

    public virtual BoPhan TrnIdDeptToNavigation { get; set; } = null!;

    public virtual MngEqEquipment TrnIdEquipNavigation { get; set; } = null!;
}
