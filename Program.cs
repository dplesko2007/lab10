using System.Buffers;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace lab10
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //var monster = new
            //{
            //    Name = "Dragon",
            //    Level = 500,
            //    HP = 30000,
            //    Damage = 15000,
            //    IsBoss = true,
            //};
            //Console.WriteLine(monster.Name);
            //var product = new[]
            //{
            //    new{name="Milk",Price=59.99,Category="products"},
            //    new{name="Laptop",Price=111999.99,Category="Tech"},
            //    new{name="Teeth Brush",Price=119.99,Category="hygiene"}
            //};
            //Console.WriteLine("Product list:");
            //foreach (var p  in product)
            //{
            //    Console.WriteLine(product.name);
            //    Console.WriteLine(product.Price);
            //    Console.WriteLine(product.Category);
            //}
            //    class Person()
            //{
            //    string name { get; set; }

            //    public void SayHello()
            //    {
            //        Console.WriteLine($"Hi, I am {name}");
            //    }
            //}
            //class Student: Person
            //{
            //    public string? university {  get; set; }
            //}
            //}
            //Dog dog = new Dog { Name = "Tuzik" }; 
            //Cat cat = new Cat { Name = "Murzik" };
            //Console.WriteLine(dog.Info);
            //Console.WriteLine(cat.Info);
            //Console.WriteLine(cat.MakeSound);
            //List<ISound> sounds = new List<ISound>()
            //{
            //    new Bird(),
            //    new Phone()
            //};
            //foreach (var sound in sounds)
            //{
            //}
            //int Square(int x)
            //{
            //    return x*x;
            //}
            //Console.WriteLine(Square(5));
            //Func<int, int> square = x => x * x;
            //Console.WriteLine(square(5));
            //Button button = new Button();
            //button.OnClick += () => Console.WriteLine("button's pressed");
            //button.Click();
            //List<int> numbers = new List<int> { 5, 2, 9, 4, 7, 3, 8, 23, 45, 12, 34, 13, 98, 67, 56, 99 };
            //List<int> evenNumbers = new List<int>();
            //foreach (var num  in numbers)
            //{
            //    if (num % 2 == 0)
            //        evenNumbers.Add(num);
            //}
            //List<int> multiplied = new List<int>();
            //foreach (var num in evenNumbers)
            //{
            //    multiplied.Add(num*10);
            //}
            //multiplied.Sort((a,b) => b.CompareTo(a));
            //var result = numbers
            //    .Where(n => n % 2 == 0)
            //    .Select(n => n * 10)
            //    .OrderByDescending(n => n);
            //Console.WriteLine("Result (w/o LINQ): ");
            //foreach (var num in result)
            //{
            //    Console.WriteLine(num);
            //}
            //List<string> names = new List<string> { "Anna", "Ivan", "Maria", "Petr" };
            //};
            //Console.WriteLine("Список товаров");
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product.Name);
            //    Console.WriteLine(product.Category);
            //    Console.WriteLine(product.Price);
            //}

            //Домашнее задание
            //1
            var student = new
            {
                Name = "Дарья",
                Age = 17,
                Group = "ISP-231"
            };
            Console.WriteLine($"Имя: {student.Name}\nВозраст: {student.Age}\nГруппа: {student.Group}");
            var student1 = new[]
            {
                new{Name = "Вика",Age = 18,Group = "ISP-231"},
                new{Name = "Полина",Age = 18,Group = "ISP-231"},
                new{Name = "Данил",Age = 19,Group = "ISP-231"},
                new{Name = "Александр",Age = 17,Group = "ISP-233"},
                new{Name = "Софья",Age = 19,Group = "ISP-232"},
            };
            Console.WriteLine("| Имя         | Возраст | Группа   |");
            foreach (var i in student1)
            {
                Console.WriteLine($"| {i.Name,-10} | {i.Age,5}    | {i.Group,8} |");
            }
            //2
            Console.WriteLine();
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            List<int> numb2 = numbers.FindAll(n => n % 2 == 0);
            List<int> numb3 = numbers.FindAll(n => n % 3 == 0);
            Console.WriteLine("Чётные числа");
            foreach (int i in numb2) { Console.Write($"{i} "); }
            Console.WriteLine();
            Console.WriteLine("Числа кратные 3");
            foreach (int i in numb3) { Console.Write($"{i} "); }
            Console.WriteLine();
            //3
            List<IPrintable> printables = new List<IPrintable>
            {
                new Book("Преступление и наказание",1879),
                new Magazine("Мурзилка",2000)
            };
            foreach (var i in printables)
            {
                i.PrintInfo();
            }
            //4
            Console.WriteLine();
            string[] city = new string[]
            {
                "Казань",
                "Кострома",
                "Волжский",
                "Псков",
                "Саратов"
            };
            var k = city.Where(n => n.StartsWith("К"));
            Console.WriteLine("Города на букву К");
            foreach (var i in k)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            Console.WriteLine();
            var length = city.OrderBy(n => n.Length);
            Console.WriteLine("Города отсортированные по длине");
            foreach (var i in length)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            Console.WriteLine();
            var c6 = city.Where(n => n.Length > 6);
            Console.WriteLine("Города длиной больше 6");
            foreach (var i in c6)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            //5
            Console.WriteLine("Ждём данные...");
            int number = await GetDataAsync();
            Console.WriteLine("Данные получены!");
            Console.WriteLine($"Число: {number}");
            //6
            Console.WriteLine();
            List<IPerson> hum = new List<IPerson>
            {

                new Student("Дарья",18,"ИСП-231"),
                new Student("Полина", 16, "ИСП-231"),
                new Student("Дмитрий", 24, "ИСП-231"),
                new Teacher("Петр Александрович",54, "Физика"),
                new Teacher("Александр Алексеевич",70, "Французский язык"),
                new Teacher("Николай Петрович", 40, "Химия")
            };
            var s20 = hum
                .OfType<Student>()
                .Where(n => n.Age > 20)
                .ToList();
            Console.WriteLine("Студенты старше 20 лет");
            foreach (var i in s20)
            {
                i.GetDescription();
                Console.WriteLine();
            }
            var teachkaf = hum
                .OfType<Teacher>()
                .Where(n => n.Faculty == "Английский язык")
                .ToList();
            Console.WriteLine("Преподаватели с кафедры английского языка");
            foreach (var i in teachkaf)
            {
                i.GetDescription();
                Console.WriteLine();
            }
            var new1 = await LoadStudentsAsync();
            var res = new1
                .OrderBy(n => n.Name)
                .ToList();
            Console.WriteLine("Новые студенты (алфавиту)");
            foreach (var i in res)
            {
                i.GetDescription();
            }

        }
        public static async Task<int> GetDataAsync()
        {
            await Task.Delay(2000);
            return 24;
        }
        public static async Task<List<Student>> LoadStudentsAsync()
        {
            Console.WriteLine("Загрузка...");
            await Task.Delay(1300);
            return new List<Student>
            {
                new Student("Саша", 17, "ИСП-231"),
                new Student("Маша", 16, "ИСП-231"),
                new Student("Паша", 18, "ИСП-231")
            };

        }
        //public class Button
        //{
        //    public event Action OnClick;
        //    public void Click()
        //    {
        //        OnClick()?.Invoke();
        //    }
        //}
        //class Person
        //{
        //    public string Name { get; set; }
        //    public void SayHello()
        //    {
        //        Console.WriteLine($"Привет меня зовут {Name}");
        //    }
        //}

        //class Student:Person
        //{
        //    public string? University {  get; set; }
        //}
    }
}
