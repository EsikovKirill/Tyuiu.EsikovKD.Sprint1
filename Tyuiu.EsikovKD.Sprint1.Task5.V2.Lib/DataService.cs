using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.EsikovKD.Sprint1.Task5.V2.Lib
{
    public class DataService : ISprint1Task5V2
    {
        public int FahrenheitToСelsius(double fahrenheit)
        {
            double celsius = (fahrenheit - 32) * 5 / 9;
            int res = Convert.ToInt32(celsius);
            return res;
        }
    }
}