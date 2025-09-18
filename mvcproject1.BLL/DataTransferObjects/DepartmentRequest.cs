using System.ComponentModel.DataAnnotations;

namespace mvcproject1.BLL.DataTransferObjects;
public class DepartmentRequest
{
    [Required(ErrorMessage ="Name is required")]
    public string Name { get; set; } = null!;
    [Required(ErrorMessage = "Code is required")]
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
