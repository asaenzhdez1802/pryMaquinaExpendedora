using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace pryMaquinaExpendedora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            productos producto1 = new productos("Chokis", 18, 10);
            productos producto2 = new productos("Cola Cola", 25, 5);
            productos producto3 = new productos("Leche LALA", 15, 8);
            productos producto4 = new productos("Tortillas", 15, 3);

            bool maquinaEncendido = true;

            while (maquinaEncendido)
            {
                Console.WriteLine("Vitrina de los productos:");
                Console.WriteLine("1. " + producto1.Nombre + " Precio: " + producto1.Precio + " Disponibles: " + producto1.CantidadInventario);
                Console.WriteLine("2. " + producto2.Nombre + " Precio: " + producto2.Precio + " Disponibles: " + producto2.CantidadInventario);
                Console.WriteLine("3. " + producto3.Nombre + " Precio: " + producto3.Precio + " Disponibles: " + producto3.CantidadInventario);
                Console.WriteLine("4. " + producto4.Nombre + " Precio: " + producto4.Precio + " Disponibles: " + producto4.CantidadInventario);
                Console.WriteLine("5. proveedor, abastecer Inventario");
                Console.WriteLine("6. Salir del sistema");
                Console.Write("\n Elige una opción (1-6): ");

                string opcion = Console.ReadLine();

                if (opcion == "6")
                {
                    Console.WriteLine("Maquina apagada");
                    maquinaEncendido = false;
                    continue;
                }

                if (opcion == "5")
                {
                    Console.Clear();
                    Console.WriteLine("       menu para abastecer ");
                    Console.WriteLine($"1. {producto1.Nombre} (Actual: {producto1.CantidadInventario})");
                    Console.WriteLine($"2. {producto2.Nombre} (Actual: {producto2.CantidadInventario})");
                    Console.WriteLine($"3. {producto3.Nombre} (Actual: {producto3.CantidadInventario})");
                    Console.WriteLine($"4. {producto4.Nombre} (Actual: {producto4.CantidadInventario})");
                    Console.Write("\n ¿Qué producto desea agregar? (1-4):");

                    string opProveedor = Console.ReadLine();
                    productos productoSurtir = null;

                    switch (opProveedor)
                    {
                        case "1":
                            productoSurtir = producto1;
                            break;
                        case "2":
                            productoSurtir = producto2;
                            break;
                        case "3":
                            productoSurtir = producto3;
                            break;
                        case "4":
                            productoSurtir = producto4;
                            break;
                        default:
                            Console.WriteLine("La opcion es incorrecta");
                            continue;
                    }

                    Console.Write("¿Cuántas piezas nuevas de " + productoSurtir.Nombre + "desea ingresar ");
                    if (int.TryParse(Console.ReadLine(), out int cantSurtir))
                    {
                        //para el incremento del inventario
                        productoSurtir.agregarProductos(cantSurtir);
                    }
                    else
                    {
                        Console.WriteLine(" Cantidad no válida.");
                    }

                    Console.WriteLine("\nPresione Enter para regresar al menú principal...");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                // la compra del cliente
                productos productoSeleccionado = null;

                switch (opcion)
                {
                    case "1":
                        productoSeleccionado = producto1;
                        break;
                    case "2":
                        productoSeleccionado = producto2;
                        break;
                    case "3":
                        productoSeleccionado = producto3;
                        break;
                    case "4":
                        productoSeleccionado = producto4;
                        break;
                    default:
                        Console.WriteLine(" Opción no valida, ingrese de nuevo.");
                        continue;
                }

                Console.Write("Has seleccionado " + productoSeleccionado.Nombre + "¿Cuántas piezas desea llevar? ");
                if (int.TryParse(Console.ReadLine(), out int cantidad))
                {
                    productoSeleccionado.simulacionProducto(cantidad);
                }
                else
                {
                    Console.WriteLine("Ingrese un número entero válido.");
                }

                Console.WriteLine("\nPresiona Enter para continuar...");
                Console.ReadLine();
                Console.Clear();

                //¿Por qué elegiste esos tipos de datos específicos para el precio y el inventario?
                //Utilice float para el precio porque permite controlar cantidades numéricas con decimales y es importante para el costo de los productos.
                //Para el inventario utilice int porque el inventario se maneja por piezas y no puede haber la fraccion de un producto ya que eso no se podria vender.
                //¿Cómo aplicaste el encapsulamiento para evitar que el menú principal altere el inventario de un producto directamente sin pasar por las reglas de validación?
                //El encapsulamiento se aplicó cuando utilice atributos privados dentro de la clase productos, evitando que el inventario pueda modificarse directamente desde el menú principal o desde otra clase
                //Las modificaciones del inventario únicamente se realizan mediante los métodos simulacionProducto() y agregarProductos(), los cuales contienen validaciones para comprobar que exista suficiente inventario antes de realizar una compra y que la cantidad agregada sea válida al abastecer productos.
                //de esta forma se protege la infomacion del objeto y se se garantiza un buen control del inventario.
            }
        }
    }
    
}
