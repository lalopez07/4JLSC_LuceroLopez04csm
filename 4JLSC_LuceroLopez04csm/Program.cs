using System;

namespace _4JLSC_LuceroLopez_04csmej
{
    abstract class FiguraGeometrica
    {
        public abstract string Descripcion();
        public abstract double Area();

        // 🔹 Nuevo método abstracto
        public abstract void Dibujar();
    }

    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;

        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }

        public override string Descripcion()
        {
            return "Figura Geometrica: Cuadrilatero";
        }

        public override double Area()
        {
            return baseCuadrilatero * altura;
        }

        public override void Dibujar()
        {
            Console.WriteLine("\nRepresentación:");
            for (int i = 0; i < (int)altura; i++)
            {
                for (int j = 0; j < (int)baseCuadrilatero; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
    }

    class Triangulo : FiguraGeometrica
    {
        private double baseTriangulo;
        private double Altura;

        public Triangulo(double baseTriangulo, double Altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.Altura = Altura;
        }

        public override string Descripcion()
        {
            return "Figura Geometrica: Triángulo";
        }

        public override double Area()
        {
            return (baseTriangulo * Altura) / 2;
        }

        public override void Dibujar()
        {
            Console.WriteLine("\nRepresentación:");
            for (int i = 1; i <= (int)Altura; i++)
            {
                Console.WriteLine(new string(' ', (int)Altura - i) + new string('*', 2 * i - 1));
            }
        }
    }

    class Circulo : FiguraGeometrica
    {
        private double radio;

        public Circulo(double radio)
        {
            this.radio = radio;
        }

        public override string Descripcion()
        {
            return "Figura Geometrica: Círculo";
        }

        public override double Area()
        {
            return (radio * radio) * Math.PI;
        }

        public override void Dibujar()
        {
            Console.WriteLine("\nRepresentación (aproximada):");
            int r = (int)radio;
            for (int i = -r; i <= r; i++)
            {
                for (int j = -r; j <= r; j++)
                {
                    if (i * i + j * j <= r * r)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione una figura Geometrica");
            Console.WriteLine("1. Cuadrilatero");
            Console.WriteLine("2. Triangulo");
            Console.WriteLine("3. Circulo");
            Console.WriteLine("Ingresa un numero entero del 1 al 3");

            string imput = Console.ReadLine();
            if (!int.TryParse(imput, out int opcion))
            {
                Console.WriteLine("Error: Debes ingresar un numero.");
                return;
            }

            FiguraGeometrica figura = null;

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Ingresa la base del Cuadrilatero:");
                    if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
                    {
                        Console.WriteLine("Error: Debe ingresar un numero para la base.");
                        return;
                    }

                    Console.WriteLine("Ingresa la altura del Cuadrilatero:");
                    if (!double.TryParse(Console.ReadLine(), out double altura))
                    {
                        Console.WriteLine("Error: Debe ingresar un numero para la altura.");
                        return;
                    }

                    figura = new Cuadrilatero(baseCuadrilatero, altura);
                    break;

                case 2:
                    Console.WriteLine("Ingresa la base del Triangulo:");
                    if (!double.TryParse(Console.ReadLine(), out double baseTri))
                    {
                        Console.WriteLine("Error: entrada invalida para la base.");
                        return;
                    }

                    Console.WriteLine("Ingresa la altura del Triangulo:");
                    if (!double.TryParse(Console.ReadLine(), out double alturaTri))
                    {
                        Console.WriteLine("Error: entrada invalida para la altura.");
                        return;
                    }

                    figura = new Triangulo(baseTri, alturaTri);
                    break;

                case 3:
                    Console.Write("Ingresa el radio del Circulo: ");
                    if (!double.TryParse(Console.ReadLine(), out double radio))
                    {
                        Console.WriteLine("Error: Entrada invalida para el radio.");
                        return;
                    }

                    figura = new Circulo(radio);
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    return;
            }

            Console.WriteLine(figura.Descripcion());
            Console.WriteLine($"El área es: {figura.Area():F2}");
            figura.Dibujar();

            Console.ReadKey();
        }
    }
}
