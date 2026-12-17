using System;
using System.Text.RegularExpressions;
using System.Globalization;

namespace CarApp
{
    /// <summary>
    /// Клас автомобіля. Lab 4 є продовженням Lab 3:
    /// предметна область, назви характеристик і поведінка автомобіля збережені,
    /// а поля інкапсульовані за допомогою private та public properties.
    /// </summary>
    public class Car
    {
        // Статичні дані спільні для всіх автомобілів.
        private static int _createdCount;
        private static double _fuelPricePerLiter = 1.75;

        public static int CreatedCount => _createdCount;

        public static double FuelPricePerLiter
        {
            get => _fuelPricePerLiter;
            set
            {
                if (!double.IsFinite(value) || value <= 0 || value > 10)
                    throw new ArgumentOutOfRangeException(nameof(value),
                        "Ціна пального має бути більшою за 0 і не перевищувати 10 євро.");
                _fuelPricePerLiter = value;
            }
        }

        // Усі звичайні поля класу закриті.
        private string _name = "Автомобіль";
        private string _brand = "Невідомо";
        private int _year = DateTime.Today.Year;
        private double _engineVolume = 1.0;
        private int _horsepower = 100;
        private double _mileage;
        private FuelType _fuel = FuelType.Petrol;
        private DateTime _productionDate = DateTime.Today;
        private int _currentSpeed;
        private bool _isEngineRunning;

        // Автовластивості зі значеннями за замовчуванням.
        public string Color { get; set; } = "Не вказано";
        public bool IsInsured { get; set; } = false;

        public string Name
        {
            get => _name;
            set => _name = ValidateText(value, nameof(Name), 2, 40);
        }

        public string Brand
        {
            get => _brand;
            set => _brand = ValidateText(value, nameof(Brand), 2, 30);
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 1886 || value > DateTime.Today.Year)
                    throw new ArgumentOutOfRangeException(nameof(Year),
                        $"Рік випуску має бути від 1886 до {DateTime.Today.Year}.");
                _year = value;
            }
        }

        public double EngineVolume
        {
            get => _engineVolume;
            set
            {
                if (Fuel == FuelType.Electric)
                {
                    if (value != 0)
                        throw new ArgumentException(
                            "Для електромобіля об'єм двигуна має дорівнювати 0.");
                }
                else if (value < 0.1 || value > 10.0 || double.IsNaN(value) || double.IsInfinity(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(EngineVolume),
                        "Об'єм двигуна має бути від 0.1 до 10.0 л.");
                }

                _engineVolume = Math.Round(value, 1);
            }
        }

        public int Horsepower
        {
            get => _horsepower;
            set
            {
                if (value < 1 || value > 2000)
                    throw new ArgumentOutOfRangeException(nameof(Horsepower),
                        "Потужність має бути від 1 до 2000 к.с.");
                _horsepower = value;
            }
        }

        public double Mileage
        {
            get => _mileage;
            set
            {
                if (value < 0 || value > 2_000_000 || double.IsNaN(value) || double.IsInfinity(value))
                    throw new ArgumentOutOfRangeException(nameof(Mileage),
                        "Пробіг має бути від 0 до 2 000 000 км.");
                _mileage = Math.Round(value, 1);
            }
        }

        public FuelType Fuel
        {
            get => _fuel;
            set
            {
                if (!Enum.IsDefined(typeof(FuelType), value))
                    throw new ArgumentException("Невідомий тип палива.", nameof(Fuel));

                _fuel = value;
                if (_fuel == FuelType.Electric)
                    _engineVolume = 0;
                else if (_engineVolume == 0)
                    _engineVolume = 1.0;
            }
        }

        // Різні рівні доступу: прочитати дату можна зовні,
        // змінити її можна тільки через SetProductionDate().
        public DateTime ProductionDate
        {
            get => _productionDate;
            private set
            {
                DateTime minDate = new DateTime(1886, 1, 1);
                if (value.Date < minDate || value.Date > DateTime.Today)
                    throw new ArgumentOutOfRangeException(nameof(ProductionDate),
                        "Дата виробництва має бути в межах від 01.01.1886 до сьогодні.");
                if (value.Year != Year)
                    throw new ArgumentException(
                        "Рік дати виробництва має збігатися з роком випуску.");
                _productionDate = value.Date;
            }
        }

        public int CurrentSpeed
        {
            get => _currentSpeed;
            private set => _currentSpeed = ClampSpeed(value);
        }

        public bool IsEngineRunning
        {
            get => _isEngineRunning;
            private set => _isEngineRunning = value;
        }

        // Обчислювальна властивість без окремого поля.
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - Year;
                if (DateTime.Today < ProductionDate.AddYears(age))
                    age--;
                return Math.Max(0, age);
            }
        }

        // Конструктор без параметрів. Значення за замовчуванням
        // задаються ініціалізаторами полів та автовластивостей.
        public Car()
            : this("Автомобіль", "Невідомо", DateTime.Today.Year, 1.0, 100, 0,
                   FuelType.Petrol, DateTime.Today)
        {
            Color = "Не вказано";
            IsInsured = false;
            Console.WriteLine("[Конструктор] Car() — без параметрів.");
        }

        // Скорочений конструктор: делегує ініціалізацію повнішому.
        public Car(string name, string brand)
            : this(name, brand, DateTime.Today.Year, 1.6, 120, 0,
                   FuelType.Petrol, DateTime.Today)
        {
            Console.WriteLine("[Конструктор] Car(string name, string brand) — скорочений.");
        }

        // Основний конструктор із технічними характеристиками.
        public Car(string name, string brand, int year, double engineVolume,
            int horsepower, double mileage, FuelType fuel, DateTime productionDate)
        {
            Name = name;
            Brand = brand;
            Year = year;
            Fuel = fuel;
            EngineVolume = engineVolume;
            Horsepower = horsepower;
            Mileage = mileage;
            ProductionDate = productionDate;
            _createdCount++;
            Console.WriteLine("[Конструктор] Car(name, brand, year, volume, hp, mileage, fuel, date).");
        }

        // Повний конструктор викликає основний через this(...).
        public Car(string name, string brand, int year, double engineVolume,
            int horsepower, double mileage, FuelType fuel, DateTime productionDate,
            string color, bool isInsured)
            : this(name, brand, year, engineVolume, horsepower, mileage, fuel, productionDate)
        {
            Color = string.IsNullOrWhiteSpace(color) ? "Не вказано" : color.Trim();
            IsInsured = isInsured;
            Console.WriteLine("[Конструктор] Повний Car(..., color, isInsured), який викликав основний через this(...).");
        }

        // Статичний метод предметної області: оцінка вартості пального.
        public static double EstimateFuelCost(double liters)
        {
            if (!double.IsFinite(liters) || liters < 0 || liters > 10000)
                throw new ArgumentOutOfRangeException(nameof(liters),
                    "Кількість літрів має бути від 0 до 10000.");
            return Math.Round(liters * FuelPricePerLiter, 2);
        }

        // Формат: Name;Brand;Year;EngineVolume;Horsepower;Mileage;Fuel;ProductionDate;Color;IsInsured
        public override string ToString()
        {
            return string.Join(";", new string[]
            {
                Name, Brand, Year.ToString(CultureInfo.InvariantCulture),
                EngineVolume.ToString("0.0", CultureInfo.InvariantCulture),
                Horsepower.ToString(CultureInfo.InvariantCulture),
                Mileage.ToString("0.0", CultureInfo.InvariantCulture),
                Fuel.ToString(), ProductionDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                string.IsNullOrWhiteSpace(Color) ? "Не вказано" : Color.Trim(),
                IsInsured ? "true" : "false"
            });
        }

        public static Car Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Рядок автомобіля не може бути порожнім.", nameof(value));

            string[] parts = value.Split(';');
            if (parts.Length != 10)
                throw new FormatException("Очікується рівно 10 полів, розділених крапкою з комою.");

            string name = parts[0].Trim();
            string brand = parts[1].Trim();
            if (!int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int year))
                throw new FormatException("Поле 'Рік' має бути цілим числом.");
            if (!double.TryParse(parts[3].Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double volume))
                throw new FormatException("Поле 'Об'єм двигуна' має бути числом.");
            if (!int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int horsepower))
                throw new FormatException("Поле 'Потужність' має бути цілим числом.");
            if (!double.TryParse(parts[5].Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double mileage))
                throw new FormatException("Поле 'Пробіг' має бути числом.");
            if (!Enum.TryParse(parts[6].Trim(), true, out FuelType fuel) || !Enum.IsDefined(typeof(FuelType), fuel))
                throw new FormatException("Невідомий тип пального. Допустимі: Petrol, Diesel, Hybrid, Electric, Gas.");
            if (!DateTime.TryParseExact(parts[7].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime productionDate))
                throw new FormatException("Дата має бути у форматі dd.MM.yyyy.");

            string color = parts[8].Trim();
            string insuredText = parts[9].Trim().ToLowerInvariant();
            bool insured = insuredText switch
            {
                "true" or "1" or "так" or "yes" => true,
                "false" or "0" or "ні" or "no" => false,
                _ => throw new FormatException("Поле 'Страхування' має бути true/false, 1/0 або так/ні.")
            };

            return new Car(name, brand, year, volume, horsepower, mileage, fuel,
                productionDate, color, insured);
        }

        public static bool TryParse(string value, out Car? car)
        {
            try
            {
                car = Parse(value);
                return true;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException)
            {
                car = null;
                return false;
            }
        }

        public void SetProductionDate(DateTime date)
        {
            ProductionDate = date;
        }

        // Методи поведінки з Lab 1 збережені.
        public void StartEngine()
        {
            if (IsEngineRunning)
            {
                Console.WriteLine("Двигун вже запущений!");
                return;
            }

            IsEngineRunning = true;
            Console.WriteLine($"Двигун автомобіля {Name} запущено.");
        }

        public void StopEngine()
        {
            if (!IsEngineRunning)
            {
                Console.WriteLine("Двигун вже вимкнений!");
                return;
            }

            if (CurrentSpeed > 0)
            {
                Console.WriteLine("Неможливо вимкнути двигун під час руху!");
                return;
            }

            IsEngineRunning = false;
            Console.WriteLine($"Двигун автомобіля {Name} вимкнено.");
        }

        public void Accelerate(int speed)
        {
            EnsureEngineRunning();

            if (speed <= 0 || speed > 300)
                throw new ArgumentOutOfRangeException(nameof(speed),
                    "Прискорення має бути від 1 до 300 км/год.");

            CurrentSpeed = CurrentSpeed + speed;
            Console.WriteLine(
                $"Автомобіль {Name} прискорився. Поточна швидкість: {CurrentSpeed} км/год.");
        }

        // Перевантаження Accelerate: прискорення у відсотках/коефіцієнтом.
        public void Accelerate(double factor)
        {
            EnsureEngineRunning();

            if (!double.IsFinite(factor) || factor <= 1.0 || factor > 3.0)
                throw new ArgumentOutOfRangeException(nameof(factor),
                    "Коефіцієнт прискорення має бути більшим за 1.0 і не більшим за 3.0.");

            int increase = Math.Max(1, (int)Math.Round(Math.Max(CurrentSpeed, 10) * (factor - 1.0)));
            CurrentSpeed += increase;
            Console.WriteLine(
                $"Перевантаження Accelerate(double factor): коефіцієнт {factor:F2}. Швидкість: {CurrentSpeed} км/год.");
        }

        // Перевантаження Accelerate з текстовим описом режиму.
        public void Accelerate(int speed, string drivingMode)
        {
            if (string.IsNullOrWhiteSpace(drivingMode))
                throw new ArgumentException("Режим руху не може бути порожнім.", nameof(drivingMode));

            Console.WriteLine($"Перевантаження Accelerate(int speed, string drivingMode): режим — {drivingMode.Trim()}.");
            Accelerate(speed);
        }

        public void Brake(int speed)
        {
            if (speed <= 0 || speed > 350)
                throw new ArgumentOutOfRangeException(nameof(speed),
                    "Гальмування має бути від 1 до 350 км/год.");

            CurrentSpeed = CurrentSpeed - speed;
            Console.WriteLine(
                $"Автомобіль {Name} загальмував. Поточна швидкість: {CurrentSpeed} км/год.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Назва: {Name}");
            Console.WriteLine($"Марка: {Brand}");
            Console.WriteLine($"Рік випуску: {Year}");
            Console.WriteLine($"Вік автомобіля: {Age} р.");
            Console.WriteLine($"Об'єм двигуна: {EngineVolume:F1} л");
            Console.WriteLine($"Потужність: {Horsepower} к.с.");
            Console.WriteLine($"Пробіг: {Mileage:F1} км");
            Console.WriteLine($"Тип палива: {Fuel}");
            Console.WriteLine($"Дата виробництва: {ProductionDate:dd.MM.yyyy}");
            Console.WriteLine($"Колір: {Color}");
            Console.WriteLine($"Страхування: {(IsInsured ? "Так" : "Ні")}");
            Console.WriteLine($"Поточна швидкість: {CurrentSpeed} км/год");
            Console.WriteLine($"Двигун: {(IsEngineRunning ? "Працює" : "Вимкнений")}");
            Console.WriteLine("-----------------------------------");
        }

        // Приватні допоміжні методи приховують деталі реалізації.
        private static string ValidateText(string? value, string propertyName, int min, int max)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{propertyName}: значення не може бути порожнім.");

            string result = value.Trim();
            if (result.Length < min || result.Length > max)
                throw new ArgumentException(
                    $"{propertyName}: довжина має бути від {min} до {max} символів.");

            if (!Regex.IsMatch(result, @"^[\p{L}\p{N}\s\-]+$"))
                throw new ArgumentException(
                    $"{propertyName}: дозволені лише літери, цифри, пробіл і дефіс.");

            return result;
        }

        private static int ClampSpeed(int speed)
        {
            return Math.Clamp(speed, 0, 350);
        }

        private void EnsureEngineRunning()
        {
            if (!IsEngineRunning)
                throw new InvalidOperationException("Спочатку потрібно запустити двигун!");
        }
    }
}
