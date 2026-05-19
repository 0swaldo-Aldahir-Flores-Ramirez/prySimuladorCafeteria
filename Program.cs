using prySimuladorCafeteria.Cafereria;

namespace prySimuladorCafeteria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BEBIDAS SOLICITADAS AL USUARIO
            //bebida 1
            Console.WriteLine("Ingrese nombre de la bebida 1:");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese tamaño:");
            string tamano = Console.ReadLine();
            Console.WriteLine("Ingrese precio:");
            float precio = float.Parse(Console.ReadLine());
            //construir
            Bebida bebida1Usuario = new Bebida(nombre, tamano, precio, 0);
            Console.WriteLine(bebida1Usuario.Preparar());
            Console.WriteLine(bebida1Usuario.MostrarDescripcion());
            Console.WriteLine();

            //bebida 2
            Console.WriteLine("Ingrese nombre de la bebida 2:");
            string nombre2 = Console.ReadLine();
            Console.WriteLine("Ingrese tamaño:");
            string tamano2 = Console.ReadLine();
            Console.WriteLine("Ingrese precio:");
            float precio2 = float.Parse(Console.ReadLine());
            //construir
            Bebida bebida2Usuario = new Bebida(nombre2, tamano2, precio2, 0);
            Console.WriteLine(bebida2Usuario.Preparar());
            Console.WriteLine(bebida2Usuario.MostrarDescripcion());
            Console.WriteLine();

            //bebida 3
            Console.WriteLine("Ingrese nombre de la bebida 3:");
            string nombre3 = Console.ReadLine();
            Console.WriteLine("Ingrese tamaño:");
            string tamano3 = Console.ReadLine();
            Console.WriteLine("Ingrese precio:");
            float precio3 = float.Parse(Console.ReadLine());
            //construir
            Bebida bebida3Usuario = new Bebida(nombre3, tamano3, precio3, 0);
            Console.WriteLine(bebida2Usuario.Preparar());
            Console.WriteLine(bebida2Usuario.MostrarDescripcion());
            Console.WriteLine();



            //BEBIDAS CON PARAMETROS
            //name, tamaño, precio, descuento
            Bebida bebida1 = new Bebida("Late", "Chico", 100, 10);
            Bebida bebida2 = new Bebida("Cafe", "Chico", 50, 5);
            Bebida bebida3 = new Bebida("Te de Limon","Mediano",75,0);

            Console.WriteLine(bebida1.Preparar());
            bebida1.aplicarDescuento();
            Console.WriteLine(bebida1.MostrarDescripcion());

            Console.WriteLine(bebida2.Preparar());
            bebida2.aplicarDescuento();
            Console.WriteLine(bebida2.MostrarDescripcion());

            Console.WriteLine(bebida3.Preparar());
            bebida2.aplicarDescuento();
            Console.WriteLine(bebida3.MostrarDescripcion());
        }
    }
}
