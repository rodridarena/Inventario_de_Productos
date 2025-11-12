using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario_de_Productos
{
    internal class ProductoAlimenticio : Producto
    {
        protected DateTime fechaVencimiento;

        public ProductoAlimenticio() { }

        public ProductoAlimenticio(int id, string nombre, decimal precioBase, DateTime fechaVencimiento)
            : base(id, nombre, precioBase)
        {
            this.fechaVencimiento = fechaVencimiento;
        }

        public DateTime FechaVencimiento { get => fechaVencimiento; set => fechaVencimiento = value; }

        public override string Tipo()
        {
            return "alimenticio";
        }

        public override void mostrar()
        {
            Console.WriteLine("tipo: " + Tipo() + " id: " + id + " nombre: " + nombre + " precio: " + precioBase + " vence: " + fechaVencimiento.ToString("dd/MM/yyyy"));
        }
    }
}