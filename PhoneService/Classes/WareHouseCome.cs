using System;
using System.Collections.Generic;

namespace PhoneService.Classes;

public class WareHouseCome
{
    public int Id { get; set; }

    // Kind=Unspecified для timestamp without time zone
    public DateTime CreatedAt { get; set; } = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public string? DocumentNumber { get; set; }
    public string? Comment { get; set; }

    public decimal Total { get; set; } = 0m;

    public ICollection<WareHouseComeElement> Elements { get; set; } = new List<WareHouseComeElement>();
}