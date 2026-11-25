using System.Text.Json;

namespace Xenon;

// GoJson reads and writes the JSON that crosses to Go, with Go's camelCase names.
static class GoJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    // Call makes a call with args as JSON, and reads its answer as T.
    public static T Call<T>(this Bind bind, string name, object args) =>
        JsonSerializer.Deserialize<T>(bind.Call(name, JsonSerializer.Serialize(args, Options)), Options)!;
}
