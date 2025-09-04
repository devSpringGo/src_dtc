using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqUsageHistory
{
    public int UhId { get; set; }

    public int UhIdEquip { get; set; }

    public int UhIdDept { get; set; }

    public DateTime? UhStartDate { get; set; }

    public DateTime? UhEndDate { get; set; }

    public virtual BoPhan UhIdDeptNavigation { get; set; } = null!;

    public virtual MngEqEquipment UhIdEquipNavigation { get; set; } = null!;
}
