using System.Collections.Concurrent;
using System.Text.Json;
namespace WebLabsV06.Services;

public static class CartStore
{
    private const string Key = "cart";

    // Корзина хранится в сессии браузера
    public static List<int> Get(ISession session)
    {
        var json = session.GetString(Key);
        return json == null ? new List<int>() : JsonSerializer.Deserialize<List<int>>(json);
    }

    public static void Save(ISession session, List<int> ids) =>
        session.SetString(Key, JsonSerializer.Serialize(ids));

    // Оформленные заказы по имени пользователя (в памяти, пропадают при перезапуске)
    public static readonly ConcurrentDictionary<string, List<int>> Orders = new();
}
