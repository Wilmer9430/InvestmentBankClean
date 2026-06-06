using InvestmentBank.Application.Common.Contracts.Services.CQRS;
using InvestmentBank.Application.Feature.TipoDepositosPlazo.Crear.Command;
using InvestmentBank.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentBankClean.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoDepositoPlazoController : BaseApiController
    {
        private readonly IDispatcher _dispatcher;
        public TipoDepositoPlazoController(IDispatcher dispatcher) => _dispatcher = dispatcher;

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CreateTipoDepositoPlazoCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateTipoDepositoPlazoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Manager, Customer")]
        public async Task<IActionResult> GetPaged([FromQuery] InvestmentBank.Application.Feature.TipoDepositosPlazo.GetPaged.Query.GetPagedTipoDepositoPlazoQuery query)
        {
            var result = await _dispatcher.QueryAsync<InvestmentBank.Application.Feature.TipoDepositosPlazo.GetPaged.Query.GetPagedTipoDepositoPlazoQuery, Result<InvestmentBank.Application.Common.Dto.PagedResponse<InvestmentBank.Application.Feature.TipoDepositosPlazo.GetPaged.Dto.GetPagedTipoDepositoPlazoResponse>>>(query);
            return HandleResult(result);
        }

        [HttpPost("Actualiza")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update([FromBody] InvestmentBank.Application.Feature.TipoDepositosPlazo.Update.Command.UpdateTipoDepositoPlazoCommand command)
        {
            var result = await _dispatcher.SendAsync<InvestmentBank.Application.Feature.TipoDepositosPlazo.Update.Command.UpdateTipoDepositoPlazoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpPost("delete")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete([FromBody] int secuencial)
        {
            var command = new InvestmentBank.Application.Feature.TipoDepositosPlazo.Delete.Command.DeleteTipoDepositoPlazoCommand { Secuencial = secuencial };
            var result = await _dispatcher.SendAsync<InvestmentBank.Application.Feature.TipoDepositosPlazo.Delete.Command.DeleteTipoDepositoPlazoCommand, Result>(command);
            return HandleResult(result);
        }
    }
}
