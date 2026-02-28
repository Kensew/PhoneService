namespace PhoneService.Classes;

public class ListOfWorkByOrder
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int WorkId { get; set; }
    public Work? Work { get; set; }

    public int Qty { get; set; } = 1;

    public decimal UnitPrice { get; set; } = 0m;
    public decimal Discount { get; set; } = 0m;
    public decimal LineTotal { get; set; } = 0m;
}