using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Accounts;
using Project.PresentationContract.RequestModels.Accounts;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public AccountsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAccountQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _mediator.Send(new GetAccountByIdQuery(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAccountRequest model)
        {
            var command = _mapper.Map<CreateAccountCommand>(model);
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(Get), new { id = result.EntityId }, result);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAccountRequest model)
        {
            var command = _mapper.Map<UpdateAccountCommand>(model);
            var result = await _mediator.Send(command);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new RemoveAccountCommand(id));
            return Ok(result);
        }
    }
}
