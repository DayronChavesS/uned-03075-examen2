using PIZZAGRILL_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIZZAGRILL_API.Database
{
    //MENU CRUD
    public interface IRepostorioDB
    {
        bool CrearProducto(Producto producto);
        Producto LeerProducto(int ID);
        bool ActualizarProducto(Producto producto);
        bool BorrarProducto(int ID);

        List<Producto> ListarTodo();

        Producto BuscarPorID(int ID);
    }
}
