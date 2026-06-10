namespace HRPortal.Models
{
    public class EmployeeFilterViewModel
    {
        public string? Name { get; set; }
        public int? DepartmentId { get; set; }
        public string? JobTitle { get; set; }
        public int? ShiftId { get; set; }
        public bool OnlyActive { get; set; } = true;
        public string SortBy { get; set; } = "name";

        public List<DepartmentItem> Departments { get; set; } = new();
        public List<ShiftItem> Shifts { get; set; } = new();
        public List<string> JobTitles { get; set; } = new();

        public List<EmployeeViewModel> Employees { get; set; } = new();
        public Dictionary<string, int> EmployeeCountByDepartment { get; set; } = new();
    }

    public class DepartmentItem
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ShiftItem
    {
        public int ShiftId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}