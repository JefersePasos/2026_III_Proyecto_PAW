using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class InventoryDTO
{
    [JsonPropertyName("inventoryId")]
    public int InventoryId { get; set; }
    [JsonPropertyName("unitPrice")]
    [Range(0, 99999999.99)]
    public decimal? UnitPrice { get; set; }
    [JsonPropertyName("unitsInStock")]
    [Range(0, int.MaxValue)]
    public int? UnitsInStock { get; set; }
    [JsonPropertyName("lastUpdated")]
    public DateTime? LastUpdated { get; set; }
    [JsonPropertyName("productId")]
    public int? ProductId { get; set; }
    [JsonPropertyName("dateAdded")]
    public DateTime? DateAdded { get; set; }
    [JsonPropertyName("modifiedBy")]
    [StringLength(255)]
    public string? ModifiedBy { get; set; }

    public static InventoryDTO ConvertFrom(Inventory inventory)
    {
        return new InventoryDTO
        {
            InventoryId = inventory.InventoryId,
            UnitPrice = inventory.UnitPrice,
            UnitsInStock = inventory.UnitsInStock,
            LastUpdated = inventory.LastUpdated,
            ProductId = inventory.ProductId,
            DateAdded = inventory.DateAdded,
            ModifiedBy = inventory.ModifiedBy
        };
    }

    public static Inventory ConvertTo(InventoryDTO dto)
    {
        return new Inventory
        {
            InventoryId = dto.InventoryId,
            UnitPrice = dto.UnitPrice,
            UnitsInStock = dto.UnitsInStock,
            LastUpdated = dto.LastUpdated,
            ProductId = dto.ProductId,
            DateAdded = dto.DateAdded,
            ModifiedBy = dto.ModifiedBy
        };
    }
}