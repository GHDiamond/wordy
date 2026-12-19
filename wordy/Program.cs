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
                if (!int.TryParse(args[1], out words))
                {
                    Console.WriteLine("\nFailed: Tried to parse the 2nd argument (words to find) but failed. Exiting.");
                    return;
                }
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
                Console.WriteLine($"\n{dictionary.Length} total words found.");
            }
            catch (Exception)
            {
                Console.WriteLine($"\nFailed reading file: {path}. Make sure you have enterred the correct directory, make sure you have access to the file, and try again.");
                return;
            }

            Console.WriteLine("\nFinding matches...");
            int count = 0;
            foreach (var word in dictionary)
            {
                if (count > words)
                    break;
                if (word.ToLower().Contains(pattern.ToLower()))
                {
                    Console.WriteLine(word); 
                    count++;
                }
            }
            Console.WriteLine($"\n{count}/{words}/{dictionary.Length}");
        }
    }
}
