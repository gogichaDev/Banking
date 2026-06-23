using Account.Application.Commands.CreateAccount;
using Account.Application.Commands.DeactivateAccount;
using Account.Application.Commands.DepositMoney;
using Account.Application.Commands.WithdrawMoney;
using Account.Application.Queries.GetAccountById;
using Account.Application.Queries.GetAccountsByUserId;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Kernel.Common;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return Problem(result);

            return CreatedAtAction(nameof(GetAccountById), new { id = result.Value }, result.Value);
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> DepositMoney([FromBody] DepositMoneyCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return Problem(result);

            return Ok();
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> WithdrawMoney([FromBody] WithdrawMoneyCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.IsSuccess) return Problem(result);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeactivateAccount([FromRoute] Guid id)
        {
            var result = await _mediator.Send(new DeactivateAccountCommand(id));
            if (!result.IsSuccess) return Problem(result);

            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccountById([FromRoute] Guid id)
        {
            var result = await _mediator.Send(new GetAccountByIdQuery(id));
            if (!result.IsSuccess) return Problem(result);

            return Ok(result.Value);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetAccountsByUserId([FromRoute] Guid userId)
        {
            var result = await _mediator.Send(new GetAccountsByUserIdQuery(userId));
            if (!result.IsSuccess) return Problem(result);

            return Ok(result.Value);
        }

        private IActionResult Problem(Result result) => result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            ErrorType.Validation => BadRequest(result.Error),
            _ => BadRequest(result.Error)
        };
    }
}
