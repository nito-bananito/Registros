using Productos.Dao;
using Productos.Modelos;
using System.Windows.Forms;

namespace Productos.Dao
{
    public class ProductoDao
    {
        private static int TAM = 5;
        private Producto[] carrito = new Producto[10];
        private int pos = 0;
        public void Agregar (Producto prod)
        {
            if (pos < TAM)
            {
                carito[pos++] = prod;
            }
            else Console.WriteLine("No se puede agregar más productos.");
        }
        public Producto[] VerCarrito()
        {
            return carrito;
        }
    }
}
