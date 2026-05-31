namespace BookStore.Api.Dtos;

public class CreateBookDto
{
    public required string Title { get; set; }

    public required string Author { get; set; }

    public decimal Price { get; set; }

    public DateOnly PublishedDate { get; set; }

    public int GenreId { get; set; }
}
