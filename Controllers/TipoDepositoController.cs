using InvestmentBank.Application.Common.Contracts.Services.CQRS;
using InvestmentBank.Application.Common.Dto;
using InvestmentBank.Application.Feature.TipoDepositos.Crear.Command;
using InvestmentBank.Application.Feature.TipoDepositos.Delete.Command;
using InvestmentBank.Application.Feature.TipoDepositos.GetPaged.Dto;
using InvestmentBank.Application.Feature.TipoDepositos.GetPaged.Query;
using InvestmentBank.Application.Feature.TipoDepositos.Update.Command;
using InvestmentBank.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentBankClean.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoDepositoController : BaseApiController
    {
        private readonly IDispatcher _dispatcher;
        public TipoDepositoController(IDispatcher dispatcher) => _dispatcher = dispatcher;


        [HttpPost]
       [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CreateTipoDepositoCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateTipoDepositoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetPaged([FromQuery] GetPagedTipoDepositoQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetPagedTipoDepositoQuery, Result<PagedResponse<GetPagedTipoDepositoResponse>>>(query);
            return HandleResult(result);
        }

        [HttpPost("Actualiza")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update([FromBody] UpdateTipoDepositoCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdateTipoDepositoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpPost("delete")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete([FromBody] DeleteTipoDepositoCommand command)
        {
            var result = await _dispatcher.SendAsync<DeleteTipoDepositoCommand, Result>(command);
            return HandleResult(result);
        }

    }
}
