using System;

namespace ProyectoEEQUIS
{
    class Program
    {
        // Estructura para definir los productos de la tienda
        struct Producto
        {
            public int Id;
            public string Nombre;
            public int Cantidad;
            public double Precio;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Clear();

            // Definimos un límite de productos para el inventario
            int maxProductos = 50;
            Producto[] inventario = new Producto[maxProductos];
            int contadorProductos = 0;
            int opcion;

            do
            {
                Console.WriteLine("\n=======================================");
                Console.WriteLine("    SISTEMA DE GESTIÓN EEQUIS - V3     ");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Registrar / Llenar Productos");
                Console.WriteLine("2. Mostrar Inventario Completo");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        // SECCIÓN: LLENAR DATOS
                        Console.Clear();
                        Console.WriteLine("--- REGISTRAR NUEVO PRODUCTO ---");
                        if (contadorProductos < maxProductos)
                        {
                            Producto nuevoProducto = new Producto();
                            nuevoProducto.Id = contadorProductos + 1;

                            Console.Write("Nombre del producto: ");
                            nuevoProducto.Nombre = Console.ReadLine();

                            Console.Write("Cantidad en stock: ");
                            while (!int.TryParse(Console.ReadLine(), out nuevoProducto.Cantidad) || nuevoProducto.Cantidad < 0)
                            {
                                Console.Write("Cantidad no válida. Ingrese un entero positivo: ");
                            }

                            Console.Write("Precio unitario: ");
                            while (!double.TryParse(Console.ReadLine(), out nuevoProducto.Precio) || nuevoProducto.Precio < 0)
                            {
                                Console.Write("Precio no válido. Ingrese un valor correcto: ");
                            }

                            inventario[contadorProductos] = nuevoProducto;
                            contadorProductos++;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\n¡Producto registrado con éxito!");
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        }
                        else
                        {
                            Console.WriteLine("El inventario está lleno.");
                        }
                        PresioneContinuar();
                        break;

                    case 2:
                        // SECCIÓN: MOSTRAR DATOS
                        Console.Clear();
                        Console.WriteLine("--- INVENTARIO ACTUAL ---");
                        if (contadorProductos == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("No hay productos registrados en el sistema.");
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        }
                        else
                        {
                            Console.WriteLine("{0,-5} {1,-20} {2,-10} {3,-10}", "ID", "Nombre", "Stock", "Precio");
                            Console.WriteLine("---------------------------------------------");
                            for (int i = 0; i < contadorProductos; i++)
                            {
                                Console.WriteLine("{0,-5} {1,-20} {2,-10} {3,-10:C}", 
                                    inventario[i].Id, 
                                    inventario[i].Nombre, 
                                    inventario[i].Cantidad, 
                                    inventario[i].Precio);
                            }
                        }
                        PresioneContinuar();
                        break;

                    case 3:
                        Console.WriteLine("\nSaliendo del sistema EEQUIS... ¡Éxito en la presentación!");
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        PresioneContinuar();
                        break;
                }

            } while (opcion != 3);
        }

        static void PresioneContinuar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}