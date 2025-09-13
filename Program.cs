using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_81
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "This is a test this is only a test";
            List<string> uniqueWords = new List<string>();
            List<int> wordCounts = new List<int>();

            text = text.ToLower();
            string[] words = text.Split(' ');
            int k = 0;
            for (int i = 0; i < words.Length; ++i)
            {
                if (uniqueWords.Contains(words[i]))
                {
                    continue;
                }

                wordCounts.Add(0);
                for (int j = i; j < words.Length; ++j)
                {
                    if (words[i] == words[j])
                    {
                        if (wordCounts[k] == 0)
                        {
                            uniqueWords.Add(words[i]);
                        }
                        wordCounts[k]++;
                    }
                    else
                    {
                        continue;
                    }
                }
                Console.WriteLine($"{uniqueWords[k]} : {wordCounts[k]}");
                ++k;
            }
        }
    }
}
