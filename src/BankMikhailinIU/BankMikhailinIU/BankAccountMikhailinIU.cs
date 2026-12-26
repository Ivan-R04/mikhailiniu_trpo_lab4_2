using System;

namespace BankAccountNSMikhailinIU
{
    /// <summary>
    /// Bank account demo class.
    /// </summary>
    public class BankAccountMikhailinIU
    {
        private readonly string m_customerNameMikhailinIU;
        private double m_balancemikhailiniu;

        private BankAccountMikhailinIU() { }

        public BankAccountMikhailinIU(string customerName, double balance)
        {
            m_customerNameMikhailinIU = customerName;
            m_balancemikhailiniu = balance;
        }

        public string CustomerNameMikhailinIU
        {
            get { return m_customerNameMikhailinIU; }
        }

        public double BalanceMikhailinIU
        {
            get { return m_balancemikhailiniu; }
        }

        public const string DebitAmountExceedsBalanceMessageMikhailinIU = "Debit amount exceeds balance";
        public const string DebitAmountLessThanZeroMessageMikhailinIU = "Debit amount is less than zero";

        public void Debit(double amount)
        {
            if (amount > m_balancemikhailiniu)
            {
                throw new System.ArgumentOutOfRangeException("amount", amount, DebitAmountExceedsBalanceMessageMikhailinIU);
            }

            if (amount < 0)
            {
                throw new System.ArgumentOutOfRangeException("amount", amount, DebitAmountLessThanZeroMessageMikhailinIU);
            }

            m_balancemikhailiniu -= amount; // intentionally incorrect code
        }

        public void Credit(double amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount");
            }

            m_balancemikhailiniu += amount;
        }

        public static void Main()
        {
            BankAccountMikhailinIU bamikhailiniu = new BankAccountMikhailinIU("Mr. Bryan Walton", 11.99);

            bamikhailiniu.Credit(5.77);
            bamikhailiniu.Debit(11.22);
            Console.WriteLine("Current balance is ${0}", bamikhailiniu.BalanceMikhailinIU);
        }
    }
}
// feature-branch: исправлена ошибка '+'на '-' d строке 46 // feature-branch: исправлена ошибка '+'на '-' d строке 46
