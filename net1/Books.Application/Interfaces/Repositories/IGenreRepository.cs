using Books.Domain.Entities;

namespace Books.Application.Interfaces.Repositories;

public interface IGenreRepository
{
    Task<ICollection<GenreEntity>> GetAllGenresAsync();
    Task<GenreEntity?> GetGenreByIdAsync(int id);
    Task<int?> AddGenreAsync(GenreEntity genre);
    Task<bool> UpdateGenreAsync(GenreEntity genre);
    Task<bool> DeleteGenreAsync(int id);
}
