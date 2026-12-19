namespace wordy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("wordy");
            Console.Write("Dictionary PATH: ");
            string path = args.Length > 0
                ? args[0]
                : Console.ReadLine()!;

            Console.Write("\nWords to find: ");
            int words;
            if (args.Length > 1)
            {
                if (!int.TryParse(Console.ReadLine()!, out words))
                    Console.WriteLine("\nFailed: Tried to parse the 2nd argument (words to find) but failed. Exiting.");
                return;
            }
            else
            {
                while (!int.TryParse(Console.ReadLine()!, out words))
                {
                    Console.WriteLine("Invalid number.");
                    Console.Write("Words to find: ");
                }
            }

            Console.Write("\nPattern: ");
            string pattern = args.Length > 2
                ? args[2]
                : Console.ReadLine()!;

            string[] dictionary; 
            try
            {
                dictionary = File.ReadAllLines(path);
            }
            catch (Exception)
            {
                Console.WriteLine($"\nFailed reading file: {path}. Make sure you have enterred the correct directory, make sure you have access to the file, and try again.");
                return;
            }
        }
    }
}
