namespace Task1
{
    public class SupportRequest
    {
        public string Issue { get; set; }
        public int RequiredLevel { get; set; }
    }

    public abstract class SupportHandler
    {
        protected SupportHandler _nextHandler;
        protected int _level;

        public void SetNext(SupportHandler next)
        {
            _nextHandler = next;
        }

        public void Handle(SupportRequest request)
        {
            if (_level == request.RequiredLevel)
            {
                Process(request);
            }
            else if (_nextHandler != null)
            {
                _nextHandler.Handle(request);
            }
            else
            {
                Console.WriteLine("На жаль, жоден рівень підтримки не підходить. Спробуйте ще раз.\n");
            }
        }

        protected abstract void Process(SupportRequest request);
    }

    // Рівень 1: Загальні питання
    public class Level1Handler : SupportHandler
    {
        public Level1Handler()
        {
            _level = 1;
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine($"Рівень 1 підтримки опрацьовує питання: {request.Issue}");
            Console.WriteLine("Проблему вирішено на рівні 1. Дякуємо за звернення!\n");
        }
    }

    // Рівень 2: Технічні питання
    public class Level2Handler : SupportHandler
    {
        public Level2Handler()
        {
            _level = 2;
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine($"Рівень 2 підтримки опрацьовує питання: {request.Issue}");
            Console.WriteLine("Проблему вирішено на рівні 2. Дякуємо за звернення!\n");
        }
    }

    // Рівень 3: Фінансові питання
    public class Level3Handler : SupportHandler
    {
        public Level3Handler()
        {
            _level = 3;
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine($"Рівень 3 підтримки опрацьовує питання: {request.Issue}");
            Console.WriteLine("Проблему вирішено на рівні 3. Дякуємо за звернення!\n");
        }
    }

    // Рівень 4: Ескалація керівництву
    public class Level4Handler : SupportHandler
    {
        public Level4Handler()
        {
            _level = 4;
        }

        protected override void Process(SupportRequest request)
        {
            Console.WriteLine($"Рівень 4 підтримки (керівництво) опрацьовує питання: {request.Issue}");
            Console.WriteLine("Проблему вирішено на найвищому рівні. Дякуємо за звернення!\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Завдання 1:\n");

            var level1 = new Level1Handler();
            var level2 = new Level2Handler();
            var level3 = new Level3Handler();
            var level4 = new Level4Handler();

            level1.SetNext(level2);
            level2.SetNext(level3);
            level3.SetNext(level4);

            while (true)
            {
                Console.WriteLine("Оберіть тип вашого питання:");
                Console.WriteLine("1 - Загальне питання (рахунок, тарифи)");
                Console.WriteLine("2 - Технічна проблема (не працює інтернет)");
                Console.WriteLine("3 - Фінансове питання (помилка платежу)");
                Console.WriteLine("4 - Скарга / ескалація");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string input = Console.ReadLine();
                if (input == "0") break;

                if (!int.TryParse(input, out int choice) || choice < 1 || choice > 4)
                {
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.\n");
                    continue;
                }

                var request = new SupportRequest
                {
                    Issue = $"Питання типу {choice}",
                    RequiredLevel = choice
                };

                level1.Handle(request);
            }

            Console.WriteLine("Дякуємо за користування системою підтримки!");
            Console.ReadLine();
        }
    }
}