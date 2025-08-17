using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ORM.Common.Enums;

namespace ORM.Common.Models;

public class Order
{
    [Key]
    public int Id { get; set; }
    
    public OrderStatus Status { get; set; }
    
    public DateTime CreatedDate { get; set; }
    
    public DateTime UpdatedDate { get; set; }
    
    [ForeignKey("Product")]
    public int ProductId { get; set; }
    
    // Navigation property
    public virtual Product Product { get; set; } = null!;
}
