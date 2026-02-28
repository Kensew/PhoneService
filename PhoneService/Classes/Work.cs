using System.Collections.Generic;

namespace PhoneService.Classes;

public class Work
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public decimal BasePrice { get; set; } = 0m;
    public int DefaultDurationMinutes { get; set; } = 0;

    public bool IsArchived { get; set; } = false;

    public ICollection<ListOfWorkByOrder> InOrders { get; set; } = new List<ListOfWorkByOrder>();
}