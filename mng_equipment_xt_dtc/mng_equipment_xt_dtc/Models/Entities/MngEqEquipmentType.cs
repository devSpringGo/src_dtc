using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqEquipmentType
{
    public int EqTypeId { get; set; }

    public string EqTypeName { get; set; } = null!;

    public virtual ICollection<MngEqEquipment> MngEqEquipments { get; set; } = new List<MngEqEquipment>();
}
