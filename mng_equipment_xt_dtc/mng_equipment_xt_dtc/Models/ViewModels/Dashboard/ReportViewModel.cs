namespace mng_equipment_xt_dtc.Models.ViewModels.Dashboard
{
    public class ReportViewModel
    {
        //user
        public UserViewModel? UserVm {  get; set; } = null;
        //equipment
        public EquipmentViewModel? EquipVm { get; set; } = null;
        //department
        public DepartmentViewModel? DepartmentVm { get; set; } = null;
    }
}
