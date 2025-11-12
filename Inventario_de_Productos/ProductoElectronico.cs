using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Inventario_de_Productos
{
    internal class ProductoElectronico : Producto
    {
        protected int mesesGarantia;

        public ProductoElectronico() { }

        public ProductoElectronico(int id, string nombre, decimal precioBase, int mesesGarantia)
            : base(id, nombre, precioBase)
        {
            this.mesesGarantia = mesesGarantia;
        }

        public int MesesGarantia { get => mesesGarantia; set => mesesGarantia = value; }

        public override string Tipo()
        {
            return "electronico";
        }

        public override void mostrar()
        {
            Console.WriteLine("tipo: " + Tipo() + " id: " + id + " nombre: " + nombre + " precio: " + precioBase + " garantia: " + mesesGarantia + " meses");
        }
    }
}

