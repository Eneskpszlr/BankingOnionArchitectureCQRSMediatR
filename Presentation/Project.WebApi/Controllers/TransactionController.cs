using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Queries.Transactions;
using Project.PresentationContract.RequestModels.Transactions;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public TransactionsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetTransactionQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _mediator.Send(new GetTransactionByIdQuery(id));
            return Ok(result);
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit(DepositTransactionRequest model)
        {
            var command = _mapper.Map<DepositTransactionCommand>(model);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw(WithdrawTransactionRequest model)
        {
            var command = _mapper.Map<WithdrawTransactionCommand>(model);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer(TransferTransactionRequest model)
        {
            var command = _mapper.Map<TransferTransactionCommand>(model);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
