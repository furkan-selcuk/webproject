namespace webproje.application.services;

public class GetService
{
    public string getData()
    {
        string apiUrl = "https://api.konya.bel.tr/apigateway/mulakat?openapi";

        var data = HttpHelper.GetDataFromApi<List<Post>>(apiUrl).Result;

    }

}
