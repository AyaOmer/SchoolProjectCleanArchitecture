using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProject.Bases;
using SchoolProject.Core.Features.Departments.Queries.Models;

namespace SchoolProject.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class DepartmentController :AppControllerBase
    {

        public DepartmentController(IMediator mediator) : base(mediator)
        {
        }

       

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById([FromQuery]GetDepartmnetByIdQuery query)
        {
          return NewResult( await _mediator.Send( query));
        }
    }
}
