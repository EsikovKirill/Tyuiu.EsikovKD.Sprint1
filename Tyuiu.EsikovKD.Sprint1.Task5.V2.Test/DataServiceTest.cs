using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task5.V2.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task5.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckFahrenheitToСelsiusValid()
        {
            DataService ds = new DataService();
            int res = ds.FahrenheitToСelsius(212.0);
            Assert.AreEqual(100, res);
        }
    }
}