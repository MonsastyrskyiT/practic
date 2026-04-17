namespace ConsoleApp4
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await PourCoffeeAsync();//кавa
            await FryEggsAsync();// яйця
            await FryBaconAsync();//бекон
            await ToastBreadAsync();//тост
        }

        static async Task PourCoffeeAsync()
        {
            Console.WriteLine(" Починаємо наливати каву...");
            await Task.Delay(1000);
            Console.WriteLine(" Кава готова!");
            
        }

        static async Task FryEggsAsync()
        {
            Console.WriteLine(" Починаємо смажити яйця...");
            await Task.Delay(3000);
            Console.WriteLine(" Яйця готові!");
        }
        static async Task FryBaconAsync()
        {
            Console.WriteLine("Починаємо смажити бекон...");
            await Task.Delay(2500);
            Console.WriteLine("Бекон готовий!");
        }
        static async Task ToastBreadAsync()
        {
            Console.WriteLine("Починаємо смажити тост...");
            await Task.Delay(1500);
            Console.WriteLine("Тост підсмажився!");
        }


    }
}
