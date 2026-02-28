namespace PhoneService.Classes;

public class OrderSparePart
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int SparePartId { get; set; }
    public SparePart? SparePart { get; set; }

    public int Qty { get; set; } = 1;

    public decimal UnitPrice { get; set; } = 0m;
    public decimal LineTotal { get; set; } = 0m;

    public bool FromStock { get; set; } = true;
}