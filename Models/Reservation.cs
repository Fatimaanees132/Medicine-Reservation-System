using System.ComponentModel.DataAnnotations;

namespace MediReserve.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    public int MedicineId { get; set; }

    [Required]
    public string CustomerUserId { get; set; } = string.Empty;

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    public string PharmacyName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; } = 1;

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
