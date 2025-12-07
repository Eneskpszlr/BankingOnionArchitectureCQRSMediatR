using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Branches;
using Project.PresentationContract.RequestModels.Branches;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public BranchesController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetBranchQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _mediator.Send(new GetBranchByIdQuery(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBranchRequest model)
        {
            var command = _mapper.Map<CreateBranchCommand>(model);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(Get), new { id = result.EntityId }, result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateBranchRequest model)
        {
            var command = _mapper.Map<UpdateBranchCommand>(model);
            var result = await _mediator.Send(command);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new RemoveBranchCommand(id));
            return Ok(result);
        }
    }
}
