using FinanceTracker.Api.Data;
using FinanceTracker.Api.Dtos;
using FinanceTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionControllers : ControllerBase
{
    private readonly AppDbContext _db;

    public TransactionControllers(AppDbContext db) => _db = db;
    
    [HttpGet]
    public async Task<ActionResult<PagedResult<TransactionDto>>> GetAll([FromQuery] TransactionQuery query)
    {
        var q = _db.Transactions.AsQueryable();

        if (query.From.HasValue)
            q = q.Where(t => t.Date >= query.From.Value);

        if (query.To.HasValue)
            q = q.Where(t => t.Date <= query.To.Value);

        if (query.CategoryId.HasValue)
            q = q.Where(t => t.CategoryId == query.CategoryId.Value);

        if (query.Type.HasValue)
            q = q.Where(t => t.Type == query.Type.Value);

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                Description = t.Description,
                Date = t.Date,
                CategoryId = t.CategoryId,
                CategoryName = t.Category.Name
            })
            .ToListAsync();

        return new PagedResult<TransactionDto>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }
    
    [HttpGet("summary")]
    public async Task<ActionResult<MonthlySummaryDto>> GetMonthlySummary(
        [FromQuery] int year, [FromQuery] int month)
    {
        if (year < 1 || year > 9999 || month < 1 || month > 12)
            return BadRequest("Geçersiz yıl veya ay.");

        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var rows = await _db.Transactions
            .Where(t => t.Date >= start && t.Date < end)
            .Select(t => new
            {
                t.Amount,
                t.Type,
                t.CategoryId,
                CategoryName = t.Category.Name
            })
            .ToListAsync();

        return new MonthlySummaryDto
        {
            Year = year,
            Month = month,
            TotalIncome = rows.Where(r => r.Type == TransactionType.Income).Sum(r => r.Amount),
            TotalExpense = rows.Where(r => r.Type == TransactionType.Expense).Sum(r => r.Amount),
            ByCategory = rows
                .GroupBy(r => new { r.CategoryId, r.CategoryName, r.Type })
                .Select(g => new CategorySummaryDto
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    Type = g.Key.Type,
                    Total = g.Sum(r => r.Amount)
                })
                .OrderByDescending(c => c.Total)
                .ToList()
        };
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransactionDto>> GetById(int id)
    {
        var transaction = await _db.Transactions
            .Where(t => t.Id == id)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                Description = t.Description,
                Date = t.Date,
                CategoryId = t.CategoryId,
                CategoryName = t.Category.Name
            })
            .FirstOrDefaultAsync();

        if (transaction is null) return NotFound();
        return transaction;
    }

    [HttpPost]
    public async Task<ActionResult<TransactionDto>> Create(SaveTransactionDto dto)
    {
        var category = await _db.Categories.FindAsync(dto.CategoryId);
        if (category is null) return BadRequest("Geçersiz kategori.");

        var transaction = new Transaction
        {
            Amount = dto.Amount,
            Type = dto.Type,
            Description = dto.Description,
            Date = dto.Date,
            CategoryId = dto.CategoryId
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        var result = new TransactionDto
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Type = transaction.Type,
            Description = transaction.Description,
            Date = transaction.Date,
            CategoryId = transaction.CategoryId,
            CategoryName = category.Name
        };

        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, SaveTransactionDto dto)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null) return NotFound();

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest("Geçersiz kategori.");

        transaction.Amount = dto.Amount;
        transaction.Type = dto.Type;
        transaction.Description = dto.Description;
        transaction.Date = dto.Date;
        transaction.CategoryId = dto.CategoryId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is null) return NotFound();

        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}