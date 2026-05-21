namespace BankAccountApp
{
    public class TransactionHistory
    {
        private readonly List<(string Type, double Amount)> _transactions;

        public TransactionHistory()
        {
            _transactions = new List<(string, double)>();
        }

        // type nem lehet null/üres, amount > 0
        public void AddTransaction(string type, double amount)
        {
            if (String.IsNullOrEmpty(type) || amount < 0) throw new ArgumentException();
            _transactions.Add((type, amount));
        }

        public int GetTransactionCount()
        {
            return _transactions.Count;
        }

        // Formátum: "Deposit: 100.00" — null ha nincs tranzakció
        public string? GetLastTransaction()
        {
            if (_transactions.Count == 0) return null;
            return $"{_transactions.Last().Type}: {_transactions.Last().Amount}";
        }

        public double GetTotalDeposited()
        {
            return _transactions.Count;
        }

        public double GetTotalWithdrawn()
        {
            return _transactions.Where(item => item.Type == "Withdrawal").ToList().Count;
        }

        public void Clear()
        {
            _transactions.Clear();
        }
    }
}
