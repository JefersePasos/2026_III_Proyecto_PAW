using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PAW.Models.DTO;

public class RoleDTO
{
    [JsonPropertyName("roleId")]
    public int RoleId { get; set; }
    [JsonPropertyName("roleName")]
    [Required]
    [StringLength(255)]
    public string? RoleName { get; set; }

    public static RoleDTO ConvertFrom(Role role)
    {
        return new RoleDTO
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName
        };
    }

    public static Role ConvertTo(RoleDTO dto)
    {
        return new Role
        {
            RoleId = dto.RoleId,
            RoleName = dto.RoleName
        };
    }
}