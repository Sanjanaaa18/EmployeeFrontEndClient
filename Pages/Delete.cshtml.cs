using EmployeeFrontEndClient.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeFrontEndClient.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly EmployeeService _service;

        public DeleteModel(EmployeeService service)
        {
            _service = service;
        }

        [BindProperty]
        public EmployeeModel Employee { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Employee = await _service.GetEmployeeById(id);

            if (Employee == null)
            {
                return NotFound();
            }

            return Page();
        }

        

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _service.DeleteEmployee(id);
            return RedirectToPage("EmployeeList");
        }
    }
}

        

