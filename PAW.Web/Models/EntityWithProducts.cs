using PAW.Models.DTO;

namespace PAW.Web.Models;

/// <summary>
/// Una entidad (categoria, supplier, inventario) junto con los productos asociados.
/// </summary>
public class EntityWithProducts<T>
{
    public T Entity { get; set; } = default!;
    public IReadOnlyList<ProductDTO> Products { get; set; } = [];
}
