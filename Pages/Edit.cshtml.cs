using EmployeeFrontEndClient.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EmployeeFrontEndClient.Pages
{
    public class EditModel : PageModel
    {
        private readonly EmployeeService _service;

        public EditModel(EmployeeService service)
        {
            _service = service;
        }

        [BindProperty]
        public int Id { get; set; }

        [BindProperty]
        [Required]
        public string Name { get; set; }

        [BindProperty]
        [Required]
        public string Role { get; set; }

        [BindProperty]
        [Required, EmailAddress]
        public string Email { get; set; }

        [BindProperty]
        public string Address { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var employee = await _service.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }

            // populate fields
            Id = employee.Id;
            Name = employee.Name;
            Role = employee.Role;
            Email = employee.Email;
            Address = employee.Address;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var updatedEmployee = new EmployeeModel(
                Id,
                Name,
                Role,
                Email,
                Address
            );

            await _service.UpdateEmployee(Id,updatedEmployee);

            return RedirectToPage("EmployeeList");
        }
    }
}
