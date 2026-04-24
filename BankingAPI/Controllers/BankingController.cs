using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class BankingController : ControllerBase
{
    private readonly BankingService _service;
    private readonly AppDbContext _context;

    public BankingController(BankingService service, AppDbContext context)
    {
        _service = service;
        _context = context;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateAccount(Account account)
    {
        account.AccountNumber = Guid.NewGuid().ToString();
        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();

        return Ok(account);
    }

    [HttpGet("balance/{accNo}")]
    public async Task<IActionResult> GetBalance(string accNo)
    {
        var acc = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accNo);
        return acc == null ? NotFound() : Ok(acc.Balance);
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(string from, string to, decimal amount)
    {
        var result = await _service.Transfer(from, to, amount);
        return Ok(result);
    }
}
