using Microsoft.EntityFrameworkCore;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;

    public AccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Account> GetByAccountNumber(string accNo)
    {
        return await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accNo);
    }

    public async Task Add(Account account)
    {
        await _context.Accounts.AddAsync(account);
    }

    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }
}
