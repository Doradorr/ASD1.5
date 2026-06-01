using System;

namespace Lab15
{
    
    class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Group { get; set; }
        public string Gender { get; set; } // "Ж" або "Ч"
        public double AverageScore { get; set; }

        public Student(string lastName, string firstName, string group, string gender, double averageScore)
        {
            LastName = lastName;
            FirstName = firstName;
            Group = group;
            Gender = gender;
            AverageScore = averageScore;
        }

  
        public override string ToString()
        {
            return string.Format("| {0,-12} | {1,-10} | {2,-7} | {3,-5} | {4,-12:F2} |",
                LastName, FirstName, Group, Gender, AverageScore);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            
            Student[] students = new Student[20]
            {
                new Student("Іваненко", "Анна", "КВ-11", "Ж", 4.8),
                new Student("Петренко", "Ольга", "КВ-11", "Ж", 4.2),
                new Student("Сидоренко", "Дмитро", "КВ-11", "Ч", 3.9),
                new Student("Марченко", "Марія", "КВ-11", "Ж", 4.6),
                new Student("Коваленко", "Іван", "КВ-12", "Ч", 4.5),
                new Student("Мельник", "Тетяна", "КВ-12", "Ж", 4.7),
                new Student("Шевченко", "Олена", "КВ-12", "Ж", 3.8),
                new Student("Бойко", "Андрій", "КВ-12", "Ч", 4.1),
                new Student("Кравченко", "Світлана", "КВ-13", "Ж", 4.9),
                new Student("Савченко", "Сергій", "КВ-13", "Ч", 3.5),
                new Student("Козак", "Юлія", "КВ-13", "Ж", 4.3),
                new Student("Антоненко", "Артем", "КВ-13", "Ч", 4.0),
                new Student("Ткаченко", "Катерина", "КВ-14", "Ж", 4.75),
                new Student("Волошин", "Микола", "КВ-14", "Ч", 4.2),
                new Student("Гончар", "Анастасія", "КВ-14", "Ж", 3.6),
                new Student("Поліщук", "Наталія", "КВ-14", "Ж", 4.9),
                new Student("Олійник", "Віталій", "КВ-15", "Ч", 4.6),
                new Student("Руденко", "Дарина", "КВ-15", "Ж", 4.4),
                new Student("Кузьменко", "Олександр", "КВ-15", "Ч", 3.7),
                new Student("Клименко", "Ірина", "КВ-15", "Ж", 4.85)
            };

           
            PrintTable(students, "ПОЧАТКОВИЙ СПИСОК СТУДЕНТІВ (УПОРЯДКОВАНИЙ ЗА НОМЕРОМ ГРУПИ):");

           
            Console.WriteLine("\nВиконуємо послідовний пошук за критерієм: Стать = 'Ж' та Середній бал > 4.5");

            int resultCount = CountExcellentFemaleStudents(students);

            Console.WriteLine($"\nКількість знайдених студенток: {resultCount}");

            Console.ReadLine();
        }

       
        static int CountExcellentFemaleStudents(Student[] arr)
        {
            int count = 0;
            bool isFirstFound = true;

            for (int i = 0; i < arr.Length; i++)
            {
                
                if (arr[i].Gender == "Ж" && arr[i].AverageScore > 4.5)
                {
                    if (isFirstFound)
                    {
                        Console.WriteLine("\nСПИСОК ЗНАЙДЕНИХ СТУДЕНТОК:");
                        Console.WriteLine("+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 9) + "+" + new string('-', 7) + "+" + new string('-', 14) + "+");
                        string.Format("| {0,-12} | {1,-10} | {2,-7} | {3,-5} | {4,-12} |\n", "Прізвище", "Ім'я", "Група", "Стать", "Сер. бал");
                        Console.WriteLine("+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 9) + "+" + new string('-', 7) + "+" + new string('-', 14) + "+");
                        isFirstFound = false;
                    }

                    
                    Console.WriteLine(arr[i]);

                    
                    count++;
                }
            }

            if (!isFirstFound)
            {
                Console.WriteLine("+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 9) + "+" + new string('-', 7) + "+" + new string('-', 14) + "+");
            }
            else
            {
                Console.WriteLine("Студенток, які задовольняють критеріям, не знайдено.");
            }

            return count;
        }

       
        static void PrintTable(Student[] arr, string title)
        {
            Console.WriteLine("\n" + title);
            Console.WriteLine("+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 9) + "+" + new string('-', 7) + "+" + new string('-', 14) + "+");
            string.Format("| {0,-12} | {1,-10} | {2,-7} | {3,-5} | {4,-12} |\n", "Прізвище", "Ім'я", "Група", "Стать", "Сер. бал");
            Console.WriteLine("+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 9) + "+" + new string('-', 7) + "+" + new string('-', 14) + "+");

            foreach (var student in arr)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine("+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 9) + "+" + new string('-', 7) + "+" + new string('-', 14) + "+");
        }
    }
}