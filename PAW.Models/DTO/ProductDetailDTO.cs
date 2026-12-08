using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

/// <summary>
/// Producto junto con su categoria, inventario y supplier asociados.
/// </summary>
public class ProductDetailDTO
{
    [JsonPropertyName("product")]
    public ProductDTO Product { get; set; } = new();

    [JsonPropertyName("category")]
    public CategoryDTO? Category { get; set; }

    [JsonPropertyName("inventory")]
    public InventoryDTO? Inventory { get; set; }

    [JsonPropertyName("supplier")]
    public SupplierDTO? Supplier { get; set; }

    public static ProductDetailDTO ConvertFrom(Product product)
    {
        return new ProductDetailDTO
        {
            Product = ProductDTO.ConvertFrom(product),
            Category = product.Category == null ? null : CategoryDTO.ConvertFrom(product.Category),
            Inventory = product.Inventory == null ? null : InventoryDTO.ConvertFrom(product.Inventory),
            Supplier = product.Supplier == null ? null : SupplierDTO.ConvertFrom(product.Supplier)
        };
    }
}
