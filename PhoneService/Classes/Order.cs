using System;
using System.Collections.Generic;

namespace PhoneService.Classes;

public class Order
{
    public int Id { get; set; }


    public DateTime CreatedAt { get; set; } = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
    public DateTime? ClosedAt { get; set; }

    public int DeviceId { get; set; }
    public Device? Device { get; set; }

    public int StatusId { get; set; }
    public OrderStatus? Status { get; set; }

    public int? MasterId { get; set; }
    public User? Master { get; set; }

    public string? ProblemDescription { get; set; }
    public string? ResultNotes { get; set; }

    public decimal LaborTotal { get; set; } = 0m;
    public decimal PartsTotal { get; set; } = 0m;
    public decimal Total { get; set; } = 0m;

    public ICollection<ListOfWorkByOrder> Works { get; set; } = new List<ListOfWorkByOrder>();
    public ICollection<OrderSparePart> Parts { get; set; } = new List<OrderSparePart>();
}