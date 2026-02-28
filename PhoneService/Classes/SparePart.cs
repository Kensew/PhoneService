using System.Collections.Generic;

namespace PhoneService.Classes;

public class SparePart
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? PartNumber { get; set; }
    public string? Compatibility { get; set; }

    public decimal SellPrice { get; set; } = 0m;

    public bool IsArchived { get; set; } = false;

    public WareHouse? WareHouse { get; set; }
    public ICollection<OrderSparePart> InOrders { get; set; } = new List<OrderSparePart>();
    public ICollection<WareHouseComeElement> InComes { get; set; } = new List<WareHouseComeElement>();
}