using System;
using BlockchainModels.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlockchainModels.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {

        }
        [TestMethod]
        public void getBorrowerList()
        {
            ManageLoanRepository obj = new ManageLoanRepository();
            var lst = obj.getBorrowerInfo(); 
        }
    }
}
