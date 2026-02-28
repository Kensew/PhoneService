using System.Collections.Generic;

namespace PhoneService.Classes;

public class Device
{
    public int Id { get; set; }

    public int DeviceTypeId { get; set; }
    public DeviceType? DeviceType { get; set; }

    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    public string? SerialNumber { get; set; }

    public string? ClientName { get; set; }
    public string? ClientPhone { get; set; }

    public string? Notes { get; set; }

    // NEW: владелец устройства (для Client)
    public int? UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}