using System;
using System.Collections.Generic;

namespace Module3Tasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Модуль 3 – Класи та сортування");
                Console.WriteLine("Оберіть завдання (3-6) або 0 для виходу:");
                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "3": Task3(); break;
                    case "4": Task4(); break;
                    case "5": Task5(); break;
                    case "6": Task6(); break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        // ------------------------------------------------------------
        // Завдання 3 – Сортування масиву за вибором користувача
        // ------------------------------------------------------------
        static void Task3()
        {
            Console.Write("Введіть розмір масиву: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Невірний розмір.");
                return;
            }

            int[] array = new int[n];
            Console.WriteLine("Введіть елементи масиву (цілі числа):");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"a[{i}] = ");
                while (!int.TryParse(Console.ReadLine(), out array[i]))
                    Console.Write("Невірне число, спробуйте ще: ");
            }

            Console.Write("Сортувати за зростанням? (так/ні): ");
            string answer = Console.ReadLine().ToLower();
            bool ascending = answer == "так" || answer == "yes" || answer == "y";

            SortArray(array, ascending);

            Console.WriteLine("Відсортований масив:");
            Console.WriteLine(string.Join(" ", array));
        }

        // Метод сортування (бульбашковий алгоритм)
        static void SortArray(int[] arr, bool ascending)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    bool condition = ascending ? arr[j] > arr[j + 1] : arr[j] < arr[j + 1];
                    if (condition)
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        // ------------------------------------------------------------
        // Завдання 4 – Клас "Місто"
        // ------------------------------------------------------------
        static void Task4()
        {
            City city = new City();
            city.Input();
            Console.WriteLine("\nІнформація про місто:");
            city.Display();
        }

        // ------------------------------------------------------------
        // Завдання 5 – Клас "Співробітник"
        // ------------------------------------------------------------
        static void Task5()
        {
            Employee emp = new Employee();
            emp.Input();
            Console.WriteLine("\nІнформація про співробітника:");
            emp.Display();
        }

        // ------------------------------------------------------------
        // Завдання 6 – Клас "Літак"
        // ------------------------------------------------------------
        static void Task6()
        {
            Console.WriteLine("Тестування класу Airplane:");
            // Створення через конструктор за замовчуванням
            Airplane plane1 = new Airplane();
            plane1.Input();
            Console.WriteLine("\nЛітак 1:");
            plane1.Display();

            // Створення через конструктор з параметрами (перевантаження)
            Console.WriteLine("\nСтворення літака через конструктор з параметрами:");
            Airplane plane2 = new Airplane("Boeing 747", "Boeing", 2020, "Passenger");
            plane2.Display();

            // Перевірка перевантажених методів
            Console.WriteLine("\nЗміна даних через перевантажений метод SetData:");
            plane2.SetData("Airbus A380", 2022); // тільки назва і рік
            plane2.Display();

            plane2.SetData("Airbus", "A380", 2023, "Passenger"); // всі параметри
            plane2.Display();
        }
    }

    // ----------------------------------------------------------------
    // Завдання 4 – Клас City
    // ----------------------------------------------------------------
    class City
    {
        private string name;
        private string country;
        private int population;
        private string phoneCode;
        private List<string> districts;

        // Конструктор за замовчуванням
        public City()
        {
            districts = new List<string>();
        }

        // Методи доступу (гетери/сетери)
        public string GetName() { return name; }
        public void SetName(string value) { name = value; }

        public string GetCountry() { return country; }
        public void SetCountry(string value) { country = value; }

        public int GetPopulation() { return population; }
        public void SetPopulation(int value) { population = value; }

        public string GetPhoneCode() { return phoneCode; }
        public void SetPhoneCode(string value) { phoneCode = value; }

        public List<string> GetDistricts() { return districts; }
        public void SetDistricts(List<string> value) { districts = value; }

        // Метод введення даних з консолі
        public void Input()
        {
            Console.Write("Введіть назву міста: ");
            name = Console.ReadLine();

            Console.Write("Введіть назву країни: ");
            country = Console.ReadLine();

            Console.Write("Введіть кількість жителів: ");
            while (!int.TryParse(Console.ReadLine(), out population) || population < 0)
                Console.Write("Невірне число, спробуйте ще: ");

            Console.Write("Введіть телефонний код міста: ");
            phoneCode = Console.ReadLine();

            Console.Write("Введіть назви районів (через кому): ");
            string districtsInput = Console.ReadLine();
            string[] parts = districtsInput.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            districts.Clear();
            foreach (string part in parts)
                districts.Add(part.Trim());
        }

        // Метод виведення даних
        public void Display()
        {
            Console.WriteLine($"Назва: {name}");
            Console.WriteLine($"Країна: {country}");
            Console.WriteLine($"Населення: {population}");
            Console.WriteLine($"Телефонний код: {phoneCode}");
            Console.WriteLine("Райони: " + (districts.Count > 0 ? string.Join(", ", districts) : "не вказано"));
        }
    }

    // ----------------------------------------------------------------
    // Завдання 5 – Клас Employee
    // ----------------------------------------------------------------
    class Employee
    {
        private string fullName;
        private DateTime birthDate;
        private string phone;
        private string email;
        private string position;
        private string responsibilities;

        // Гетери/сетери
        public string GetFullName() { return fullName; }
        public void SetFullName(string value) { fullName = value; }

        public DateTime GetBirthDate() { return birthDate; }
        public void SetBirthDate(DateTime value) { birthDate = value; }

        public string GetPhone() { return phone; }
        public void SetPhone(string value) { phone = value; }

        public string GetEmail() { return email; }
        public void SetEmail(string value) { email = value; }

        public string GetPosition() { return position; }
        public void SetPosition(string value) { position = value; }

        public string GetResponsibilities() { return responsibilities; }
        public void SetResponsibilities(string value) { responsibilities = value; }

        // Метод введення
        public void Input()
        {
            Console.Write("Введіть ПІБ: ");
            fullName = Console.ReadLine();

            Console.Write("Введіть дату народження (у форматі дд.мм.рррр): ");
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out birthDate))
                Console.Write("Невірний формат, спробуйте ще (дд.мм.рррр): ");

            Console.Write("Введіть контактний телефон: ");
            phone = Console.ReadLine();

            Console.Write("Введіть робочий email: ");
            email = Console.ReadLine();

            Console.Write("Введіть посаду: ");
            position = Console.ReadLine();

            Console.Write("Введіть опис службових обов'язків: ");
            responsibilities = Console.ReadLine();
        }

        // Метод виведення
        public void Display()
        {
            Console.WriteLine($"ПІБ: {fullName}");
            Console.WriteLine($"Дата народження: {birthDate:dd.MM.yyyy}");
            Console.WriteLine($"Телефон: {phone}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Посада: {position}");
            Console.WriteLine($"Обов'язки: {responsibilities}");
        }
    }

    // ----------------------------------------------------------------
    // Завдання 6 – Клас Airplane (з перевантаженими методами)
    // ----------------------------------------------------------------
    class Airplane
    {
        private string name;
        private string manufacturer;
        private int year;
        private string type;

        // Конструктори (перевантаження)
        public Airplane()
        {
            name = "Невідомо";
            manufacturer = "Невідомо";
            year = 0;
            type = "Невідомо";
        }

        public Airplane(string name, string manufacturer, int year, string type)
        {
            this.name = name;
            this.manufacturer = manufacturer;
            this.year = year;
            this.type = type;
        }

        // Гетери/сетери
        public string GetName() { return name; }
        public void SetName(string value) { name = value; }

        public string GetManufacturer() { return manufacturer; }
        public void SetManufacturer(string value) { manufacturer = value; }

        public int GetYear() { return year; }
        public void SetYear(int value) { year = value; }

        public string GetType() { return type; }
        public void SetType(string value) { type = value; }

        // Перевантажені методи введення/виведення
        public void Input()
        {
            Console.Write("Введіть назву літака: ");
            name = Console.ReadLine();

            Console.Write("Введіть назву виробника: ");
            manufacturer = Console.ReadLine();

            Console.Write("Введіть рік випуску: ");
            while (!int.TryParse(Console.ReadLine(), out year) || year < 1900)
                Console.Write("Невірний рік, спробуйте ще: ");

            Console.Write("Введіть тип літака: ");
            type = Console.ReadLine();
        }

        public void Display()
        {
            Console.WriteLine($"Назва: {name}");
            Console.WriteLine($"Виробник: {manufacturer}");
            Console.WriteLine($"Рік випуску: {year}");
            Console.WriteLine($"Тип: {type}");
        }

        // Перевантажені методи для зміни даних (демонстрація)
        public void SetData(string name, int year)
        {
            this.name = name;
            this.year = year;
        }

        public void SetData(string manufacturer, string name, int year, string type)
        {
            this.manufacturer = manufacturer;
            this.name = name;
            this.year = year;
            this.type = type;
        }

        // Ще одне перевантаження – виведення з додатковим параметром
        public void Display(bool showFullInfo)
        {
            if (showFullInfo)
            {
                Console.WriteLine($"Літак: {name}, виробник: {manufacturer}, рік: {year}, тип: {type}");
            }
            else
            {
                Console.WriteLine($"Назва: {name}, рік: {year}");
            }
        }
    }
}