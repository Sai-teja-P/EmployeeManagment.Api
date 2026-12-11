using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi;

[Table("Employees")]
public class EmployeeEntity
{
    // EF Core discovers mapped properties named Id or <EntityClassName>Id as primary keys by convention. Therefore, [Key] is not required here.
    [DatabaseGenerated(DatabaseGeneratedOption.None)]//EF core will geneeate identy keys for primary key Id or "<EntitiyClassName>Id" 
    public int Id { get; set; }

    [Required] 
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string DeptName { get; set; } = string.Empty;

    [Precision(18, 2)]	
    public decimal Salary { get; set; }

    [MaxLength(254)]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? ManagerName { get; set; }
}