using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task7.V22.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task7.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(0.5, 0.2);
            Assert.AreEqual(1.191, res);
        }
    }
}