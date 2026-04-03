using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Strategy
{
    internal class Program
    {
        static void CreateEmployee(ref List<Employee> employees)
        {
            string fullName = string.Empty;
            bool flag = true;
            while (flag)
            {
                Clear();
                WriteLine("Какого сотрудника желаете добавить?\n" +
                          "1)Менеджер\n" +
                          "2)Научный сотрудник\n" +
                          "3)Инжинер\n" +
                          "4)Я перехотел");
                Write("Ваш ответ: ");
                string choice = ReadLine();
                bool resultChoice = int.TryParse(choice, out int number);
                if (resultChoice)
                {
                    switch (number) 
                    {
                        case 1:
                            {
                                bool isValid = ValidationFullName(ref fullName);
                                if (isValid)
                                {
                                    IBankService bankService = ChoiceBank();
                                    Employee manager = new Manager(fullName, bankService);
                                    employees.Add(manager);
                                    Clear();
                                    WriteLine("Сотрудник добавлен");
                                    flag = false;
                                }

                                break;
                            }
                        case 2:
                            {
                                bool isValid = ValidationFullName(ref fullName);
                                if (isValid)
                                {
                                    IBankService bankService = ChoiceBank();
                                    Employee manager = new Scientist(fullName, bankService);
                                    employees.Add(manager);
                                    Clear();
                                    WriteLine("Сотрудник добавлен");
                                    flag = false;
                                }
                                break;
                            }
                        case 3:
                            {
                                bool isValid = ValidationFullName(ref fullName);
                                if (isValid)
                                {
                                    IBankService bankService = ChoiceBank();
                                    Employee manager = new Engineer(fullName, bankService);
                                    employees.Add(manager);
                                    Clear();
                                    WriteLine("Сотрудник добавлен");
                                    flag = false;
                                }
                                break;
                            }
                        case 4:
                            Clear();
                            flag = false;
                            WriteLine("Хорошо!");
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    WriteLine("Вы ввели не число!");
                    WriteLine("Нажмите любую клавишу, чтобы продолжить");
                    ReadKey();
                    Clear();
                }
                //WriteLine("Нажмите любую клавишу, чтобы продолжить");
                //ReadKey();
                //Clear();

            }
            

            
        }

        static bool ValidationFullName(ref string fullName)
        {
            Clear();
            Write("Введите Фамилию: ");
            string lastName = ReadLine();
            if (lastName.Length < 2)
            {
                WriteLine("Слишком короткая фамилия");
                return false;

            }
            if(lastName.Length > 20) 
            {
                WriteLine("Слишком длинная фамилия");
                return false;
            }

            Clear();
            Write("Введите имя: ");
            string firstName = ReadLine();
            if (firstName.Length < 2) 
            {
                WriteLine("Слишком короткое имя");
                return false;
            }
            if (firstName.Length > 15)
            {
                WriteLine("Слишком длинное имя");
                return false;
            }

            Clear();
            Write("Введите Отчество: ");
            string patronymic = ReadLine();
            if (patronymic.Length < 6)
            {
                WriteLine("Слишком короткое Отчество");
                return false;
            }
            if (patronymic.Length > 15)
            {
                WriteLine("Слишком длинное Отчество");
                return false;
            }
            fullName = lastName+ " " + firstName + " " + patronymic;
            return true;
        }
        public static IBankService ChoiceBank()
        {
            bool flag = true;
            while (true)
            {
                Clear();
                WriteLine("Выбирите банк: \n" +
                      "1)Сбербанк\n" +
                      "2)Газпромбанк");
                Write("Ваш ответ: ");
                string choice = ReadLine();
                bool resultChoice = int.TryParse(choice, out int number);
                if (resultChoice)
                {
                    switch (number)
                    {
                        case 1:
                            return new Sberbank();
                        case 2:
                            return new Gazprombank();
                        default:
                            WriteLine("Нет такой цифры!");
                            break;
                    }

                }
                else
                {
                    WriteLine("Вы ввели не цифру!");
                }
            }
            
            
        }
        static void ChangeTheData(ref List<Employee> employees, int variant)
        {
            Clear();
            int count = employees.Count();
            if (count == 0)
            {
                WriteLine("Добавьте сначала сотрудника!");
                return;
            }

            int maxLengthFullName = employees.Max(e => e.Name.Length);
            bool flag = true;
            while (flag)
            {
                Clear();
                WriteLine("------------Сотрудники--------------");
                string messageEmployees = string.Empty;
                int number = 1;
                foreach (var person in employees)
                {
                    messageEmployees += number++.ToString().PadRight(4) + "-> " + person.Name + "   (Банк: " +
                                        person.BankService.Name + ")" + "\n";
                }
                WriteLine(messageEmployees);
                WriteLine("Выйти на 0");
                Write("Номер сотрудника или выход: ");
                string choice = ReadLine();
                bool resultChoice = int.TryParse(choice, out number);

                if (resultChoice)
                {
                    if (number == 0)
                    {
                        Clear();
                        WriteLine("Так точно)");
                        return;
                    }

                    if (number > 0 && number <= employees.Count)
                    {
                        flag = false;
                        if (variant == 2)
                            ChoiceDataEmployee(ref employees, number - 1);
                        else
                            ChangeBank(ref employees, number - 1);
                    }
                }
                else
                {
                    WriteLine("Вы ввели не число!");
                }
            }
            
        }
        /// <summary>
        /// Проверка типов перед тем как, что либо добавлять.
        /// </summary>
        /// <param name="employees"></param>
        /// <param name="indexEmployee"></param>
        static void ChoiceDataEmployee(ref List<Employee> employees, int indexEmployee)
        {
            bool flag = true;
            while (flag)
            {
                Clear();
                WriteLine($"Выберите, какие данные вы хотите добавить о сотруднике ({employees[indexEmployee]}):\n" +
                     "1)Академическая дисертация\n" +
                     "2)Сертификат по английскому\n" +
                     "3)Передумал");
                Write("Ваш выбор: ");
                string choice = ReadLine();
                bool resultChoice = int.TryParse(choice, out int number);
                if (resultChoice)
                { 
                    switch(number) 
                    { 
                        case 1:
                            {
                                while (true) 
                                { 
                                    Clear();
                                    Write("Введите тему дисертации: "); string dissertationTitle = ReadLine();

                                    Clear();
                                    Write("Область написания данной темы: "); string scienceArea = ReadLine();

                                    Clear();
                                    Write("Год защиты: "); string inputYear = ReadLine();
                                    bool resultYear = int.TryParse(inputYear, out int numberYear);

                                    if (resultYear)
                                    {
                                        employees[indexEmployee] = new AcademicDegree(employees[indexEmployee], dissertationTitle, numberYear, scienceArea);
                                        //flag = false;
                                        Clear();
                                        WriteLine("Данные обновлены");
                                        return;
                                    }
                                    else 
                                    {
                                        WriteLine("Вы ввели не год, только цифры нужно вводить!");
                                        ReadKey();
                                    }

                                }
                            }
                            
                        case 2:
                            {
                                //bool flag = true;
                                while (true)
                                {
                                    Clear();
                                    Write("Введите год получения сертификата: ");
                                    string inputNumber = ReadLine();
                                    bool resultNumber = int.TryParse(inputNumber, out number);
                                    if (resultNumber)
                                    {
                                        employees[indexEmployee] = new IntermediateEnglishSertificate(employees[indexEmployee], number);
                                       // flag = false;
                                        Clear();
                                        WriteLine("Данные обновлены");
                                        return;
                                    }
                                    else
                                    {
                                        WriteLine("Вы ввели не год, только цифры нужно вводить!");
                                    }
                                }

                            }
                        case 3:
                            Clear();
                            WriteLine("Жаль, что вы перехотели(");
                            return;
                        default:
                            WriteLine("Такой цифры нет!");
                            break;
                    }
                }
                else
                {
                    WriteLine("Вы ввели не цифру!");
                }
                WriteLine("Нажмите на любую клавишу");
                ReadKey();
                Clear();
            }

        }
        static void ChangeBank(ref List<Employee> employees, int indexEmployee)
        { 
            //bool flag = true;
            while (true) 
            {
                Clear();
                WriteLine("На какой сервис поменять?\n" +
                          "1)На Сбербанк\n" +
                          "2)На Газпромбанк\n" +
                          "0)Выйти");
                Write("Ваш выбор: "); string inputNumber = ReadLine();

                bool resultInput = int.TryParse(inputNumber, out int number);

                if (resultInput)
                {
                    Clear();
                   
                    switch (number) 
                    { 
                        case 0:
                            WriteLine("Жаль, что вы перехотели(");
                            return;

                        case 1:
                            {
                                var employee = employees[indexEmployee];
                                if (employee.BankService is Sberbank sberbank)
                                    WriteLine("Сотрудник уже использует Сбербанк, выберите другой!");
                                else
                                {
                                    employee.SetBankService(new Sberbank());
                                    WriteLine("Сервис поменян на Сбербанк");
                                    return;
                                }
                                break;
                            }
                        case 2:
                            {
                                var employee = employees[indexEmployee];
                                if (employee.BankService is Gazprombank gazprombank)
                                    WriteLine("Сотрудник уже использует Газпромбанк, выберите другой!");
                                else
                                {
                                    employee.SetBankService(new Gazprombank());
                                    WriteLine("Сервис поменян на Газпромбанк");
                                    return;
                                }
                                break;
                            }

                        default:
                            WriteLine("Такой цифры нет(");
                            break;

                    }
                }
                else
                    WriteLine("Вводите только цифры!");

                WriteLine("Нажмите любую клавишу . . .");
                ReadKey();
            }

        }
        static string PrintEmployees(ref List<Employee> employees)
        {
            Clear();
            if (employees.Count == 0)
                return "Пусто! Сначала добавьте сотрудника в вашу БД.";
            string messageEmployees = "============================ Сотрудники ============================\n";
            foreach (var person in employees)
                messageEmployees += person.GetInfo() + "\n\n";
            return messageEmployees;
        }
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            bool flag = true;
            WriteLine("Добро пожаловать! Создайте свою БД сотрудников!");
            while (flag) 
            {
                WriteLine("1)Добавить сотрудника\n" +
                          "2)Изменить данные о сотруднике\n" +
                          "3)Изменить банк начисления зарплаты\n" +
                          "4)Вывести данные о сотрудниках\n" +
                          "5)Выйти");

                string selectOption = ReadLine();
                bool resultSelectOption = int.TryParse(selectOption, out int number);
                if (resultSelectOption)
                {
                    switch (number)
                    {
                        case 1:
                            CreateEmployee(ref employees);
                            break;
                        case 2:
                            ChangeTheData(ref employees, number);
                            break;
                        case 3:
                            ChangeTheData(ref employees, number);
                            break;
                        case 4:
                            WriteLine(PrintEmployees(ref employees));    //Выводим данные о сотрудниках
                            break;
                        case 5:
                            Clear();
                            flag = false;
                            WriteLine("Хорошего вам дня!)");
                            break;
                        default:
                            Clear();
                            WriteLine($"Такой цифры {number} нет!");
                            break;
                    }
                }
                else
                {
                    Clear();
                    WriteLine("Вы ввели не цифру!");
                }
                WriteLine("Нажмите любую клавишу, чтобы продолжить");
                ReadKey();
                Clear();
                    
            }
        }
    }
   
}
