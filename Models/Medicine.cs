using System.ComponentModel.DataAnnotations;

namespace MediReserve.Models;

public class Medicine
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public int Quantity { get; set; }

    public string PharmacyUserId { get; set; } = string.Empty;

    public string PharmacyName { get; set; } = string.Empty;
}

public class MedicineSearchResult
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public string PharmacyName { get; set; } = string.Empty;
}
