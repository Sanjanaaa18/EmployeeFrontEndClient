using EmployeeFrontEndClient.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Text.Json;

namespace EmployeeFrontEndClient.Pages
{

    public class CreateModel : PageModel
    {
        private readonly EmployeeService _service;

        public CreateModel(EmployeeService service)
        {
            _service = service;
        }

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

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Fix: Pass all required constructor parameters for EmployeeModel.
            var employee = new EmployeeModel(
                0, // Id
                Name,
                Role,
                Email,
                Address
            );

            await _service.AddEmployee(employee);

            return RedirectToPage("EmployeeList");
        }
    }
}

public class EmployeeService
{
    public EmployeeService() { }

    public async Task<List<EmployeeModel>> GetEmployees()
    {
        try
        {
            HttpClient client = new HttpClient(); // needed for consuming a web api
            await using Stream stream =
                await client.GetStreamAsync("https://localhost:7021/api/Employee");


            var employees =
                        await JsonSerializer.DeserializeAsync<List<EmployeeModel>>(stream);
            //return sandwiches ?? new();// Initialize a new instance of List<Repository> class
            return employees;                          // which is empty and has default initial capacity.
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public async Task<EmployeeModel> AddEmployee(EmployeeModel employee)
    {
        try
        {
            HttpClient client = new HttpClient(); // needed for consuming a web api
            var response = await client.PostAsJsonAsync("https://localhost:7021/api/Employee", employee);
            response.EnsureSuccessStatusCode();
            var addedEmployee = await response.Content.ReadFromJsonAsync<EmployeeModel>();
            return addedEmployee;
        }
        catch (Exception ex)
        {
            throw;
        }

    }
    public async Task<bool> UpdateEmployee(int id, EmployeeModel employee)
    {

        HttpClient client = new HttpClient(); // needed for consuming a web api
        var response = await client.PutAsJsonAsync($"https://localhost:7021/api/Employee/{employee.Id}", employee);
        if (response.IsSuccessStatusCode)
        {
            return true;
        }
        return false;
    }

    public async Task<bool> DeleteEmployee(int Id)
    {
        HttpClient client=new HttpClient();
        var response = await client.DeleteAsync($"https://localhost:7021/api/Employee/{Id}");
        if (response.IsSuccessStatusCode)
        {
            return true;
        }
        return false;

    }


    public async Task<EmployeeModel> GetEmployeeById(int id)
        {
            HttpClient client = new HttpClient();
        var response = await client.GetAsync($"https://localhost:7021/api/Employee/{id}");

        
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<EmployeeModel>();
            }
            return null;
        }
    }
   

