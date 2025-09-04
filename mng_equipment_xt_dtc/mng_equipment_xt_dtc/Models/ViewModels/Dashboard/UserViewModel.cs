namespace mng_equipment_xt_dtc.Models.ViewModels.Dashboard
{
    public class UserViewModel
    {
        public string? NameUser { get; set; }
        public string? RoleUser { get; set; }
        public string? IdUser { get; set; }
        public string? EmailUser { get; set; }
        public int TotalAdmin { get; set; } = 0;
        public int TotalManage { get; set; } = 0;
        public int TotalStaff { get; set; } = 0;
        public int IdDept { get; set; }
        public string? NameDept { get; set; }
        public int TotalDept { get; set; } = 0;
        public string? AccStatus { get; set; }
    }
}
