using System.Globalization;
using System.Linq;

namespace CarApp
{
    internal class Program
    {
        // Колекція та основне меню з Lab 3 збережені й розширені для Lab 4.
        private static readonly List<Car> cars = new();
        private static int maxCars;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==================================");
            Console.WriteLine("       CAR MANAGEMENT SYSTEM");
            Console.WriteLine("       LABORATORY WORK 4");
            Console.WriteLine("==================================");

            maxCars = ReadInt("Введіть максимальну кількість автомобілів: ", 1, 1000);

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n========== ГОЛОВНЕ МЕНЮ ==========");
                Console.WriteLine("1 - Додати автомобіль");
                Console.WriteLine("2 - Переглянути всі автомобілі");
                Console.WriteLine("3 - Знайти автомобіль");
                Console.WriteLine("4 - Продемонструвати поведінку");
                Console.WriteLine("5 - Видалити автомобіль");
                Console.WriteLine("6 - Продемонструвати static-методи");
                Console.WriteLine("0 - Вийти з програми");
                Console.WriteLine($"Заповненість: {cars.Count} / {maxCars}");
                Console.WriteLine("==================================");

                int choice = ReadInt("Ваш вибір: ", 0, 6);
                switch (choice)
                {
                    case 1: AddCar(); break;
                    case 2: ShowAllCars(); break;
                    case 3: FindCar(); break;
                    case 4: DemonstrateBehavior(); break;
                    case 5: DeleteCar(); break;
                    case 6: DemonstrateStaticMethods(); break;
                    case 0:
                        running = false;
                        Console.WriteLine("Роботу програми завершено.");
                        break;
                }
            }
        }

        private static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value) &&
                    value >= min && value <= max)
                    return value;

                Console.WriteLine($"Помилка! Введіть ціле число від {min} до {max}.");
            }
        }

        private static double ReadDouble(string message, double min, double max)
        {
            while (true)
            {
                Console.Write(message);
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value) &&
                    double.IsFinite(value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Помилка! Введіть число від {min} до {max}.");
            }
        }

        private static string ReadText(string message, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(message);
                string value = (Console.ReadLine() ?? "").Trim();

                bool validCharacters = value.All(c =>
                    char.IsLetterOrDigit(c) || c == ' ' || c == '-');

                if (value.Length >= minLength && value.Length <= maxLength &&
                    validCharacters)
                    return value;

                Console.WriteLine(
                    $"Помилка! Довжина має бути від {minLength} до {maxLength} символів. Дозволені літери, цифри, пробіл і дефіс.");
            }
        }

        private static DateTime ReadProductionDate(int year)
        {
            while (true)
            {
                Console.Write("Дата виробництва (dd.MM.yyyy): ");
                if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None,
                    out DateTime date) &&
                    date >= new DateTime(1886, 1, 1) &&
                    date <= DateTime.Today && date.Year == year)
                    return date;

                Console.WriteLine(
                    "Помилка! Введіть коректну дату, що відповідає року випуску.");
            }
        }

        private static FuelType ReadFuelType()
        {
            Console.WriteLine("\nТип палива:");
            Console.WriteLine("1 - Petrol");
            Console.WriteLine("2 - Diesel");
            Console.WriteLine("3 - Hybrid");
            Console.WriteLine("4 - Electric");
            Console.WriteLine("5 - Gas");
            return (FuelType)ReadInt("Ваш вибір: ", 1, 5);
        }

        private static void AddCar()
        {
            if (cars.Count >= maxCars)
            {
                Console.WriteLine($"Досягнуто ліміт N = {maxCars}. Неможливо додати новий автомобіль.");
                return;
            }

            Console.WriteLine("\n========== ДОДАВАННЯ АВТОМОБІЛЯ ==========");
            Console.WriteLine("1 - Додати вручну (повний конструктор)");
            Console.WriteLine("2 - Автоматично створити випадковим конструктором");
            Console.WriteLine("3 - Створити без параметрів з ініціалізатором об'єкта");
            Console.WriteLine("4 - Додати автомобіль через рядок (TryParse)");
            int mode = ReadInt("Оберіть режим: ", 1, 4);

            try
            {
                Car car;
                if (mode == 1)
                {
                    car = CreateCarManually();
                }
                else if (mode == 2)
                {
                    car = GenerateCarWithRandomConstructor();
                }
                else if (mode == 3)
                {
                    car = new Car
                    {
                        Name = $"Автомобіль {cars.Count + 1}",
                        Brand = "Toyota",
                        Year = DateTime.Today.Year,
                        Fuel = FuelType.Petrol,
                        EngineVolume = 1.8,
                        Horsepower = 140,
                        Mileage = 0,
                        Color = "Сірий",
                        IsInsured = false
                    };
                    Console.WriteLine("[Ініціалізатор об'єкта] Значення Name, Brand, Year та інші властивості задані після Car().");
                }
                else
                {
                    Console.WriteLine("Формат: Назва;Марка;Рік;Об'єм;Потужність;Пробіг;Fuel;Дата;Колір;Страхування");
                    Console.WriteLine("Приклад: M5;BMW;2022;4.4;625;50000;Petrol;15.03.2022;Чорний;true");
                    Console.Write("Введіть рядок: ");
                    string line = Console.ReadLine() ?? string.Empty;
                    if (!Car.TryParse(line, out Car? parsed) || parsed == null)
                    {
                        Console.WriteLine("TryParse: не вдалося створити автомобіль. Перевірте формат і значення.");
                        return;
                    }
                    car = parsed;
                    Console.WriteLine("TryParse: рядок успішно перетворено на об'єкт.");
                    Console.WriteLine($"ToString(): {car}");
                }

                if (cars.Any(c => c.Name.Equals(car.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Автомобіль з такою назвою вже існує. Додавання скасовано.");
                    return;
                }

                cars.Add(car);
                Console.WriteLine($"\nУспіх! Автомобіль '{car.Name}' додано.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка властивості: {ex.Message}");
            }
        }

        private static Car CreateCarManually()
        {
            string name;
            while (true)
            {
                name = ReadText("Назва моделі: ", 2, 40);
                if (!cars.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                    break;
                Console.WriteLine("Автомобіль з такою назвою вже існує!");
            }

            string brand = ReadText("Марка автомобіля: ", 2, 30);
            int year = ReadInt($"Рік випуску (1886-{DateTime.Today.Year}): ",
                1886, DateTime.Today.Year);
            FuelType fuel = ReadFuelType();

            double engineVolume = fuel == FuelType.Electric
                ? 0
                : ReadDouble("Об'єм двигуна (0.1-10 л): ", 0.1, 10);

            int horsepower = ReadInt("Потужність (1-2000 к.с.): ", 1, 2000);
            double mileage = ReadDouble("Пробіг (0-2000000 км): ", 0, 2_000_000);
            DateTime productionDate = ReadProductionDate(year);

            Console.Write("Колір (Enter — не вказано): ");
            string color = Console.ReadLine() ?? "";
            Console.Write("Автомобіль застрахований? (1 — так, 0 — ні): ");
            bool insured = ReadYesNo();

            return new Car(name, brand, year, engineVolume, horsepower,
                mileage, fuel, productionDate, color, insured);
        }

        private static Car GenerateCar()
        {
            string[] brands = { "Toyota", "BMW", "Mercedes", "Audi", "Volkswagen" };
            string[] models = { "Corolla", "X5", "C Class", "A4", "Golf" };
            Random random = Random.Shared;
            int index = random.Next(brands.Length);
            int year = random.Next(2005, DateTime.Today.Year + 1);
            FuelType fuel = (FuelType)random.Next(1, 6);
            if (fuel == FuelType.Electric) fuel = FuelType.Hybrid;

            string modelName = $"{models[index]}-{random.Next(100, 999)}";
            while (cars.Any(c => c.Name.Equals(modelName, StringComparison.OrdinalIgnoreCase)))
                modelName = $"{models[index]}-{random.Next(100, 999)}";

            DateTime date = new DateTime(year, random.Next(1, 13), 1);
            double volume = Math.Round(random.NextDouble() * 3.0 + 1.0, 1);
            return new Car(modelName, brands[index], year, volume,
                random.Next(80, 401), random.Next(0, 250_001),
                fuel, date, "Чорний", false);
        }

        private static Car GenerateCarWithRandomConstructor()
        {
            string[] brands = { "Toyota", "BMW", "Mercedes", "Audi", "Volkswagen" };
            string[] models = { "Corolla", "X5", "C Class", "A4", "Golf" };
            Random random = Random.Shared;
            int index = random.Next(brands.Length);
            string model = $"{models[index]}-{random.Next(100, 999)}";
            int year = random.Next(2005, DateTime.Today.Year + 1);
            DateTime date = new DateTime(year, random.Next(1, 13), 1);
            FuelType fuel = (FuelType)random.Next(1, 6);
            if (fuel == FuelType.Electric) fuel = FuelType.Hybrid;
            double volume = Math.Round(random.NextDouble() * 3.0 + 1.0, 1);

            int constructorChoice = random.Next(1, 4);
            Console.WriteLine($"[Генератор] Випадково обрано варіант конструктора №{constructorChoice}.");

            return constructorChoice switch
            {
                1 => new Car(model, brands[index]),
                2 => new Car(model, brands[index], year, volume,
                    random.Next(90, 401), random.Next(0, 250_001), fuel, date),
                _ => new Car(model, brands[index], year, volume,
                    random.Next(90, 401), random.Next(0, 250_001), fuel, date,
                    "Чорний", random.Next(2) == 1)
            };
        }

        private static bool ReadYesNo()
        {
            while (true)
            {
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (input is "1" or "так" or "т" or "y" or "yes") return true;
                if (input is "0" or "ні" or "н" or "n" or "no") return false;
                Console.Write("Помилка! Введіть 1/так або 0/ні: ");
            }
        }

        private static void ShowAllCars()
        {
            Console.WriteLine("\n========== СПИСОК АВТОМОБІЛІВ ==========");
            Console.WriteLine($"Загальна кількість коректно створених об'єктів: {Car.CreatedCount}");
            if (cars.Count == 0)
            {
                Console.WriteLine("Жодного автомобіля не знайдено.");
                return;
            }

            Console.WriteLine("{0,-4} {1,-20} {2,-15} {3,-8} {4,-10} {5,-12}",
                "№", "Модель", "Марка", "Рік", "Паливо", "Пробіг");
            for (int i = 0; i < cars.Count; i++)
            {
                Car c = cars[i];
                Console.WriteLine("{0,-4} {1,-20} {2,-15} {3,-8} {4,-10} {5,-12:F0}",
                    i + 1, c.Name, c.Brand, c.Year, c.Fuel, c.Mileage);
            }
            Console.WriteLine($"Заповненість: {cars.Count} / {maxCars}");
        }

        private static void FindCar()
        {
            Console.WriteLine("\n========== ПОШУК АВТОМОБІЛЯ ==========");
            if (cars.Count == 0)
            {
                Console.WriteLine("Список порожній, пошук неможливий.");
                return;
            }

            Console.WriteLine("1 - Пошук за назвою моделі");
            Console.WriteLine("2 - Пошук за маркою");
            int choice = ReadInt("Ваш вибір: ", 1, 2);
            string search = ReadText("Введіть пошуковий запит: ", 2, 40);

            List<Car> results = choice == 1
                ? cars.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList()
                : cars.Where(c => c.Brand.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("Жодного автомобіля не знайдено.");
                return;
            }

            Console.WriteLine("\nРезультати пошуку:");
            foreach (Car car in results)
                car.DisplayInfo();
        }

        private static void DemonstrateBehavior()
        {
            Console.WriteLine("\n========== ДЕМОНСТРАЦІЯ ПОВЕДІНКИ ==========");
            if (cars.Count == 0)
            {
                Console.WriteLine("Немає автомобілів для демонстрації.");
                return;
            }

            for (int i = 0; i < cars.Count; i++)
                Console.WriteLine($"{i + 1} - {cars[i].Brand} {cars[i].Name}");

            int number = ReadInt("Оберіть номер автомобіля: ", 1, cars.Count);
            Car car = cars[number - 1];
            bool active = true;

            while (active)
            {
                Console.WriteLine($"\nАвтомобіль: {car.Brand} {car.Name}");
                Console.WriteLine("1 - Запустити двигун");
                Console.WriteLine("2 - Прискоритися");
                Console.WriteLine("3 - Загальмувати");
                Console.WriteLine("4 - Вимкнути двигун");
                Console.WriteLine("5 - Переглянути інформацію");
                Console.WriteLine("6 - Прискорення з коефіцієнтом (Accelerate(double))");
                Console.WriteLine("7 - Прискорення з режимом руху (Accelerate(int, string))");
                Console.WriteLine("0 - Повернутися до головного меню");

                int choice = ReadInt("Ваш вибір: ", 0, 7);
                try
                {
                    switch (choice)
                    {
                        case 1: car.StartEngine(); break;
                        case 2:
                            car.Accelerate(ReadInt("На скільки км/год прискоритися (1-300): ", 1, 300));
                            break;
                        case 3:
                            car.Brake(ReadInt("На скільки км/год загальмувати (1-350): ", 1, 350));
                            break;
                        case 4: car.StopEngine(); break;
                        case 5: car.DisplayInfo(); break;
                        case 6:
                            Console.WriteLine("Викликано Accelerate(double factor).");
                            car.Accelerate(ReadDouble("Коефіцієнт (1.01-3.0): ", 1.01, 3.0));
                            break;
                        case 7:
                            Console.WriteLine("Викликано Accelerate(int speed, string drivingMode).");
                            int extraSpeed = ReadInt("На скільки км/год прискоритися (1-300): ", 1, 300);
                            Console.Write("Режим руху: ");
                            string drivingMode = Console.ReadLine() ?? "";
                            car.Accelerate(extraSpeed, drivingMode);
                            break;
                        case 0: active = false; break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }
        }

        private static void DemonstrateStaticMethods()
        {
            Console.WriteLine("\n========== STATIC-МЕТОДИ КЛАСУ CAR ==========");
            Console.WriteLine($"CreatedCount — створено коректних автомобілів: {Car.CreatedCount}");
            Console.WriteLine($"Поточна ціна пального: {Car.FuelPricePerLiter:F2} євро/л");
            Console.WriteLine($"Орієнтовна вартість 40 літрів: {Car.EstimateFuelCost(40):F2} євро");

            Console.Write("Введіть нову ціну пального (0.01-10 євро/л, Enter — залишити): ");
            string priceInput = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                try
                {
                    string normalized = priceInput.Trim().Replace(',', '.');
                    if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double price))
                        throw new FormatException("Ціна має бути числом.");
                    Car.FuelPricePerLiter = price;
                    Console.WriteLine($"Нову ціну встановлено: {Car.FuelPricePerLiter:F2} євро/л");
                    Console.WriteLine($"Вартість 40 літрів: {Car.EstimateFuelCost(40):F2} євро");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }

            string sample = "M5;BMW;2022;4.4;625;50000;Petrol;15.03.2022;Чорний;true";
            Console.WriteLine("\nПриклад Parse/TryParse:");
            Console.WriteLine($"Вхідний рядок: {sample}");
            if (Car.TryParse(sample, out Car? parsed) && parsed != null)
            {
                Console.WriteLine("TryParse: успішно.");
                Console.WriteLine($"Створений об'єкт: {parsed}");
                Console.WriteLine($"CreatedCount після Parse/TryParse: {Car.CreatedCount}");
            }

            if (cars.Count > 0)
            {
                Console.WriteLine("\nToString() для першого автомобіля у списку:");
                Console.WriteLine(cars[0].ToString());
            }
            else
            {
                Console.WriteLine("Список поки порожній — додайте автомобіль, щоб показати ToString().");
            }
        }

        private static void DeleteCar()
        {
            Console.WriteLine("\n========== ВИДАЛЕННЯ АВТОМОБІЛЯ ==========");
            if (cars.Count == 0)
            {
                Console.WriteLine("Список порожній, видалення неможливе.");
                return;
            }

            for (int i = 0; i < cars.Count; i++)
                Console.WriteLine($"{i + 1} - {cars[i].Brand} {cars[i].Name}");

            int number = ReadInt("Введіть номер автомобіля для видалення (0 — скасувати): ",
                0, cars.Count);
            if (number == 0)
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            Car removed = cars[number - 1];
            Console.Write($"Підтвердити видалення '{removed.Name}'? (1 — так, 0 — ні): ");
            if (ReadYesNo())
            {
                cars.RemoveAt(number - 1);
                Console.WriteLine($"Автомобіль '{removed.Name}' успішно видалено.");
            }
            else
            {
                Console.WriteLine("Видалення скасовано.");
            }
        }
    }
}
