namespace Inventario_de_Productos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Producto> inventario = new List<Producto>();

            inventario.Add(new ProductoAlimenticio(1, "yogurt", 1500m, new DateTime(2025, 1, 15)));
            inventario.Add(new ProductoElectronico(2, "teclado", 25000m, 12));

            Console.WriteLine("inventario");
            foreach (Producto p in inventario)
            {
                p.mostrar();
                Console.WriteLine();
            }

            AgregarProducto(new ProductoElectronico(3, "mouse", 8000m, 6));

            Console.WriteLine("inventario despues de agregar");
            foreach (Producto p in inventario)
            {
                p.mostrar();
                Console.WriteLine();
            }

            ModificarProducto(2, "tecladito", 23000m);

            Console.WriteLine("inventario despues de modificar");
            foreach (Producto p in inventario)
            {
                p.mostrar();
                Console.WriteLine();
            }

            EliminarProducto(1);

            Console.WriteLine("inventario despues de eliminar");
            foreach (Producto p in inventario)
            {
                p.mostrar();
                Console.WriteLine();
            }

            void AgregarProducto(Producto prod)
            {
                inventario.Add(prod);
            }

            void ModificarProducto(int id, string nuevoNombre, decimal nuevoPrecio)
            {
                foreach (Producto p in inventario)
                {
                    if (p.Id == id)
                    {
                        p.Nombre = nuevoNombre;
                        p.PrecioBase = nuevoPrecio;
                    }
                }
            }

            void EliminarProducto(int id)
            {
                Producto aEliminar = null;
                foreach (Producto p in inventario)
                {
                    if (p.Id == id) aEliminar = p;
                }
                if (aEliminar != null) inventario.Remove(aEliminar);
            }
        }
    }
}

