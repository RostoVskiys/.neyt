using Books.Application.DTOs.GenreDTOs;

namespace Books.Application.Interfaces.Services;

public interface IGenreService
{
    Task<int?> CreateGenreAsync(GenreCreateDto dto);
    Task<GenreReadDto?> GetGenreByIdAsync(int id);
    Task<ICollection<GenreReadDto>> GetAllGenresAsync();
    Task<bool> UpdateGenreAsync(int id, GenreDto dto);
    Task<bool> DeleteGenreAsync(int id);
}
