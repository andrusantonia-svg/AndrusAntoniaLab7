using System.Net;
using System.Net.Http.Json;
using AndrusAntoniaLab7.Models;

namespace AndrusAntoniaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists") ?? [];
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return await GetShopListsAsync();

        var url = $"api/shoplists/search?text={Uri.EscapeDataString(text)}";
        return await client.GetFromJsonAsync<List<ShopList>>(url) ?? [];
    }

    public async Task<bool> SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        if (response.StatusCode == HttpStatusCode.Conflict)
            return false;

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = await client.DeleteAsync($"api/shoplists/{slist.ID}");
        response.EnsureSuccessStatusCode();
    }
}