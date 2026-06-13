using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PIZZAGRILL_API.Database;
using PIZZAGRILL_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIZZAGRILL_API.Controllers
{
    [ApiController]
    [Route("api/")] //se establece la ruta de la api
    [Produces("application/json")] // se establece que el controlador produce jsons.
    public class ApiController : ControllerBase
    {
        private readonly IRepostorioDB _DB;

        //constructor de la clase
        public ApiController(IRepostorioDB DB)
        {
            _DB = DB;
        }

        [HttpPost]
        [Route("producto/crear")]
        public IActionResult Crear_Producto([FromBody] Producto producto)
        {
            //se evalua el resultado de la operacion
            if (_DB.CrearProducto(producto))
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        
        [HttpGet]
        [Route("producto/leer/{ID}")]
        public Producto Leer_Producto(int ID)
        {
            Producto el_producto = _DB.LeerProducto(ID);
            return el_producto;
        }

        [HttpGet]
        [Route("producto/buscar/{ID}")]
        public Producto Buscar_Producto(int ID)
        {
            Producto el_producto = _DB.BuscarPorID(ID);
            return el_producto;
        }

        [HttpPut]
        [Route("producto/actualizar")]
        public IActionResult Actualizar_Producto([FromBody] Producto producto)
        {
            //se evalua el resultado de la operacion
            if (_DB.ActualizarProducto(producto))
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        [Route("producto/borrar/{ID}")]
        public IActionResult Borrar_Producto(int ID)
        {
            //se evalua el resultado de la operacion
            if (_DB.BorrarProducto(ID))
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("producto/listar")]
        public List<Producto> Listar_Productos()
        {
            List<Producto> ListaProductos = _DB.ListarTodo();
            return ListaProductos;
        }
    }
}
