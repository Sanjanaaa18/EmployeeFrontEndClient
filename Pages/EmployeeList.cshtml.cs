using EmployeeFrontEndClient.Model;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeFrontEndClient.Pages
{
    public class EmployeeListModel : PageModel
    {
        private readonly EmployeeService _service;

        public EmployeeListModel(EmployeeService employeeService)
        {
            _service = employeeService;
        }

        // Now this is just a list, not a Task
        public List<EmployeeModel> Employees { get; set; } = new();

        public async Task OnGetAsync()
        {
            Employees = await _service.GetEmployees();
        }
    }
}
