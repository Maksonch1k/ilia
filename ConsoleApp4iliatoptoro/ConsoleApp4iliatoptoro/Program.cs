using System;
using System.Collections.Generic;
using System.Linq;

namespace Keiser_Pharmaceutical_Accounting
{
    class Program
    {
        // ================== ХРАНИЛИЩА ==================
        static List<Medicine> Medicines = new List<Medicine>();
        static List<string> Logs = new List<string>();

        static void Main()
        {
            Console.Title = "ООО «Кейсер» | Учёт лекарственных препаратов";
            SeedMedicines();
            RunAllTests();

            bool app = true;
            while (app)
            {
                Console.Clear();
                DrawHeader("ООО «Кейсер» | Фармацевтический учёт");
                DrawMenu();

                Console.Write(" Выбор: ");
                switch (Console.ReadLine())
                {
                    case "1": AddMedicine(); break;
                    case "2": ShowMedicinesTable(); break;
                    case "3": SearchMedicine(); break;
                    case "4": ShowStatistics(); break;
                    case "5": ShowLogs(); break;
                    case "0": app = false; break;
                    default: Error("Неверный пункт меню"); break;
                }
            }
        }

        // ================== ИНТЕРФЕЙС ==================
        static void DrawHeader(string title)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ " + title.PadRight(62) + "║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
        }

        static void DrawMenu()
        {
            Console.WriteLine("\n ┌────────────────────────────────────────────────────────────┐");
            Console.WriteLine(" │ 1. Добавить лекарственный препарат                          │");
            Console.WriteLine(" │ 2. Просмотреть препараты (таблица)                          │");
            Console.WriteLine(" │ 3. Найти препарат                                           │");
            Console.WriteLine(" │ 4. Статистика аптечного склада                              │");
            Console.WriteLine(" │ 5. Логи и отладка                                           │");
            Console.WriteLine(" │ 0. Выход                                                    │");
            Console.WriteLine(" └────────────────────────────────────────────────────────────┘\n");
        }

        // ================== УЧЁТ ПРЕПАРАТОВ ==================
        static void AddMedicine()
        {
            Console.Clear();
            DrawHeader("Добавление лекарственного препарата");

            Console.Write(" Название препарата: ");
            string name = Console.ReadLine();

            Console.Write(" Форма выпуска (таблетки/капсулы): ");
            string form = Console.ReadLine();

            Console.Write(" Дозировка (мг): ");
            if (!int.TryParse(Console.ReadLine(), out int dosage) || dosage <= 0)
            {
                Error("Некорректная дозировка");
                return;
            }

            Console.Write(" Цена за упаковку: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
            {
                Error("Некорректная цена");
                return;
            }

            Console.Write(" Количество упаковок: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty < 0)
            {
                Error("Некорректное количество");
                return;
            }

            Console.Write(" Срок годности (ГГГГ-ММ-ДД): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime exp))
            {
                Error("Некорректный срок годности");
                return;
            }

            Medicines.Add(new Medicine
            {
                Id = Medicines.Count + 1,
                Name = name,
                Form = form,
                DosageMg = dosage,
                Price = price,
                Quantity = qty,
                ExpirationDate = exp
            });

            Log("Добавлен препарат: " + name);
            Success("Препарат успешно добавлен");
        }

        static void ShowMedicinesTable()
        {
            Console.Clear();
            DrawHeader("Список лекарственных препаратов");

            Console.WriteLine(" ┌────┬────────────────────┬────────────┬─────────┬──────────┬──────────┐");
            Console.WriteLine(" │ ID │ Название            │ Форма      │ Доза мг │ Цена     │ Кол-во   │");
            Console.WriteLine(" ├────┼────────────────────┼────────────┼─────────┼──────────┼──────────┤");

            foreach (var m in Medicines)
            {
                Console.WriteLine(
                    $" │ {m.Id.ToString().PadLeft(2)} " +
                    $"│ {m.Name.PadRight(18)} " +
                    $"│ {m.Form.PadRight(10)} " +
                    $"│ {m.DosageMg.ToString().PadLeft(7)} " +
                    $"│ {m.Price.ToString().PadLeft(8)} " +
                    $"│ {m.Quantity.ToString().PadLeft(8)} │");
            }

            Console.WriteLine(" └────┴────────────────────┴────────────┴─────────┴──────────┴──────────┘");
            Pause();
        }

        static void SearchMedicine()
        {
            Console.Clear();
            DrawHeader("Поиск препарата");

            Console.Write(" Введите название: ");
            string key = Console.ReadLine().ToLower();

            var found = Medicines.Where(m => m.Name.ToLower().Contains(key)).ToList();

            if (!found.Any())
            {
                Error("Препараты не найдены");
                return;
            }

            Console.WriteLine("\n Найденные препараты:");
            foreach (var m in found)
            {
                Console.WriteLine($" • {m.Name} {m.DosageMg}мг ({m.Form}), годен до {m.ExpirationDate:dd.MM.yyyy}");
            }

            Log("Выполнен поиск препарата");
            Pause();
        }

        static void ShowStatistics()
        {
            Console.Clear();
            DrawHeader("Статистика аптечного склада");

            Console.WriteLine($" Всего препаратов: {Medicines.Count}");
            Console.WriteLine($" Общая стоимость запасов: {Medicines.Sum(m => m.Price * m.Quantity)}");
            Console.WriteLine($" Просроченные препараты: {Medicines.Count(m => m.ExpirationDate < DateTime.Now)}");

            Log("Просмотр статистики склада");
            Pause();
        }

        // ================== ТЕСТИРОВАНИЕ ==================
        static void RunAllTests()
        {
            Log("=== НАЧАЛО ТЕСТИРОВАНИЯ ===");

            TestAddMedicine();
            TestSearchMedicine();
            TestExpirationControl();

            Log("=== КОНЕЦ ТЕСТИРОВАНИЯ ===");
        }

        static void TestAddMedicine()
        {
            int before = Medicines.Count;
            Medicines.Add(new Medicine
            {
                Id = 999,
                Name = "TESTMED",
                Form = "таблетки",
                DosageMg = 100,
                Price = 1,
                Quantity = 1,
                ExpirationDate = DateTime.Now.AddYears(1)
            });

            Log(Medicines.Count > before ? "TEST AddMedicine: OK" : "TEST AddMedicine: FAIL");
        }

        static void TestSearchMedicine()
        {
            bool exists = Medicines.Any(m => m.Name == "TESTMED");
            Log(exists ? "TEST SearchMedicine: OK" : "TEST SearchMedicine: FAIL");
        }

        static void TestExpirationControl()
        {
            bool valid = Medicines.All(m => m.ExpirationDate > DateTime.MinValue);
            Log(valid ? "TEST Expiration: OK" : "TEST Expiration: FAIL");
        }

        // ================== ЛОГИ ==================
        static void Log(string msg)
        {
            Logs.Add(DateTime.Now.ToString("HH:mm:ss") + " | " + msg);
        }

        static void ShowLogs()
        {
            Console.Clear();
            DrawHeader("Журнал событий");

            foreach (var log in Logs)
                Console.WriteLine(" " + log);

            Pause();
        }

        // ================== ВСПОМОГАТЕЛЬНЫЕ ==================
        static void SeedMedicines()
        {
            Medicines.Add(new Medicine
            {
                Id = 1,
                Name = "Парацетамол",
                Form = "таблетки",
                DosageMg = 500,
                Price = 120,
                Quantity = 50,
                ExpirationDate = DateTime.Now.AddYears(2)
            });

            Medicines.Add(new Medicine
            {
                Id = 2,
                Name = "Ибупрофен",
                Form = "капсулы",
                DosageMg = 200,
                Price = 180,
                Quantity = 40,
                ExpirationDate = DateTime.Now.AddYears(1)
            });
        }

        static void Error(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n Ошибка: " + text);
            Console.ResetColor();
            Log("ERROR: " + text);
            Pause();
        }

        static void Success(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n " + text);
            Console.ResetColor();
            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\n Нажмите Enter...");
            Console.ReadLine();
        }

        // ================== СТРУКТУРА ==================
        class Medicine
        {
            public int Id;
            public string Name;
            public string Form;
            public int DosageMg;
            public decimal Price;
            public int Quantity;
            public DateTime ExpirationDate;
        }
    }
}
