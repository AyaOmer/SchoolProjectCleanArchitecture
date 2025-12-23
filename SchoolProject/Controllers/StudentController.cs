using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Bases;
using SchoolProject.Core.Features.Students.Commands.Models;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Domain.AppMetaData;

namespace SchoolProject.Controllers
{
    // [Route("api/[controller]")]
    [Route("[controller]/[action]")]
    [ApiController]
    public class StudentController : AppControllerBase
    {
        public StudentController(IMediator mediator) : base(mediator)
        {
        }
        #region Handle Function
        // [HttpGet(Router.StudentRouting.list)]
        [HttpGet()]
        public async Task<IActionResult> GetStudentList()
        {
            var response = await _mediator.Send(new GetStudentListQuery());
            return NewResult(response);
        }
      [HttpPost()]
        public async Task<IActionResult> Paginated([FromBody]getStudentPaginatedListQuery query)
        {
            var response = await _mediator.Send(query);
            return Ok(response);
        }
        // [HttpGet(Router.StudentRouting.GetById)]
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetStudent([FromRoute] int Id)
        {
            var response = await _mediator.Send(new GetStudentByIdQuery(Id));
            return NewResult(response);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddStudentCommand model)
        {
            var response = await _mediator.Send(model);
            return NewResult(response);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EditStudentCommand model)
        {
            var response = await _mediator.Send(model);
            return NewResult(response);
        }
         [HttpDelete("{id}")]
        public async Task<IActionResult> Delete( int id)
        {
            return NewResult(await _mediator.Send(new DeleteStudentCommand(id)));
        }
        #endregion
       
    }
}
