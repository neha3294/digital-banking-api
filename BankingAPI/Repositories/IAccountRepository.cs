public interface IAccountRepository
{
    Task<Account> GetByAccountNumber(string accNo);
    Task Add(Account account);
    Task Save();
}
