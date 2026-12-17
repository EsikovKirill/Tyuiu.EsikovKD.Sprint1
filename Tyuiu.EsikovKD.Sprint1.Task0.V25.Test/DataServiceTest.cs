using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task0.V25.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task0.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            double res = ds.Calculate();
            Assert.AreEqual(3.0, res);
        }
    }
}