using Microsoft.EntityFrameworkCore;

public class BankingService
{
    private readonly AppDbContext _context;

    public BankingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> Transfer(string from, string to, decimal amount)
    {
        var sender = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == from);
        var receiver = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == to);

        if (sender == null || receiver == null)
            return "Invalid accounts";

        if (sender.Balance < amount)
            return "Insufficient balance";

        sender.Balance -= amount;
        receiver.Balance += amount;

        _context.Transactions.Add(new Transaction
        {
            FromAccount = from,
            ToAccount = to,
            Amount = amount,
            Date = DateTime.Now
        });

        await _context.SaveChangesAsync();
        return "Transfer successful";
    }
}
