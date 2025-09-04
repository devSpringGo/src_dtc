using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqLiquidation
{
    public int LiqId { get; set; }

    public string LiqIdUser { get; set; } = null!;

    public DateTime? LiqCreatedDate { get; set; }

    public string? LiqApproveBy { get; set; }

    public string? LisNote { get; set; }

    public virtual NhanVien? LiqApproveByNavigation { get; set; }

    public virtual NhanVien LiqIdUserNavigation { get; set; } = null!;

    public virtual ICollection<MngEqLiquidationDetail> MngEqLiquidationDetails { get; set; } = new List<MngEqLiquidationDetail>();
}
