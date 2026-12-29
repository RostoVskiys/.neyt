namespace Books.Application.DTOs.AuthorDTOs;

public class AuthorReadDto : AuthorDto
{
    public int Id { get; set; }
    public ICollection<int>? BooksId { get; set; }
}
