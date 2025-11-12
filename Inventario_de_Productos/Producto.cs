using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_de_Productos
{
    internal class Producto
    {
        protected int id;
        protected string nombre;
        protected decimal precioBase;

        public Producto() { }

        public Producto(int id, string nombre, decimal precioBase)
        {
            this.id = id;
            this.nombre = nombre;
            this.precioBase = precioBase;
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public decimal PrecioBase { get => precioBase; set => precioBase = value; }

        public virtual string Tipo()
        {
            return "producto";
        }

        public virtual void mostrar()
        {
            Console.WriteLine("tipo: " + Tipo() + " id: " + id + " nombre: " + nombre + " precio: " + precioBase);
        }
    }
}

