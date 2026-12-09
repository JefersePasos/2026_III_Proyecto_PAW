using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class UserDTO
{
    [JsonPropertyName("userId")]
    public int UserId { get; set; }
    [JsonPropertyName("username")]
    [Required]
    [StringLength(255)]
    public string? Username { get; set; }
    [JsonPropertyName("email")]
    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }
    [JsonPropertyName("createdAt")]
    public DateTime? CreatedAt { get; set; }
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; set; }
    [JsonPropertyName("lastModified")]
    public DateTime? LastModified { get; set; }
    [JsonPropertyName("modifiedBy")]
    [StringLength(255)]
    public string? ModifiedBy { get; set; }
    [JsonPropertyName("roleId")]
    public int? RoleId { get; set; }
    [JsonPropertyName("lastModifiedBy")]
    public string? LastModifiedBy { get; set; }

    public static UserDTO ConvertFrom(User user)
    {
        // PasswordHash no se expone en el DTO por seguridad
        return new UserDTO
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            LastModified = user.LastModified,
            ModifiedBy = user.ModifiedBy,
            RoleId = user.RoleId,
            LastModifiedBy = user.LastModifiedBy
        };
    }

    public static User ConvertTo(UserDTO dto)
    {
        return new User
        {
            UserId = dto.UserId,
            Username = dto.Username,
            Email = dto.Email,
            CreatedAt = dto.CreatedAt,
            IsActive = dto.IsActive,
            LastModified = dto.LastModified,
            ModifiedBy = dto.ModifiedBy,
            RoleId = dto.RoleId,
            LastModifiedBy = dto.LastModifiedBy
        };
    }
}