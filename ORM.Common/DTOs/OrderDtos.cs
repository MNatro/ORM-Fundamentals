using ORM.Common.Enums;
using ORM.Common.Models;

namespace ORM.Common.DTOs;

public class OrderFilterDto
{
    public int? Month { get; set; }
    public int? Year { get; set; }
    public OrderStatus? Status { get; set; }
    public int? ProductId { get; set; }
}

public class BulkDeleteOrderDto
{
    public int? Month { get; set; }
    public int? Year { get; set; }
    public OrderStatus? Status { get; set; }
    public int? ProductId { get; set; }
}
