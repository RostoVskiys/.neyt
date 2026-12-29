using Books.Application.DTOs.GenreDTOs;
using Books.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresController(IGenreService genreService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ICollection<GenreReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var genres = await genreService.GetAllGenresAsync();
        return Ok(genres);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GenreReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGenreById([FromRoute] int id)
    {
        var genre = await genreService.GetGenreByIdAsync(id);
        if (genre is null)
        {
            return NotFound();
        }

        return Ok(genre);
    }

    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddGenre([FromBody] GenreCreateDto genreDto)
    {
        var id = await genreService.CreateGenreAsync(genreDto);
        if (id is null)
        {
            return BadRequest();
        }

        return CreatedAtAction(nameof(GetGenreById), new { id }, id);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateGenre([FromRoute] int id, [FromBody] GenreDto genreDto)
    {
        var updated = await genreService.UpdateGenreAsync(id, genreDto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteGenre([FromRoute] int id)
    {
        var genre = await genreService.GetGenreByIdAsync(id);
        if (genre is null)
        {
            return NotFound();
        }

        if (genre.BooksId is { Count: > 0 })
        {
            return Conflict("Genre cannot be deleted while it is assigned to books.");
        }

        var deleted = await genreService.DeleteGenreAsync(id);
        if (!deleted)
        {
            return Conflict("Genre could not be deleted because it has changed.");
        }

        return NoContent();
    }
}
