using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Dtos;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService todoService;

        public TodoController(ITodoService todoService)
        {
            this.todoService = todoService;
        }
        
        [HttpGet]
        public IActionResult GetTodos()
        {
            // Sample data
            var todos = new[]
            {
                new { Id = 1, Title = "Buy groceries", IsCompleted = false },
                new { Id = 2, Title = "Walk the dog", IsCompleted = true },
                new { Id = 3, Title = "Read a book", IsCompleted = false }
            };

            return Ok(todos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] TodoCreateDto request)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(ModelState);
            }

            var newTodo = await todoService.CreateTodoAsync(request.Title);

            return Ok(newTodo);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTodo(int id, [FromBody] TodoUpdateDto request)
        {
            // Here you would typically update the todo item in your data store.
            // For demonstration, we'll just return a success response.

            return NoContent();
        }
    }
}
