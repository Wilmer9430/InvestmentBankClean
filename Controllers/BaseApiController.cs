using InvestmentBank.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentBankClean.Api.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult(Result result)
        {
            if (result.IsSuccess) return Ok(result);

            if (result.Errors!.Any())
            {
                return BadRequest(new
                {
                    isSuccess = false,
                    error = result.Errors,
                    timespan = DateTime.UtcNow
                });

            }

            return BadRequest(result);
        }

        protected IActionResult HandleResult<TResult>(Result<TResult> result)
        {
            if (result.IsSuccess && result.Value is null) return NotFound();

            if (result.IsSuccess) return Ok(result);

            if (result.Errors!.Any())
            {
                return BadRequest(new
                {
                    isSuccess = false,
                    error = result.Errors,
                    timespan = DateTime.UtcNow
                });

            }

            return BadRequest(result);
        }
    }
}
