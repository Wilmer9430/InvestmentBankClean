using InvestmentBank.Application.Common.Contracts.Services.CQRS;
using InvestmentBank.Application.Feature.Cliente.Crear.Command;
using InvestmentBank.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentBankClean.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : BaseApiController
    {
        private readonly IDispatcher _dispatcher;
        public ClienteController(IDispatcher dispatcher) => _dispatcher = dispatcher;

        [HttpPost]
        // [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CreateClienteCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateClienteCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        // [Authorize(Roles = "Manager, Customer")]
        public async Task<IActionResult> GetPaged([FromQuery] InvestmentBank.Application.Feature.Cliente.GetPaged.Query.GetPagedClienteQuery query)
        {
            var result = await _dispatcher.QueryAsync<InvestmentBank.Application.Feature.Cliente.GetPaged.Query.GetPagedClienteQuery, Result<InvestmentBank.Application.Common.Dto.PagedResponse<InvestmentBank.Application.Feature.Cliente.GetPaged.Dto.GetPagedClienteResponse>>>(query);
            return HandleResult(result);
        }

        [HttpPut]
        // [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update([FromBody] InvestmentBank.Application.Feature.Cliente.Update.Command.UpdateClienteCommand command)
        {
            var result = await _dispatcher.SendAsync<InvestmentBank.Application.Feature.Cliente.Update.Command.UpdateClienteCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpDelete("{secuencial:int}")]
        // [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete([FromRoute] int secuencial)
        {
            var command = new InvestmentBank.Application.Feature.Cliente.Delete.Command.DeleteClienteCommand { Secuencial = secuencial };
            var result = await _dispatcher.SendAsync<InvestmentBank.Application.Feature.Cliente.Delete.Command.DeleteClienteCommand, Result>(command);
            return HandleResult(result);
        }
    }
}
