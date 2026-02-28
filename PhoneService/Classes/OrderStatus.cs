using System.Collections.Generic;

namespace PhoneService.Classes;

public class OrderStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; } = 0;
    public bool IsFinal { get; set; } = false;
    public bool IsCanceled { get; set; } = false;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}