using AndrusAntoniaLab7.Models;

namespace AndrusAntoniaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task<List<ShopList>> SearchShopListsAsync(string text);
    // true = salvat; false = există deja o listă cu aceeași descriere (409)
    Task<bool> SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
}