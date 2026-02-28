namespace PhoneService.Classes;

public class WareHouse
{
    public int Id { get; set; }

    public int SparePartId { get; set; }
    public SparePart? SparePart { get; set; }

    public int Qty { get; set; } = 0;
    public int MinQty { get; set; } = 0;

    public string? Location { get; set; }

    public decimal AvgPurchasePrice { get; set; } = 0m;
}