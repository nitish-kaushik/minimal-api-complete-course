namespace BookCorner.Api.Data;

public class IdempotencyEntity
{
    public int Id { get; set; }
    public string Key { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public int StatusCode { get; set; }
}
