using Books.Application.DTOs.AuthorDTOs;
using Books.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController(IAuthorService authorService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(ICollection<AuthorReadDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var authors = await authorService.GetAllAuthorsAsync();
            return Ok(authors);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AuthorReadDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAuthorById([FromRoute] int id)
        {
            var author = await authorService.GetAuthorByIdAsync(id);
            if (author is null)
            {
                return NotFound();
            }

            return Ok(author);
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAuthor([FromBody] AuthorCreateDto authorDto)
        {
            int? id = await authorService.CreateAuthorAsync(authorDto);
            if (id != null)
            {
                return CreatedAtAction(nameof(GetAuthorById), new { id }, id);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAuthor([FromRoute] int id, [FromBody] AuthorDto authorDto)
        {
            var updated = await authorService.UpdateAuthorAsync(id, authorDto);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAuthor([FromRoute] int id)
        {
            var deleted = await authorService.DeleteAuthorAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
