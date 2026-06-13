using Microsoft.EntityFrameworkCore;
using PIZZAGRILL_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIZZAGRILL_API.Database
{
    public class RepositorioDB : IRepostorioDB
    {
        public ContextoDB PizzaGrillDB { get; set; }

        public RepositorioDB(ContextoDB _PizzaGrillDB)
        {
            PizzaGrillDB = _PizzaGrillDB;
        }

        public bool CrearProducto(Producto producto)
        {
            try
            {
                /*
                PizzaGrillDB.Add(producto);
                PizzaGrillDB.SaveChanges();
                */

                /*
                Producto productoaux = new();
                productoaux.Descripcion = producto.Descripcion;
                productoaux.Imagen = producto.Imagen;
                PizzaGrillDB.Producto.Add(productoaux);
                PizzaGrillDB.SaveChanges();

                Venta ventaaux = new();
                ventaaux.PrecioVenta = producto.Venta.PrecioVenta;
                ventaaux.CostoDeProduccion = producto.Venta.CostoDeProduccion;
                ventaaux.Ganancia = producto.Venta.Ganancia;
                PizzaGrillDB.Venta.Add(ventaaux);
                PizzaGrillDB.SaveChanges();
                */

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public Producto LeerProducto(int ID)
        {
            Producto el_producto = BuscarPorID(ID);
            return el_producto;
        }
        public bool ActualizarProducto(Producto producto_nuevo) 
        {
            try
            {
                var producto_a_actualizar = BuscarPorID(producto_nuevo.ID);
                producto_a_actualizar.Descripcion = producto_nuevo.Descripcion;
                producto_a_actualizar.Imagen = producto_nuevo.Imagen;
                producto_a_actualizar.Venta.PrecioVenta = producto_nuevo.Venta.PrecioVenta;
                producto_a_actualizar.Venta.CostoDeProduccion = producto_nuevo.Venta.CostoDeProduccion;
                producto_a_actualizar.Venta.Ganancia = producto_nuevo.Venta.Ganancia;
                PizzaGrillDB.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public bool BorrarProducto(int ID)
        {
            try
            {
                Producto producto = BuscarPorID(ID);
                PizzaGrillDB.Producto.Remove(producto);
                PizzaGrillDB.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public List<Producto> ListarTodo()
        {
            var query = from producto in PizzaGrillDB.Producto
                        join venta in PizzaGrillDB.Venta
                        on producto.ID equals venta.ID
                        select producto;

            return query.ToList();
        }

        public Producto BuscarPorID(int ID)
        {
            var query = from producto in PizzaGrillDB.Producto.Include(v => v.Venta)
                        where producto.ID == ID
                        select producto;

            return query.FirstOrDefault();
        }
    }
}
