using System.Text.Json;

namespace Xenon;

// Go's JSON uses camelCase names.
static class GoJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static T Call<T>(this Bind bind, string name, object args) =>
        JsonSerializer.Deserialize<T>(bind.Call(name, JsonSerializer.Serialize(args, Options)), Options)!;
}
