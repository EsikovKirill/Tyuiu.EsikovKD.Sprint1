using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task2.V15.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task2.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateCubeVolumeValid()
        {
            DataService ds = new DataService();
            int res = ds.CalculateCubeVolume(3);
            Assert.AreEqual(27, res);
        }
    }
}