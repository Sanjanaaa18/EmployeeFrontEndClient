using System.Text.Json.Serialization;

namespace EmployeeFrontEndClient.Model
{
    public record class EmployeeModel(
        [property:JsonPropertyName("id")] int Id,
        [property:JsonPropertyName("name")] string Name,
        [property:JsonPropertyName("role")] string Role,
        [property:JsonPropertyName("email")] string Email,
        [property:JsonPropertyName("address")] string Address
        );
    
}
