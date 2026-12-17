using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task3.V2.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task3.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckPurchaseAmountValid()
        {
            DataService ds = new DataService();
            double res = ds.PurchaseAmount(10.5, 2, 3.25, 4);
            Assert.AreEqual(34.0, res);
        }
    }
}