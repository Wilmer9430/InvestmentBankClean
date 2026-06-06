using InvestmentBank.Application.Common.Contracts.Services.CQRS;
using InvestmentBank.Application.Feature.Auth.Login.DTO;
using InvestmentBank.Application.Feature.Auth.Login.Query;
using InvestmentBank.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentBankClean.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseApiController
    {
        private readonly IDispatcher _dispatcher;

        public AuthController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginQuery request)
        {
            var result = await _dispatcher.QueryAsync<LoginQuery, Result<LoginResponse>>(request);
            return HandleResult(result);
        }
    }
}
