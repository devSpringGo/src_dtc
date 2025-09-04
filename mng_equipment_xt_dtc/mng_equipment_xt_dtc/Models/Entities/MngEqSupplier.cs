using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqSupplier
{
    public int SupId { get; set; }

    public string SupName { get; set; } = null!;

    public string? SupContact { get; set; }

    public string? SupPhone { get; set; }

    public string? SupAddress { get; set; }

    public virtual ICollection<MngEqEquipment> MngEqEquipments { get; set; } = new List<MngEqEquipment>();

    public virtual ICollection<MngEqRepairRequest> MngEqRepairRequests { get; set; } = new List<MngEqRepairRequest>();
}
