using HRPortal.DAL;
using HRPortal.Models;
using Microsoft.AspNetCore.Mvc;

namespace HRPortal.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDAL _dal;

        public EmployeeController(IConfiguration configuration)
        {
            _dal = new EmployeeDAL(configuration);
        }

        [HttpGet]
        public IActionResult Index(EmployeeFilterViewModel? filter)
        {
            filter ??= new EmployeeFilterViewModel();

            filter.Departments = _dal.GetDepartments();
            filter.Shifts = _dal.GetShifts();
            filter.JobTitles = _dal.GetJobTitles();

            filter.Employees = _dal.GetEmployees(
                filter.Name,
                filter.DepartmentId,
                filter.JobTitle,
                filter.ShiftId,
                filter.OnlyActive,
                filter.SortBy
            );

            filter.EmployeeCountByDepartment = _dal.GetEmployeeCountByDepartment();

            return View(filter);
        }
    }
}