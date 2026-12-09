using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class ProductDTO
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("productId")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "The name is required.")]
    [StringLength(255)]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [Range(0, 5, ErrorMessage = "The rating must be between 0 and 5.")]
    [JsonPropertyName("rating")]
    public decimal Rating { get; set; }

    [Display(Name = "Category")]
    [JsonPropertyName("categoryId")]
    public int? CategoryId { get; set; }

    [Display(Name = "Supplier")]
    [JsonPropertyName("supplierId")]
    public int? SupplierId { get; set; }

    [Display(Name = "Inventory")]
    [JsonPropertyName("inventoryId")]
    public int? InventoryId { get; set; }

    [Display(Name = "Modified By")]
    [JsonPropertyName("modifiedBy")]
    public string? ModifiedBy { get; set; }

    [Display(Name = "Created By")]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; set; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }

    [JsonPropertyName("createdDate")]
    public DateTime CreatedDate { get; set; }

    [JsonPropertyName("modifiedDate")]
    public DateTime ModifiedDate { get; set; }

    public static ProductDTO ConvertFrom(Product product)
    {
        return new ProductDTO
        {
            // Guid estable: se deriva del ProductId, asi no cambia entre consultas
            Id = new Guid(product.ProductId, 0, 0, new byte[8]),
            ProductId = product.ProductId,
            Name = product.ProductName!,
            Description = product.Description,
            Rating = product.Rating ?? 0,
            CategoryId = product.CategoryId,
            SupplierId = product.SupplierId,
            InventoryId = product.InventoryId,
            ModifiedBy = product.ModifiedBy,
            CreatedBy = product.CreatedBy,
            Comments = string.Empty, // Assuming comments are not present in the Product entity
            CreatedDate = product.LastModified ?? DateTime.Now, // Assuming LastModified is used as CreatedDate
            ModifiedDate = product.LastModified ?? DateTime.Now // Assuming LastModified is used as ModifiedDate
        };
    }

    public static Product ConvertTo(ProductDTO productDTO)
    {
        return new Product
        {
            ProductId = productDTO.ProductId,
            ProductName = productDTO.Name,
            Description = productDTO.Description,
            Rating = productDTO.Rating,
            CategoryId = productDTO.CategoryId,
            SupplierId = productDTO.SupplierId,
            InventoryId = productDTO.InventoryId,
            ModifiedBy = productDTO.ModifiedBy,
            CreatedBy = productDTO.CreatedBy,
            CreatedDate = productDTO.CreatedDate,
            LastModified = productDTO.ModifiedDate
        };
    }
}
