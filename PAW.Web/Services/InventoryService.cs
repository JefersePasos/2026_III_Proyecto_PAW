using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

public interface IInventoryService
{
    Task<IEnumerable<InventoryDTO>> GetInventoriesAsync();
    Task<InventoryDTO> GetInventoryByIdAsync(int id);
    Task<bool> CreateInventoryAsync(InventoryDTO dto);
    Task<bool> UpdateInventoryAsync(int id, InventoryDTO dto);
    Task<bool> DeleteInventoryAsync(int id);
}

public class InventoryService : ServiceBase, IInventoryService
{
    private const string _path = "Inventory";
    private readonly IRestProvider _restProvider;

    public InventoryService(IRestProvider restProvider)
    {
        _restProvider = restProvider;
    }

    public async Task<IEnumerable<InventoryDTO>> GetInventoriesAsync()
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        var items = await JsonProvider.DeserializeAsync<IEnumerable<InventoryDTO>>(response);
        return items;
    }

    public async Task<InventoryDTO> GetInventoryByIdAsync(int id)
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id.ToString());
        return await JsonProvider.DeserializeAsync<InventoryDTO>(response);
    }

    public async Task<bool> CreateInventoryAsync(InventoryDTO dto)
    {
        var response = await _restProvider.PostAsync(SetPathUrl(_path), JsonProvider.Serialize(dto));
        return bool.Parse(response);
    }

    public async Task<bool> UpdateInventoryAsync(int id, InventoryDTO dto)
    {
        var response = await _restProvider.PutAsync(SetPathUrl(_path), id.ToString(), JsonProvider.Serialize(dto));
        return bool.Parse(response);
    }

    public async Task<bool> DeleteInventoryAsync(int id)
    {
        var response = await _restProvider.DeleteAsync(SetPathUrl(_path), id.ToString());
        return bool.Parse(response);
    }
}
