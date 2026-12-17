using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.EsikovKD.Sprint1.Task6.V9.Lib
{
    public class DataService : ISprint1Task6V9
    {
        public string MoveLetterToStart(string text)
        {
            string[] words = text.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 1)
                {
                    words[i] = words[i][words[i].Length - 1] + words[i].Substring(0, words[i].Length - 1);
                }
            }
            string res = string.Join(" ", words);
            return res;
        }
    }
}