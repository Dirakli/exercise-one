namespace ConsoleApp316
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string filePath = @"D:\newTest.txt";

            File.WriteAllText(filePath, "2\n4\n8\n16\n32\n64");

            StreamReader reader = new StreamReader(filePath);

            int sum = 0;

            while (!reader.EndOfStream)
            {
                string? line = reader.ReadLine();
                if (line != null)
                {
                    int number = int.Parse(line);
                    sum += number;
                }
            }

            reader.Close();
            Console.WriteLine(sum);
        }
    }
}