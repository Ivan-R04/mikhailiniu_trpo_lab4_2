using Microsoft.VisualStudio.TestTools.UnitTesting;
using BankAccountNSMikhailinIU;

namespace BankTestsMikhailinIU
{
    [TestClass]
    public class BankAccountTestMikhailinIU
    {
        [TestMethod]
        public void DebitMikhailinIU_WithValidAmount_UpdatesBalance()
        {
            // Arrange
            double beginningBalance = 11.99;
            double debitAmount = 4.55;
            double expected = 7.44;
            BankAccountMikhailinIU accountMikhailinIU = new BankAccountMikhailinIU("Mr. Bryan Walton", beginningBalance);

            // Act
            accountMikhailinIU.Debit(debitAmount);

            // Assert
            double actual = accountMikhailinIU.BalanceMikhailinIU;
            Assert.AreEqual(expected, actual, 0.001, "Account not debited correctly");
        }

        [TestMethod]
        public void DebitMikhailinIU_WhenAmountIsLessThanZero_ShouldThrowArgumentOutOfRange()
        {
            // Arrange
            double beginningBalance = 11.99;
            double debitAmount = -100.0;
            BankAccountMikhailinIU accountMikhailinIU =
                new BankAccountMikhailinIU("Mr. Bryan Walton", beginningBalance);

            // Act
            try
            {
                accountMikhailinIU.Debit(debitAmount);
            }
            catch (System.ArgumentOutOfRangeException e)
            {
                // Assert
                StringAssert.Contains(e.Message, BankAccountMikhailinIU.DebitAmountLessThanZeroMessageMikhailinIU);
                return;
            }

            Assert.Fail("The expected exception was not thrown.");
        }

        [TestMethod]
        public void DebitMikhailinIU_WhenAmountIsMoreThanBalance_ShouldThrowArgumentOutOfRange()
        {
            // Arrange
            double beginningBalance = 11.99;
            double debitAmount = 20.0;
            BankAccountMikhailinIU accountMikhailinIU = new BankAccountMikhailinIU("Mr. Bryan Walton", beginningBalance);

            // Act
            try
            {
                accountMikhailinIU.Debit(debitAmount);
            }
            catch (System.ArgumentOutOfRangeException e)
            {
                // Assert
                StringAssert.Contains(e.Message, BankAccountMikhailinIU.DebitAmountExceedsBalanceMessageMikhailinIU);
                return;  // важно! выходим после успешной проверки
            }

            Assert.Fail("The expected exception was not thrown.");
        }
    }
}
