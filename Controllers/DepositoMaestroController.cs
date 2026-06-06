using InvestmentBank.Application.Common.Contracts.Services.CQRS;
using InvestmentBank.Application.Feature.DepositoMaestro.Crear.Command; // This line is unchanged
using InvestmentBank.Application.Feature.DepositoMaestro.GetPaged.Query; // This line is unchanged
using InvestmentBank.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentBankClean.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepositoMaestroController : BaseApiController
    {
        private readonly IDispatcher _dispatcher;
        public DepositoMaestroController(IDispatcher dispatcher) => _dispatcher = dispatcher;

        [HttpPost]
        // [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CreateDepositoMaestroCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateDepositoMaestroCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        // [Authorize(Roles = "Manager, Customer")]
        public async Task<IActionResult> GetPaged([FromQuery] GetPagedDepositoMaestroQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetPagedDepositoMaestroQuery, Result<InvestmentBank.Application.Common.Dto.PagedResponse<InvestmentBank.Application.Feature.DepositoMaestro.GetPaged.Dto.GetPagedDepositoMaestroResponse>>>(query);
            return HandleResult(result);
        }

        [HttpPut]
        // [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update([FromBody] InvestmentBank.Application.Feature.DepositoMaestro.Update.Command.UpdateDepositoMaestroCommand command)
        {
            var result = await _dispatcher.SendAsync<InvestmentBank.Application.Feature.DepositoMaestro.Update.Command.UpdateDepositoMaestroCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpDelete("{secuencial:int}")]
        // [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete([FromRoute] int secuencial)
        {
            var command = new InvestmentBank.Application.Feature.DepositoMaestro.Delete.Command.DeleteDepositoMaestroCommand { Secuencial = secuencial };
            var result = await _dispatcher.SendAsync<InvestmentBank.Application.Feature.DepositoMaestro.Delete.Command.DeleteDepositoMaestroCommand, Result>(command);
            return HandleResult(result);
        }
    }
}
