using Newtonsoft.Json;

public record Product(
    [property: JsonProperty("id")] string Id,
    [property: JsonProperty("categoryId")] string? CategoryId,
    [property: JsonProperty("name")] string? Name,
    [property: JsonProperty("price")] double Price
);