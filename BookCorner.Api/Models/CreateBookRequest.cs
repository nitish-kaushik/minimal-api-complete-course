namespace BookCorner.Api.Models;

public class CreateBookRequest
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    //public int AuthorId { get; set; }
    public CreateAuthor Author { get; set; } = null!;
}

public class CreateAuthor
{
    public string Name { get; set; } = null!;
}


public class UpdateBookRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Price { get; set; }
    //public int AuthorId { get; set; }
    public UpdateAuthor Author { get; set; } = null!;
}

public class UpdateAuthor
{
    public string Name { get; set; } = null!;
}
