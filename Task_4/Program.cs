using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
    class Circle
    {
        private double radius;

        public double Radius
        {
            get { return radius; }
            set
            {
                if (value > 0)
                {
                    radius = value;
                }
                else
                {
                    Console.WriteLine("Радиус должен быть больше 0");
                }
            }
        }
        // конструктор
        public Circle(double radius)
        {
            this.Radius = radius;
        }
        public void GetArea()
            {
            double area = Math.PI * radius * radius;
            Console.WriteLine($"Площадь круга: {area}");
            }
        public static void Main (string[] args)
        {
            Circle circle = new Circle(12);
            Console.WriteLine(circle.Radius);
            circle.GetArea();
        }
    }

}
