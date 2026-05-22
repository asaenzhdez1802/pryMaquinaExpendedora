using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryMaquinaExpendedora
{
    internal class productos
    {
        //atributos del producto
        private string nombre;
        private float precio;
        private int cant_inventario;

        //Propiedades del producto
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public float Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public int CantidadInventario
        {
            get { return cant_inventario; }
            set { cant_inventario = value; }
        }

        //Constructores}
        public productos(string nombre, float precio, int cant_inventario)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.cant_inventario = cant_inventario;
        }

        //Simulacion de compra
        public void simulacionProducto(int comprarproducto)
        {
            if (comprarproducto <= cant_inventario)
            {
                cant_inventario = cant_inventario - comprarproducto;
                float pagoTotal = comprarproducto * precio;

                Console.WriteLine("la compra a sido exitoso" + "\n" + "El total de su compra es:" + pagoTotal);
            }
            else
            {
                Console.WriteLine("productos insuficientes ");
            }
        }

        //Simulacion de abastecimiento
        public void agregarProductos(int ingresarProductos)
        {
            if (ingresarProductos > 0)
            {
                cant_inventario = cant_inventario + ingresarProductos;
                Console.WriteLine("\n Surtimiento exitoso. Se añadieron " + ingresarProductos + " piezas de " + nombre);
            }
            else
            {
                Console.WriteLine("La cantidad es invalida");
            }
        }
    }
}
