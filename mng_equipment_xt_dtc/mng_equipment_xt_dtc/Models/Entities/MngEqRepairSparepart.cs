using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqRepairSparepart
{
    public int RspId { get; set; }

    public int RspIdRepair { get; set; }

    public string RspPartName { get; set; } = null!;

    public int RspQuantity { get; set; }

    public decimal? RspUnitPrice { get; set; }

    public string? RspNote { get; set; }

    public virtual MngEqRepairHistory RspIdRepairNavigation { get; set; } = null!;
}
