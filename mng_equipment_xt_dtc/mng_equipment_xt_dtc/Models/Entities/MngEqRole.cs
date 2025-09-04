using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqRole
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}
