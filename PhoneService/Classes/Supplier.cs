using System.Collections.Generic;

namespace PhoneService.Classes;

public class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public ICollection<WareHouseCome> Comes { get; set; } = new List<WareHouseCome>();
}