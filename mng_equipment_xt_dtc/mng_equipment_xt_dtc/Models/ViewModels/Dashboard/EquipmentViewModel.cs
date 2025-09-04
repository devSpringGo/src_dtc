namespace mng_equipment_xt_dtc.Models.ViewModels.Dashboard
{
    public class EquipmentViewModel
    {
        public string? IdEquip { get; set; }
        public string? NameEquip { get; set; }
        public string? NameDept { get; set; }
        public int TotalEquip { get; set; } = 0;
        public string? TypeEquip { get; set; } //cate: computer, table,...
        public double OriginalCost { get; set; }
        public double ResidualCost { get; set; } //follow with fomula in docs
        public double CostRepair { get; set; }
        public int NumberRepair { get; set; } = 0;
        public string? EquipStatus { get; set; } //status: active, transfer, eliquitaion,....
    }
}
