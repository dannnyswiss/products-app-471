using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductsApp471.Models;

namespace ProductsApp.Tests
{
    [TestClass]
    public class TrainCompositionTests
    {
        [TestMethod]
        public void Wagons_detach_from_the_end_asked_for()
        {
            var train = new TrainComposition();
            train.AttachWagonFromLeft(7);
            train.AttachWagonFromLeft(13);

            Assert.AreEqual(7, train.DetachWagonFromRight());
            Assert.AreEqual(13, train.DetachWagonFromLeft());
        }

        [TestMethod]
        public void Detaching_from_an_empty_train_fails()
        {
            Assert.ThrowsException<IndexOutOfRangeException>(() => new TrainComposition().DetachWagonFromLeft());
            Assert.ThrowsException<IndexOutOfRangeException>(() => new TrainComposition().DetachWagonFromRight());
        }
    }

    [TestClass]
    public class TwoSumTests
    {
        [TestMethod]
        public void Finds_the_positions_of_two_numbers_with_the_sum()
        {
            var found = TwoSum.FindTwoSum(new List<int> { 3, 1, 5, 7, 5, 9 }, 10);

            Assert.AreEqual(Tuple.Create(0, 3), found);
        }

        [TestMethod]
        public void A_number_is_not_paired_with_itself()
        {
            Assert.IsNull(TwoSum.FindTwoSum(new List<int> { 5, 1 }, 10));
        }
    }

    [TestClass]
    public class AccountTests
    {
        [TestMethod]
        public void A_negative_overdraft_limit_becomes_zero()
        {
            Assert.AreEqual(0, new Account(-20).OverdraftLimit);
        }

        [TestMethod]
        public void Withdrawals_stop_at_the_overdraft_limit()
        {
            var account = new Account(20);

            Assert.IsTrue(account.Withdraw(20));
            Assert.IsFalse(account.Withdraw(1));
            Assert.AreEqual(-20, account.Balance);
        }
    }
}
