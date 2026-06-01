using Microsoft.AspNetCore.Mvc;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;

namespace StockBrain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradesController : ControllerBase
{
    private readonly ITradeRepository _tradeRepository;

    public TradesController(ITradeRepository tradeRepository)
    {
        _tradeRepository = tradeRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Trade>>> GetAll(CancellationToken cancellationToken)
    {
        var trades = await _tradeRepository.GetAllAsync(cancellationToken);
        return Ok(trades);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Trade>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var trade = await _tradeRepository.GetByIdAsync(id, cancellationToken);
        if (trade == null) return NotFound();
        return Ok(trade);
    }

    [HttpGet("stock/{stockId:guid}")]
    public async Task<ActionResult<IReadOnlyList<Trade>>> GetByStock(Guid stockId, CancellationToken cancellationToken)
    {
        var trades = await _tradeRepository.GetByStockAsync(stockId, cancellationToken);
        return Ok(trades);
    }

    [HttpGet("date-range")]
    public async Task<ActionResult<IReadOnlyList<Trade>>> GetByDateRange(
        [FromQuery] DateTime start, [FromQuery] DateTime end, CancellationToken cancellationToken)
    {
        var trades = await _tradeRepository.GetByDateRangeAsync(start, end, cancellationToken);
        return Ok(trades);
    }

    [HttpGet("profit")]
    public async Task<ActionResult<decimal>> GetTotalProfit(CancellationToken cancellationToken)
    {
        var profit = await _tradeRepository.GetTotalProfitAsync(cancellationToken);
        return Ok(profit);
    }

    [HttpPost]
    public async Task<ActionResult<Trade>> Create([FromBody] Trade trade, CancellationToken cancellationToken)
    {
        var created = await _tradeRepository.AddAsync(trade, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Trade trade, CancellationToken cancellationToken)
    {
        if (id != trade.Id) return BadRequest();

        var existing = await _tradeRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null) return NotFound();

        existing.Action = trade.Action;
        existing.Price = trade.Price;
        existing.Quantity = trade.Quantity;
        existing.Reason = trade.Reason;
        existing.Notes = trade.Notes;
        existing.Execution = trade.Execution;
        existing.StockId = trade.StockId;
        existing.InsightId = trade.InsightId;

        await _tradeRepository.UpdateAsync(existing, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var trade = await _tradeRepository.GetByIdAsync(id, cancellationToken);
        if (trade == null) return NotFound();

        await _tradeRepository.DeleteAsync(trade, cancellationToken);
        return NoContent();
    }
}
