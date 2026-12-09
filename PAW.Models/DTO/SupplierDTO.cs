using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class SupplierDTO
{
    [JsonPropertyName("supplierId")]
    public int SupplierId { get; set; }
    [JsonPropertyName("supplierName")]
    [Required]
    [StringLength(255)]
    public string? SupplierName { get; set; }
    [JsonPropertyName("contactName")]
    [StringLength(255)]
    public string? ContactName { get; set; }
    [JsonPropertyName("contactTitle")]
    [StringLength(255)]
    public string? ContactTitle { get; set; }
    [JsonPropertyName("phone")]
    [StringLength(255)]
    public string? Phone { get; set; }
    [JsonPropertyName("address")]
    [StringLength(1000)]
    public string? Address { get; set; }
    [JsonPropertyName("city")]
    [StringLength(255)]
    public string? City { get; set; }
    [JsonPropertyName("country")]
    [StringLength(255)]
    public string? Country { get; set; }
    [JsonPropertyName("lastModified")]
    public DateTime? LastModified { get; set; }
    [JsonPropertyName("modifiedBy")]
    [StringLength(255)]
    public string? ModifiedBy { get; set; }

    public static SupplierDTO ConvertFrom(Supplier supplier)
    {
        return new SupplierDTO
        {
            SupplierId = supplier.SupplierId,
            SupplierName = supplier.SupplierName,
            ContactName = supplier.ContactName,
            ContactTitle = supplier.ContactTitle,
            Phone = supplier.Phone,
            Address = supplier.Address,
            City = supplier.City,
            Country = supplier.Country,
            LastModified = supplier.LastModified,
            ModifiedBy = supplier.ModifiedBy
        };
    }

    public static Supplier ConvertTo(SupplierDTO dto)
    {
        return new Supplier
        {
            SupplierId = dto.SupplierId,
            SupplierName = dto.SupplierName,
            ContactName = dto.ContactName,
            ContactTitle = dto.ContactTitle,
            Phone = dto.Phone,
            Address = dto.Address,
            City = dto.City,
            Country = dto.Country,
            LastModified = dto.LastModified,
            ModifiedBy = dto.ModifiedBy
        };
    }
}