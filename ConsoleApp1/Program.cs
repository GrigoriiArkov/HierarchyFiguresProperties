using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Security.Principal;
using static HierarchyFiguresProperties.Circle;

namespace HierarchyFiguresProperties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //вводим стороны треугольника
            Console.WriteLine("Введи длину стороны А");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введи длину стороны B");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Введи длину стороны C");
            double c = double.Parse(Console.ReadLine());
            double side = a;

            Triangle triangle1 = new Triangle(a, b, c);
            triangle1.CheckTriangle();
            Console.WriteLine($"\nПериметр треугольника = {triangle1.Perimeter}");
            Console.WriteLine($"\nПлощадь треугольника = {triangle1.Square}");
            Console.WriteLine($"\nСтороны треугольника = {triangle1.Sides}");
            triangle1.Rotate();

            Triangle triangle2 = new Triangle(side);
            triangle2.CheckTriangle();
            Console.WriteLine($"\nПериметр равностороннего треугольника = {triangle2.Perimeter}");
            Console.WriteLine($"\nПлощадь равностороннего треугольника = {triangle2.Square}");
            Console.WriteLine($"\nСтороны равностороннего треугольника = {triangle2.Sides}");

            Console.WriteLine(new string('-', 70));

            //вводим радиус окружности
            Console.Write("Введи радиус окружности ");
            double radius = double.Parse(Console.ReadLine());
            Circle circle = new Circle(radius);
            Console.WriteLine($"\nПлощадь окружности = {circle.Square}");
            Console.WriteLine($"\nПериметр окружности = {circle.Perimeter}");
            Console.WriteLine($"\nРадиус окружности = {circle.Radius}");

            Console.WriteLine(new string('-', 70));

            //вводим сторону квадрата
            Console.Write("Введи сторону квадрата ");
            double squareSide = double.Parse(Console.ReadLine());
            Foursquare foursquare = new Foursquare(squareSide);
            Console.WriteLine($"\nПериметр квадрата = {foursquare.Perimeter}");
            Console.WriteLine($"\nПлощадь квадрата = {foursquare.Square}");
            Console.WriteLine($"\nСтороны квадрата = {foursquare.Side}");
            foursquare.Rotate();
        }
    }
    //интерфейс поворота
    public interface IRotatable
    {
        void Rotate();
    }
    //базовый класс для всех наследовательных классов Triangle, Circle, Foursquare
    public abstract class Shape
    {
        public abstract double Perimeter { get; }
        public abstract double Square { get; }
    }
    internal class Triangle : Shape, IRotatable
    {
        private double sideA;
        private double sideB;
        private double sideC;
        public Triangle(double a, double b, double c)
        {
            this.sideA = a;
            this.sideB = b;
            this.sideC = c;
        }
        //Конструктор создания равностороннего треугольника
        public Triangle(double side)
        {
            this.sideA = side;
            this.sideB = side;
            this.sideC = side;
        }
        //свойство Square
        public override double Square
        {
            get
            {
                if (sideA == sideB && sideA == sideC)
                {
                    //если треугольник равносторонний
                    return (Math.Sqrt(3) / 4 * sideA * sideA);
                }
                else
                {
                    //если треугольник не равносторонний
                    //считаем по формуле Герона
                    double semiPerimeter = (sideA + sideB + sideC) / 2;
                    return Math.Sqrt(semiPerimeter * (semiPerimeter - sideA) * (semiPerimeter - sideB) * (semiPerimeter - sideC));
                }
            }
        }
        //cвойство Perimeter
        public override double Perimeter
        {
            get
            {
                return sideA + sideB + sideC;
            }
        }
        //Свойство Sides
        public string Sides
        {
            get
            {
                return $"\n a={sideA}, b={sideB}, c={sideC}";
            }
        }
        //проверка существования треугольника
        private bool RealTriangle(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
                return false;
            return a + b > c && a + c > b && b + c > a;
        }
        public void CheckTriangle()
        {
            if (sideA + sideB > sideC && sideA + sideC > sideB && sideB + sideC > sideA)
            {
                Console.WriteLine($"\nТреугольник со сторонами {sideA}, {sideB}, {sideC} существует");
            }
            else
            {
                Console.WriteLine($"\nТреугольник со сторонами {sideA}, {sideB}, {sideC} не существует");
            }
        }
        //поворот треугольника
        public void Rotate()
        {
            Console.WriteLine($"Треугольник со сторонами {sideA}, {sideB}, {sideC} повернут на 90 градусов");
        }
    }
    public class Circle : Shape
    {
        private readonly double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }
        //свойство Perimeter для окружности
        public override double Perimeter
        {
            get
            {
                return 2 * Math.PI * radius;
            }
        }
        //свойство Square для окружности
        public override double Square
        {
            get
            {
                return Math.PI * radius * radius;
            }
        }
        //свойство Radius
        public double Radius
        {
            get
            {
                return radius;
            }
        }
    }
    public class Foursquare : Shape, IRotatable
    {
        private double side;
        public Foursquare(double side)
        {
            this.side = side;
        }
        //свойство Perimeter для квадрата
        public override double Perimeter
        {
            get
            {
                return 4 * side;
            }
        }
        //свойство Perimeter для квадрата
        public override double Square
        {
            get
            {
                return side * side;
            }
        }
        //поворот квадрата
        public void Rotate()
        {
            Console.WriteLine($"\nКвадрат со стороной {side} повернут на 90 градусов");
        }
        //свойство Side
        public double Side
        {
            get
            {
                return side;
            }
        }
    }
}