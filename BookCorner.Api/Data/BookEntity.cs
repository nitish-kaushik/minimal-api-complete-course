namespace BookCorner.Api.Data;

public class BookEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int AuthorId { get; set; }
    public int Price { get; set; }
    public bool IsDeleted { get; set; } = false;

    public AuthorEntity Author { get; set; } = null!;
}
