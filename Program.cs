using System;
using System.Collections.Generic;
using System.Linq;

namespace PolygonProject
{
    /// <summary>
    /// Структура точки на плоскости
    /// </summary>
    public struct Point
    {
        public double X { get; }
        public double Y { get; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X:F2}; {Y:F2})";
    }

    /// <summary>
    /// Класс многоугольника
    /// </summary>
    public class Polygon : IComparable<Polygon>
    {
        private List<Point> _vertices;
        private double? _cachedArea;

        public Polygon(Point[] vertices)
        {
            // ИСПРАВЛЕНО: убрал nameof для совместимости
            if (vertices == null)
                throw new ArgumentNullException("vertices", "Массив вершин не может быть null!");

            if (vertices.Length < 3)
                throw new ArgumentException("Ошибка: многоугольник должен содержать минимум 3 вершины!");

            _vertices = new List<Point>(vertices);
            _cachedArea = null;
        }

        public IReadOnlyList<Point> Vertices => _vertices;

        /// <summary>
        /// Вычисление площади (формула Гаусса)
        /// </summary>
        public double GetArea()
        {
            if (_cachedArea.HasValue)
                return _cachedArea.Value;

            int n = _vertices.Count;
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                var p1 = _vertices[i];
                var p2 = _vertices[(i + 1) % n];
                sum += p1.X * p2.Y - p2.X * p1.Y;
            }
            _cachedArea = Math.Abs(sum) / 2.0;
            return _cachedArea.Value;
        }

        /// <summary>
        /// Проверка выпуклости
        /// </summary>
        public bool IsConvex()
        {
            int n = _vertices.Count;
            if (n < 3) return false;

            bool? prevSign = null;
            for (int i = 0; i < n; i++)
            {
                var a = _vertices[i];
                var b = _vertices[(i + 1) % n];
                var c = _vertices[(i + 2) % n];

                double cross = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
                if (Math.Abs(cross) < 1e-9) continue;

                bool currentSign = cross > 0;
                if (prevSign.HasValue && currentSign != prevSign.Value)
                    return false;
                prevSign = currentSign;
            }
            return true;
        }

        /// <summary>
        /// Проверка принадлежности точки (лучевой метод)
        /// </summary>
        public bool ContainsPoint(Point p)
        {
            int n = _vertices.Count;
            bool inside = false;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                var vi = _vertices[i];
                var vj = _vertices[j];

                bool intersect = ((vi.Y > p.Y) != (vj.Y > p.Y)) &&
                    (p.X < (vj.X - vi.X) * (p.Y - vi.Y) / (vj.Y - vi.Y) + vi.X);
                if (intersect)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>
        /// Вывод вершин многоугольника
        /// </summary>
        public void PrintVertices()
        {
            Console.WriteLine("\nВершины многоугольника:");
            for (int i = 0; i < _vertices.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {_vertices[i]}");
            }
        }

        // Переопределение операторов сравнения по площади
        public static bool operator >(Polygon a, Polygon b) => a.GetArea() > b.GetArea();
        public static bool operator <(Polygon a, Polygon b) => a.GetArea() < b.GetArea();
        public static bool operator >=(Polygon a, Polygon b) => a.GetArea() >= b.GetArea();
        public static bool operator <=(Polygon a, Polygon b) => a.GetArea() <= b.GetArea();
        public static bool operator ==(Polygon a, Polygon b) => Equals(a, b);
        public static bool operator !=(Polygon a, Polygon b) => !Equals(a, b);

        public override bool Equals(object obj)
        {
            if (obj is Polygon other)
                return Math.Abs(GetArea() - other.GetArea()) < 1e-9;
            return false;
        }

        public override int GetHashCode() => GetArea().GetHashCode();
        public int CompareTo(Polygon other) => GetArea().CompareTo(other?.GetArea() ?? 0);
    }

    /// <summary>
    /// Главная программа с меню ввода
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Многоугольник - анализ и ревьюирование";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("     Программа для работы с многоугольниками");
            Console.WriteLine("═══════════════════════════════════════════════════════════\n");
            Console.ResetColor();

            while (true)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateAndAnalyzePolygon();
                        break;
                    case "2":
                        CompareTwoPolygons();
                        break;
                    case "3":
                        TestDefaultPolygons();
                        break;
                    case "4":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nДо свидания! Нажмите любую клавишу для выхода...");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nНеверный выбор! Попробуйте снова.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n┌─────────────────────────────────────────────────────┐");
            Console.WriteLine("│                    ГЛАВНОЕ МЕНЮ                       │");
            Console.WriteLine("├─────────────────────────────────────────────────────┤");
            Console.WriteLine("│  1. Создать многоугольник и проанализировать        │");
            Console.WriteLine("│  2. Сравнить два многоугольника по площади          │");
            Console.WriteLine("│  3. Тестовые примеры (треугольник и квадрат)        │");
            Console.WriteLine("│  4. Выход                                           │");
            Console.WriteLine("└─────────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.Write("\nВыберите пункт (1-4): ");
        }

        static void CreateAndAnalyzePolygon()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== СОЗДАНИЕ МНОГОУГОЛЬНИКА ===\n");
            Console.ResetColor();

            int vertexCount = 0;
            while (vertexCount < 3)
            {
                Console.Write("Введите количество вершин (минимум 3): ");
                if (int.TryParse(Console.ReadLine(), out vertexCount) && vertexCount >= 3)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка! Введите число >= 3");
                Console.ResetColor();
            }

            Point[] vertices = new Point[vertexCount];

            for (int i = 0; i < vertexCount; i++)
            {
                Console.WriteLine($"\n--- Вершина {i + 1} ---");
                double x = ReadCoordinate("X");
                double y = ReadCoordinate("Y");
                vertices[i] = new Point(x, y);
            }

            Polygon polygon;
            try
            {
                polygon = new Polygon(vertices);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Многоугольник успешно создан!");
                Console.ResetColor();

                polygon.PrintVertices();
                Console.WriteLine($"\nПлощадь многоугольника: {polygon.GetArea():F2}");
                Console.WriteLine($"Многоугольник выпуклый: {(polygon.IsConvex() ? "Да" : "Нет")}");

                Console.Write("\nХотите проверить принадлежность точки? (д/н): ");
                if (Console.ReadLine()?.ToLower() == "д")
                {
                    Console.WriteLine("\nВведите координаты точки для проверки:");
                    double testX = ReadCoordinate("X");
                    double testY = ReadCoordinate("Y");
                    Point testPoint = new Point(testX, testY);

                    bool contains = polygon.ContainsPoint(testPoint);
                    Console.ForegroundColor = contains ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.WriteLine($"\nТочка {testPoint} {(contains ? "ВНУТРИ" : "ВНЕ")} многоугольника");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ResetColor();
            Console.ReadKey();
        }

        static double ReadCoordinate(string coordName)
        {
            double value;
            while (true)
            {
                Console.Write($"Введите {coordName}: ");
                if (double.TryParse(Console.ReadLine(), out value))
                    return value;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка! Введите число (например: 5,5 или 3.14)");
                Console.ResetColor();
            }
        }

        static void CompareTwoPolygons()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== СРАВНЕНИЕ ДВУХ МНОГОУГОЛЬНИКОВ ===\n");
            Console.ResetColor();

            Console.WriteLine("СОЗДАНИЕ ПЕРВОГО МНОГОУГОЛЬНИКА:");
            Polygon polygon1 = CreateSimplePolygon(1);

            if (polygon1 == null) return;

            Console.WriteLine("\nСОЗДАНИЕ ВТОРОГО МНОГОУГОЛЬНИКА:");
            Polygon polygon2 = CreateSimplePolygon(2);

            if (polygon2 == null) return;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== РЕЗУЛЬТАТЫ СРАВНЕНИЯ ===\n");
            Console.ResetColor();

            Console.WriteLine($"Площадь многоугольника №1: {polygon1.GetArea():F2}");
            Console.WriteLine($"Площадь многоугольника №2: {polygon2.GetArea():F2}");
            Console.WriteLine();

            if (polygon1 > polygon2)
                Console.WriteLine("Результат: Многоугольник №1 БОЛЬШЕ №2 по площади");
            else if (polygon1 < polygon2)
                Console.WriteLine("Результат: Многоугольник №1 МЕНЬШЕ №2 по площади");
            else
                Console.WriteLine("Результат: Многоугольники РАВНЫ по площади");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ResetColor();
            Console.ReadKey();
        }

        static Polygon CreateSimplePolygon(int number)
        {
            Console.Write($"\nВыберите тип многоугольника №{number} (1 - треугольник, 2 - квадрат, 3 - ввести вручную): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var triangle = new Polygon(new[]
                    {
                        new Point(0, 0),
                        new Point(3, 0),
                        new Point(0, 4)
                    });
                    Console.WriteLine($"\n✓ Создан треугольник с вершинами: (0,0), (3,0), (0,4)");
                    Console.WriteLine($"  Площадь: {triangle.GetArea():F2}");
                    return triangle;

                case "2":
                    var square = new Polygon(new[]
                    {
                        new Point(0, 0),
                        new Point(3, 0),
                        new Point(3, 3),
                        new Point(0, 3)
                    });
                    Console.WriteLine($"\n✓ Создан квадрат с вершинами: (0,0), (3,0), (3,3), (0,3)");
                    Console.WriteLine($"  Площадь: {square.GetArea():F2}");
                    return square;

                case "3":
                    return CreateAndAnalyzePolygonSimple();

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Неверный выбор!");
                    Console.ResetColor();
                    return null;
            }
        }

        static Polygon CreateAndAnalyzePolygonSimple()
        {
            int vertexCount = 0;
            while (vertexCount < 3)
            {
                Console.Write("\nВведите количество вершин (минимум 3): ");
                if (int.TryParse(Console.ReadLine(), out vertexCount) && vertexCount >= 3)
                    break;
                Console.WriteLine("Ошибка! Введите число >= 3");
            }

            Point[] vertices = new Point[vertexCount];
            for (int i = 0; i < vertexCount; i++)
            {
                Console.WriteLine($"\nВершина {i + 1}:");
                double x = ReadCoordinate("X");
                double y = ReadCoordinate("Y");
                vertices[i] = new Point(x, y);
            }

            return new Polygon(vertices);
        }

        static void TestDefaultPolygons()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== ТЕСТОВЫЕ ПРИМЕРЫ ===\n");
            Console.ResetColor();

            var triangle = new Polygon(new[]
            {
                new Point(0, 0),
                new Point(4, 0),
                new Point(0, 3)
            });

            var square = new Polygon(new[]
            {
                new Point(0, 0),
                new Point(3, 0),
                new Point(3, 3),
                new Point(0, 3)
            });

            var pentagon = new Polygon(new[]
            {
                new Point(0, 0),
                new Point(2, 0),
                new Point(3, 1),
                new Point(1, 3),
                new Point(-1, 1)
            });

            Console.WriteLine("ТРЕУГОЛЬНИК:");
            triangle.PrintVertices();
            Console.WriteLine($"Площадь: {triangle.GetArea():F2}");
            Console.WriteLine($"Выпуклый: {(triangle.IsConvex() ? "Да" : "Нет")}");
            Console.WriteLine($"Точка (1,1) внутри: {(triangle.ContainsPoint(new Point(1, 1)) ? "Да" : "Нет")}");

            Console.WriteLine("\nКВАДРАТ:");
            square.PrintVertices();
            Console.WriteLine($"Площадь: {square.GetArea():F2}");
            Console.WriteLine($"Выпуклый: {(square.IsConvex() ? "Да" : "Нет")}");
            Console.WriteLine($"Точка (1,1) внутри: {(square.ContainsPoint(new Point(1, 1)) ? "Да" : "Нет")}");

            Console.WriteLine("\nПЯТИУГОЛЬНИК:");
            pentagon.PrintVertices();
            Console.WriteLine($"Площадь: {pentagon.GetArea():F2}");
            Console.WriteLine($"Выпуклый: {(pentagon.IsConvex() ? "Да" : "Нет")}");
            Console.WriteLine($"Точка (1,1) внутри: {(pentagon.ContainsPoint(new Point(1, 1)) ? "Да" : "Нет")}");

            Console.WriteLine($"\nТреугольник < Квадрата: {(triangle < square ? "Да" : "Нет")}");
            Console.WriteLine($"Треугольник == Пятиугольник: {(triangle == pentagon ? "Да" : "Нет")}");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}