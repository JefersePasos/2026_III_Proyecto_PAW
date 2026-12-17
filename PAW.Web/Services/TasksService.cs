using APW.Architecture;
using PAW.Architecture.Providers;
using PAW.Models.DTO;

namespace PAW.Web.Services;

/// <summary>
/// Consume el Minimal API (PAW.MinimalAPI). La direccion base viene de appsettings ("MinimalApi:BaseUrl").
/// </summary>
public interface ITasksService
{
    Task<IEnumerable<PawTaskDTO>> GetTasksAsync();
    Task<PawTaskDTO> GetTaskByIdAsync(int id);
    Task CreateTaskAsync(PawTaskDTO dto);
    Task UpdateTaskAsync(int id, PawTaskDTO dto);
    Task DeleteTaskAsync(int id);
}

public class TasksService : ServiceBase, ITasksService
{
    private const string _path = "tasks";
    private readonly IRestProvider _restProvider;

    public TasksService(IRestProvider restProvider, IConfiguration configuration)
    {
        _restProvider = restProvider;

        var baseUrl = configuration["MinimalApi:BaseUrl"] ?? "https://localhost:7210/";
        BaseUrl = baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/";
    }

    public async Task<IEnumerable<PawTaskDTO>> GetTasksAsync()
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id: null);
        return await JsonProvider.DeserializeAsync<IEnumerable<PawTaskDTO>>(response);
    }

    public async Task<PawTaskDTO> GetTaskByIdAsync(int id)
    {
        var response = await _restProvider.GetAsync(SetPathUrl(_path), id.ToString());
        return await JsonProvider.DeserializeAsync<PawTaskDTO>(response);
    }

    // El Minimal API responde 201 (crear) y 204 (actualizar / eliminar). Si algo falla, RestProvider lanza una excepcion.
    public async Task CreateTaskAsync(PawTaskDTO dto)
    {
        await _restProvider.PostAsync(SetPathUrl(_path), JsonProvider.Serialize(dto));
    }

    public async Task UpdateTaskAsync(int id, PawTaskDTO dto)
    {
        await _restProvider.PutAsync(SetPathUrl(_path), id.ToString(), JsonProvider.Serialize(dto));
    }

    public async Task DeleteTaskAsync(int id)
    {
        await _restProvider.DeleteAsync(SetPathUrl(_path), id.ToString());
    }
}
