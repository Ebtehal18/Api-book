using api1.Data;
using api1.modles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController(Context _context) : ControllerBase
    {


        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBookById(int id)
        {
            var book=await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if(book is null)
            {
                return NotFound(); //404
            }
            return Ok(book);
        }
        [HttpPost]
        //public async Task<ActionResult<Book>> CreateBook(CreateBookDto book)
        //{
        //    if (book is null)
        //    {
        //        return BadRequest();//400
        //    }
        //    _context.Books.Add(book);
        //    await _context.SaveChangesAsync();
        //    return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        //}
        [HttpPost]
        public async Task<ActionResult<Book>> CreateBook(CreateBookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                YearOfPublish = dto.YearOfPublish
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var result = new Book
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                YearOfPublish = book.YearOfPublish
            };

            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>     UpdateBook(int id, CreateBookDto updatedbook)
        {
            var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (existingBook is null)
            {
                return NotFound(); //404
            }
            //existingBook.Id = updatedbook.Id;
            existingBook.Title = updatedbook.Title;
            existingBook.Author = updatedbook.Author;
            existingBook.YearOfPublish = updatedbook.YearOfPublish;
            await _context.SaveChangesAsync();
            return NoContent(); //204
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
            {
                return NotFound(); //404
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent(); //204
        }

    }
}
