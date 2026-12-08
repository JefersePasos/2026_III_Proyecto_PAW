namespace PAW.Web.Services;

public abstract class ServiceBase
{
    protected string BaseUrl { get; set; } = "https://localhost:7038/";

    // Termina en "/" para que HttpClient anexe bien el id (".../Product/1" y no ".../1")
    protected string SetPathUrl(string name) => $"{BaseUrl}{name}/";
}
