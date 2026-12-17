using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task1.V6.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task1.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(4, 2);
            Assert.AreEqual(1.0, res);
        }
    }
}