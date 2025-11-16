using Assignment1CQRS.Application.Commands.CreateStudent;
using Assignment1CQRS.Application.Queries.GetAllStudents;
using Assignment1CQRS.Application.Commands.UpdateStudent;
using Assignment1CQRS.Application.Commands.DeleteStudent;


using Assignment1CQRS.Models;

using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Assignment1CQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { StudentId = id });
        }

        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id, UpdateStudentCommand command)
        {
            if (id != command.Id) return BadRequest("Route Id and Command Id does not match");
            var updateid = await _mediator.Send(command);
            return Ok(new { StudentId = id });
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            var res = await _mediator.Send(new DeleteStudentCommand(id));

            if (res == 0) return NotFound($"Student with Id {id} not found");
            return Ok(new {DeletedStudentId=res});

        }
    }
}
