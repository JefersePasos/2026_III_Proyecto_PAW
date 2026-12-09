using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDTO>> GetProductsAsync();
    Task<ProductDTO> GetProductByIdAsync(int id);
    Task<ProductDetailDTO> GetProductDetailAsync(int id);
    Task<bool> CreateProductAsync(ProductDTO dto);
    Task<bool> UpdateProductAsync(int id, ProductDTO dto);
    Task<bool> DeleteProductAsync(int id);
}

public class ProductService : ServiceBase, IProductService
{
    private const string _path = "Product";
    private readonly IRestProvider _restProvider;

    public ProductService(IRestProvider restProvider)
    {
        _restProvider = restProvider;
    }

    public async Task<IEnumerable<ProductDTO>> GetProductsAsync()
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        var products = await JsonProvider.DeserializeAsync<IEnumerable<ProductDTO>>(response);
        return products;
    }

    public async Task<ProductDTO> GetProductByIdAsync(int id)
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id.ToString());
        return await JsonProvider.DeserializeAsync<ProductDTO>(response);
    }

    public async Task<ProductDetailDTO> GetProductDetailAsync(int id)
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), $"{id}/details");
        return await JsonProvider.DeserializeAsync<ProductDetailDTO>(response);
    }

    public async Task<bool> CreateProductAsync(ProductDTO dto)
    {
        var response = await _restProvider.PostAsync(SetPathUrl(_path), JsonProvider.Serialize(dto));
        return bool.Parse(response);
    }

    public async Task<bool> UpdateProductAsync(int id, ProductDTO dto)
    {
        var response = await _restProvider.PutAsync(SetPathUrl(_path), id.ToString(), JsonProvider.Serialize(dto));
        return bool.Parse(response);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var response = await _restProvider.DeleteAsync(SetPathUrl(_path), id.ToString());
        return bool.Parse(response);
    }
}
