namespace PhoneService.Classes;

public class WareHouseComeElement
{
    public int Id { get; set; }

    public int WareHouseComeId { get; set; }
    public WareHouseCome? WareHouseCome { get; set; }

    public int SparePartId { get; set; }
    public SparePart? SparePart { get; set; }

    public int Qty { get; set; } = 1;

    public decimal PurchasePrice { get; set; } = 0m;
    public decimal LineTotal { get; set; } = 0m;
}