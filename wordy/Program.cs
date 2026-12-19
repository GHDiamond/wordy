namespace wordy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("PATH: ");
            string path = args.Length > 0 
                ? args[0] 
                : Console.ReadLine()!;
        }
    }
}
