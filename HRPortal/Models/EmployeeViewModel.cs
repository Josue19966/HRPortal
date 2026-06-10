namespace HRPortal.Models
{
    public class EmployeeViewModel
    {
        public int BusinessEntityID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Shift { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }

        public string Seniority
        {
            get
            {
                var years = (int)((DateTime.Today - HireDate).TotalDays / 365.25);
                var months = (int)(((DateTime.Today - HireDate).TotalDays % 365.25) / 30.44);
                if (years > 0)
                    return $"{years} año(s), {months} mes(es)";
                return $"{months} mes(es)";
            }
        }
    }
}