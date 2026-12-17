using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.EsikovKD.Sprint1.Task2.V15.Lib
{
    public class DataService : ISprint1Task2V15
    {
        public int CalculateCubeVolume(int side)
        {
            int volume = side * side * side;
            return volume;
        }
    }
}