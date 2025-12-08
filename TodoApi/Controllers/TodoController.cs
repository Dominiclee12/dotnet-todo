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
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService todoService;

        public TodoController(ITodoService todoService)
        {
            this.todoService = todoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var todos = await todoService.GetTodosAsync();

            return Ok(todos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo(TodoCreateDto request)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(ModelState);
            }

            var newTodo = await todoService.CreateTodoAsync(request.Title);

            return Ok(newTodo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, TodoUpdateDto request)
        {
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var deleteTodo = await todoService.DeleteTodoAsync(id);

            if (deleteTodo == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
