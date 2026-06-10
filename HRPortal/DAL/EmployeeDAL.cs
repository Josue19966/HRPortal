using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using HRPortal.Models;

namespace HRPortal.DAL
{
    public class EmployeeDAL
    {
        private readonly string _connectionString;

        public EmployeeDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AdventureWorks")
                ?? throw new InvalidOperationException("Connection string no encontrada en appsettings.json");
        }

        public List<EmployeeViewModel> GetEmployees(
            string? name,
            int? departmentId,
            string? jobTitle,
            int? shiftId,
            bool onlyActive,
            string sortBy = "name")
        {
            var employees = new List<EmployeeViewModel>();

            var sql = @"
                SELECT
                    e.BusinessEntityID,
                    p.FirstName + ' ' + p.LastName  AS FullName,
                    e.JobTitle,
                    d.Name                          AS Department,
                    s.Name                          AS Shift,
                    e.HireDate,
                    e.CurrentFlag                   AS IsActive
                FROM HumanResources.Employee e
                INNER JOIN Person.Person p
                    ON p.BusinessEntityID = e.BusinessEntityID
                INNER JOIN HumanResources.EmployeeDepartmentHistory edh
                    ON edh.BusinessEntityID = e.BusinessEntityID
                   AND edh.EndDate IS NULL
                INNER JOIN HumanResources.Department d
                    ON d.DepartmentID = edh.DepartmentID
                INNER JOIN HumanResources.Shift s
                    ON s.ShiftID = edh.ShiftID
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(name))
                sql += " AND (p.FirstName + ' ' + p.LastName) LIKE @Name";

            if (departmentId.HasValue)
                sql += " AND d.DepartmentID = @DepartmentId";

            if (!string.IsNullOrWhiteSpace(jobTitle))
                sql += " AND e.JobTitle LIKE @JobTitle";

            if (shiftId.HasValue)
                sql += " AND s.ShiftID = @ShiftId";

            if (onlyActive)
                sql += " AND e.CurrentFlag = 1";

            sql += sortBy == "department"
                ? " ORDER BY d.Name, p.LastName, p.FirstName"
                : " ORDER BY p.LastName, p.FirstName";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);

            if (!string.IsNullOrWhiteSpace(name))
                command.Parameters.AddWithValue("@Name", $"%{name}%");

            if (departmentId.HasValue)
                command.Parameters.AddWithValue("@DepartmentId", departmentId.Value);

            if (!string.IsNullOrWhiteSpace(jobTitle))
                command.Parameters.AddWithValue("@JobTitle", $"%{jobTitle}%");

            if (shiftId.HasValue)
                command.Parameters.AddWithValue("@ShiftId", shiftId.Value);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new EmployeeViewModel
                {
                    BusinessEntityID = reader.GetInt32(reader.GetOrdinal("BusinessEntityID")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    JobTitle = reader.GetString(reader.GetOrdinal("JobTitle")),
                    Department = reader.GetString(reader.GetOrdinal("Department")),
                    Shift = reader.GetString(reader.GetOrdinal("Shift")),
                    HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                });
            }

            return employees;
        }

        public List<DepartmentItem> GetDepartments()
        {
            var list = new List<DepartmentItem>();
            const string sql = "SELECT DepartmentID, Name FROM HumanResources.Department ORDER BY Name";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
                list.Add(new DepartmentItem
                {
                    DepartmentId = reader.GetInt16(reader.GetOrdinal("DepartmentID")),
                    Name = reader.GetString(reader.GetOrdinal("Name"))
                });

            return list;
        }

        public List<ShiftItem> GetShifts()
        {
            var list = new List<ShiftItem>();
            const string sql = "SELECT ShiftID, Name FROM HumanResources.Shift ORDER BY Name";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
                list.Add(new ShiftItem
                {
                    ShiftId = reader.GetByte(reader.GetOrdinal("ShiftID")),
                    Name = reader.GetString(reader.GetOrdinal("Name"))
                });

            return list;
        }

        public List<string> GetJobTitles()
        {
            var list = new List<string>();
            const string sql = "SELECT DISTINCT JobTitle FROM HumanResources.Employee ORDER BY JobTitle";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
                list.Add(reader.GetString(0));

            return list;
        }

        public Dictionary<string, int> GetEmployeeCountByDepartment()
        {
            var dict = new Dictionary<string, int>();
            const string sql = @"
                SELECT d.Name AS Department, COUNT(*) AS Total
                FROM HumanResources.Employee e
                INNER JOIN HumanResources.EmployeeDepartmentHistory edh
                    ON edh.BusinessEntityID = e.BusinessEntityID
                   AND edh.EndDate IS NULL
                INNER JOIN HumanResources.Department d
                    ON d.DepartmentID = edh.DepartmentID
                WHERE e.CurrentFlag = 1
                GROUP BY d.Name
                ORDER BY Total DESC";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
                dict[reader.GetString(0)] = reader.GetInt32(1);

            return dict;
        }
    }
}