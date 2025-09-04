using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqLiquidationDetail
{
    public int LdtlId { get; set; }

    public int LdtlIdLiq { get; set; }

    public int LdtlIdEquip { get; set; }

    public int? LdtlNumber { get; set; }

    public decimal? LdtlPriceEstimate { get; set; }

    public decimal? LdtlPriceSell { get; set; }

    public string? LdtlReason { get; set; }

    public virtual MngEqEquipment LdtlIdEquipNavigation { get; set; } = null!;

    public virtual MngEqLiquidation LdtlIdLiqNavigation { get; set; } = null!;
}
