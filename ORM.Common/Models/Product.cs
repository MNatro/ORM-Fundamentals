using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM.Common.Models;

public class Product
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Description { get; set; }
    
    public decimal Weight { get; set; }
    
    public decimal Height { get; set; }
    
    public decimal Width { get; set; }
    
    public decimal Length { get; set; }
    
    // Navigation property
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
