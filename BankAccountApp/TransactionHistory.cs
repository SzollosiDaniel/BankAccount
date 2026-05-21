using System.Globalization;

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
            string amount = $"{_transactions.Last().Amount:F2}";
            return $"{_transactions.Last().Type}: {amount.Replace(',', '.')}";
        }

        public double GetTotalDeposited()
        {
            return _transactions.Where(item => item.Type == "Deposit").ToList().Sum(x => x.Amount);
        }

        public double GetTotalWithdrawn()
        {
            return _transactions.Where(item => item.Type == "Withdrawal").ToList().Sum(x => x.Amount);
        }

        public void Clear()
        {
            _transactions.Clear();
        }
    }
}
