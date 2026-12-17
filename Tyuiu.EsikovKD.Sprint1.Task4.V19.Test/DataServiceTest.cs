using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task4.V19.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task4.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(5.0, 4.0);
            Assert.AreEqual(3.0, res);
        }
    }
}