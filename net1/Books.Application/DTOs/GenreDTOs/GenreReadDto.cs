namespace Books.Application.DTOs.GenreDTOs;

public class GenreReadDto : GenreDto
{
    public int Id { get; set; }
    public ICollection<int>? BooksId { get; set; }
}
