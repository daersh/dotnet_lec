
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Crud.Api.Controllers;

[ApiController]
// [Route("api/[controller]")]
[Route("api/books")]
public class CrudController : ControllerBase
{
    private static int _index=3;
    private static Dictionary<int,Book> books = new Dictionary<int,Book>{
        {1,new("book1", 121)},
        {2, new("book2", 1435)}
    };

    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetBooks()
    {
        return Ok(books);   
    }
    [HttpGet("{id}")]
    public ActionResult<Book> GetBook(int id){
        return books.ContainsKey(id)? Ok(books[id]): BadRequest();
    }

    [HttpPost]
    public ActionResult<Book> CreateBook([FromBody] Book book)
    {
        books.Add(_index++,book);
        Console.WriteLine(_index);
        return Ok(book);
    }

    [HttpDelete("{id}")]
    public ActionResult<string> DeleteBook(int id)
    {
        if(books.ContainsKey(id)){ 
            books.Remove(id);
            return Ok("success");
        }
        return BadRequest("failed");
    }
}

public class Book(string Name, int Page)
{
    public string Name {get;set;}= Name;
    public int Page{get;set;} = Page;
}