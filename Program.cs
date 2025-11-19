namespace Geometry
{
    /// <summary>
    /// Интерфейс IShape.
    /// Полиморфизм через интерфейсы
    /// </summary>
    public interface IShape
    {
        /// <summary>
        /// Возвращает площадь фигуры
        /// </summary>
        public double GetArea();

        /// <summary>
        /// Рисует фигуру в терминале
        /// </summary>
        public void Draw();
    }

    /// <summary>
    /// Класс фигуры "прямоугльник"
    /// </summary>
    public class Rectangle : IShape
    {
        public double GetArea()
        {
            return 2f;
        }

        public void Draw()
        {
            // Рисуем прямугольник выводами в терминале
            Console.WriteLine("Фигура: прямоугольник");
            Console.WriteLine("**********");
            Console.WriteLine("*        *");
            Console.WriteLine("*        *");
            Console.WriteLine("*        *");
            Console.WriteLine("*        *");
            Console.WriteLine("**********");
        }
    }

    /// <summary>
    /// Класс фигуры "круг"
    /// </summary>
    public class Circle : IShape
    {
        public double GetArea()
        {
            return 2f;
        }

        public void Draw()
        {
            // Рисуем круг выводами в терминале
            Console.WriteLine("Фигура: круг");
            Console.WriteLine("   ***   ");
            Console.WriteLine(" *     * ");
            Console.WriteLine(" *     * ");
            Console.WriteLine("   ***   ");
        }
    }

    /// <summary>
    /// Класс фигуры "треугольник"
    /// </summary>
    public class Triangle : IShape
    {
        public double GetArea()
        {
            return 2f;
        }

        public void Draw()
        {
            // Рисуем треугольник выводами в терминале
            Console.WriteLine("Фигура: прямоугольник");
            Console.WriteLine("   *   ");
            Console.WriteLine("  ***  ");
            Console.WriteLine(" ***** ");
            Console.WriteLine("*******");
        }
    }


    public class Program
    {
        static void Main()
        {
            // List - это список, а то что в <> это тип данных, которую хранит этот список, язык то строгий :D
            List<IShape> shapes =
            [
                new Rectangle(), // прямоугольник
                new Circle(), // круг
                new Triangle() // треугольник
            ];

            foreach (IShape shape in shapes)
            {
                shape.Draw();
                
                Console.WriteLine($"Площадь фигруы: {shape.GetArea()}");
            }
        }
    }
}