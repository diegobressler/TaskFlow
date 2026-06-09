using Microsoft.AspNetCore.Mvc;
using TaskFlow.Communication.Requests;
using TaskFlow.Communication.Responses;
using TaskFlow.Services.Tasks.Create;
using TaskFlow.Services.Tasks.Delete;
using TaskFlow.Services.Tasks.GetAll;
using TaskFlow.Services.Tasks.GetById;
using TaskFlow.Services.Tasks.Update;

namespace TaskFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredTaskJson), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public IActionResult Create(
            [FromServices] ICreateTaskService service,
            [FromBody] RequestTaskJson request)
        {
            var response = service.Execute(request);

            return Created(string.Empty, response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseTasksJson), StatusCodes.Status200OK)]
        public IActionResult GetAll([FromServices] IGetAllTasksService service)
        {
            var response = service.Execute();

            return Ok(response);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult GetById(
            [FromServices] IGetTaskByIdService service,
            [FromRoute] Guid id)
        {
            var response = service.Execute(id);

            return Ok(response);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult Update(
            [FromServices] IUpdateTaskService service,
            [FromRoute] Guid id,
            [FromBody] RequestTaskJson request)
        {
            var response = service.Execute(id, request);

            return Ok(response);
        }

        /// <summary>
        /// Exclui uma tarefa pelo ID.
        /// </summary>
        [HttpDelete]
        [Route("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult Delete(
            [FromServices] IDeleteTaskService service,
            [FromRoute] Guid id)
        {
            service.Execute(id);

            return NoContent();
        }
    }
}
