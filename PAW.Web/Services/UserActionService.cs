using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

public interface IUserActionService
{
    Task<IEnumerable<UserActionDTO>> GetUserActionsAsync();
    Task<UserActionDTO> GetUserActionByIdAsync(int id);
    Task<bool> CreateUserActionAsync(UserActionDTO dto);
    Task<bool> UpdateUserActionAsync(int id, UserActionDTO dto);
    Task<bool> DeleteUserActionAsync(int id);
}

public class UserActionService : ServiceBase, IUserActionService
{
    private const string _path = "UserAction";
    private readonly IRestProvider _restProvider;

    public UserActionService(IRestProvider restProvider)
    {
        _restProvider = restProvider;
    }

    public async Task<IEnumerable<UserActionDTO>> GetUserActionsAsync()
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        var items = await JsonProvider.DeserializeAsync<IEnumerable<UserActionDTO>>(response);
        return items;
    }

    public async Task<UserActionDTO> GetUserActionByIdAsync(int id)
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id.ToString());
        return await JsonProvider.DeserializeAsync<UserActionDTO>(response);
    }

    public async Task<bool> CreateUserActionAsync(UserActionDTO dto)
    {
        var response = await _restProvider.PostAsync(SetPathUrl(_path), JsonProvider.Serialize(dto));
        return bool.Parse(response);
    }

    public async Task<bool> UpdateUserActionAsync(int id, UserActionDTO dto)
    {
        var response = await _restProvider.PutAsync(SetPathUrl(_path), id.ToString(), JsonProvider.Serialize(dto));
        return bool.Parse(response);
    }

    public async Task<bool> DeleteUserActionAsync(int id)
    {
        var response = await _restProvider.DeleteAsync(SetPathUrl(_path), id.ToString());
        return bool.Parse(response);
    }
}
