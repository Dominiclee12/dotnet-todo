using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var todos = await todoService.GetTodosAsync();

            return Ok(todos);
        }

        [Authorize]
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

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] TodoUpdateDto request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var todos = await todoService.GetTodosAsync();

            var owner = todos.FirstOrDefault(t => t.Id == id);

            if (owner == null)
            {
                return Unauthorized("You are not allowed to edit this item.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updateTodo = await todoService.UpdateTodoAsync(id, request);

            if (updateTodo == null)
            {
                return NotFound();
            }

            return Ok(updateTodo);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var todos = await todoService.GetTodosAsync();

            var owner = todos.FirstOrDefault(t => t.Id == id);

            if (owner == null)
            {
                return Unauthorized("You are not allowed to delete this item.");
            }

            var deleteTodo = await todoService.DeleteTodoAsync(id);

            if (deleteTodo == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
