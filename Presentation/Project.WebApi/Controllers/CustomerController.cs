using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Customers;
using Project.PresentationContract.RequestModels.Customers;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public CustomersController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var result = await _mediator.Send(new GetCustomerQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var result = await _mediator.Send(new GetCustomerByIdQuery(id));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerRequest model)
        {
            var command = _mapper.Map<CreateCustomerCommand>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCustomer), new { id = result.EntityId }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerRequest model)
        {
            var command = _mapper.Map<UpdateCustomerCommand>(model);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var result = await _mediator.Send(new RemoveCustomerCommand(id));
            return Ok(result);
        }
    }
}
