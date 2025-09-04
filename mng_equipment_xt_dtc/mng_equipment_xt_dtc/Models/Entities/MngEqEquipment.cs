using System;
using System.Collections.Generic;

namespace mng_equipment_xt_dtc.Models.Entities;

public partial class MngEqEquipment
{
    public int EquipId { get; set; }

    public int? EquipIdDept { get; set; }

    public int? EquipSupplier { get; set; }

    public string? EquipIdUser { get; set; }

    public string EquipName { get; set; } = null!;

    public int? EquipType { get; set; }

    public DateTime? EquipPurchaseDate { get; set; }

    public DateTime? EquipWarrantyEndDate { get; set; }

    public string? EquipStatus { get; set; }

    public decimal? EquipOriginalCost { get; set; }

    public int? EquipUsefulTime { get; set; }

    public decimal? EquipResidualVal { get; set; }

    public string? EquipQrCode { get; set; }

    public virtual BoPhan? EquipIdDeptNavigation { get; set; }

    public virtual NhanVien? EquipIdUserNavigation { get; set; }

    public virtual MngEqSupplier? EquipSupplierNavigation { get; set; }

    public virtual MngEqEquipmentType? EquipTypeNavigation { get; set; }

    public virtual ICollection<MngEqLiquidationDetail> MngEqLiquidationDetails { get; set; } = new List<MngEqLiquidationDetail>();

    public virtual ICollection<MngEqRepairHistory> MngEqRepairHistories { get; set; } = new List<MngEqRepairHistory>();

    public virtual ICollection<MngEqRepairRequest> MngEqRepairRequests { get; set; } = new List<MngEqRepairRequest>();

    public virtual ICollection<MngEqTransfer> MngEqTransfers { get; set; } = new List<MngEqTransfer>();

    public virtual ICollection<MngEqUsageHistory> MngEqUsageHistories { get; set; } = new List<MngEqUsageHistory>();
}
