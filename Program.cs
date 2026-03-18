using static System.Net.Mime.MediaTypeNames;

namespace Thread3
{
    public class Test
    {
        public static int Counter = 0;
    }


    internal class Program
    {

        static object obj = new object();
        public static class Test
        {
            public static int Counter { get; set; } = 0;
        }
        static void Main(string[] args)
        {

            Thread[] threads = new Thread[5];

            for (int k = 0; k < threads.Length; k++)

                threads[k] = new Thread(() =>
                {

                    for (int i = 0; i < 1000000; i++)
                    {
                        lock (obj)
                        {
                            Test.Counter++;
                        }
                    }
                });


            for (int i = 0; i < threads.Length; i++)
            {

                threads[i].Start();
                 
            }

            for (int i = 0; i < threads.Length; i++)
            {
                threads[i].Join();
                Console.WriteLine(Test.Counter);
            }
        }
    }
}