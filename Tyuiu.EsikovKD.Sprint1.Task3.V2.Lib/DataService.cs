using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.EsikovKD.Sprint1.Task3.V2.Lib
{
    public class DataService : ISprint1Task3V2
    {
        public double PurchaseAmount(double price1, int count1, double price2, int count2)
        {
            double res = price1 * count1 + price2 * count2;
            res = Math.Round(res, 3);
            return res;
        }
    }
}