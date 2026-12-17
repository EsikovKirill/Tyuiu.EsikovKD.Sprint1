using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using Tyuiu.EsikovKD.Sprint1.Task6.V9.Lib;

namespace Tyuiu.EsikovKD.Sprint1.Task6.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckMoveLetterToStartValid()
        {
            DataService ds = new DataService();
            string res = ds.MoveLetterToStart("abc de");
            Assert.AreEqual("cab ed", res);
        }
    }
}