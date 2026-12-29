using AutoMapper;
using Books.Application.DTOs.GenreDTOs;
using Books.Application.Interfaces.Repositories;
using Books.Application.Interfaces.Services;
using Books.Domain.Entities;

namespace Books.Application.Services;

public class GenreService : IGenreService
{
    private readonly IMapper _mapper;
    private readonly IGenreRepository _genreRepository;

    public GenreService(IMapper mapper, IGenreRepository genreRepository)
    {
        _mapper = mapper;
        _genreRepository = genreRepository;
    }

    public async Task<int?> CreateGenreAsync(GenreCreateDto dto)
    {
        var genreEntity = _mapper.Map<GenreEntity>(dto);
        return await _genreRepository.AddGenreAsync(genreEntity);
    }

    public async Task<GenreReadDto?> GetGenreByIdAsync(int id)
    {
        return _mapper.Map<GenreReadDto>(await _genreRepository.GetGenreByIdAsync(id));
    }

    public async Task<ICollection<GenreReadDto>> GetAllGenresAsync()
    {
        var genres = await _genreRepository.GetAllGenresAsync();
        return _mapper.Map<ICollection<GenreReadDto>>(genres);
    }

    public async Task<bool> UpdateGenreAsync(int id, GenreDto dto)
    {
        var genreEntity = _mapper.Map<GenreEntity>(dto);
        genreEntity.Id = id;
        return await _genreRepository.UpdateGenreAsync(genreEntity);
    }

    public async Task<bool> DeleteGenreAsync(int id)
    {
        return await _genreRepository.DeleteGenreAsync(id);
    }
}
