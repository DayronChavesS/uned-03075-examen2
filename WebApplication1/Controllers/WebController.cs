using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net.Http.Json;
using PIZZAGRILL_WEB.Models;
using PIZZAGRILL_WEB.API;

namespace PIZZAGRILL_WEB.Controllers
{
    public class WebController : Controller
    {
        //variable que contiene el cliente que se conecta con la API
        Api api = new();
        public static Producto producto_a_actualizar;
        public static Producto producto_a_leer;

        public WebController()
        {
        }

        [HttpGet]
        public IActionResult PaginaPrincipal()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CrearProducto()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CrearProducto(Producto producto)
        {
            CalcularGanancia(producto);

            HttpClient API_Cliente = api.Conectarse();
            var API_Post = API_Cliente.PostAsJsonAsync("api/producto/crear", producto);
            API_Post.Wait();

            var API_Respuesta = API_Post.Result;
            if (API_Respuesta.IsSuccessStatusCode)
            {
                ViewBag.Error = "Se ha creado el producto exitosamente.";
                return View();
            }
            else
            {
                ViewBag.Error = "Lo sentimos, algo salio mal.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult BuscarLeerProducto()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BuscarLeerProducto(int ID)
        {
            HttpClient API_Cliente = api.Conectarse();
            var API_Respuesta = await API_Cliente.GetAsync($"api/producto/buscar/{ID}");
            var API_InfoObtenida = API_Respuesta.Content.ReadAsStringAsync().Result;
            producto_a_leer = JsonConvert.DeserializeObject<Producto>(API_InfoObtenida);

            if (producto_a_leer != null)
            { 
                return RedirectToAction(nameof(LeerProducto));
            }
            else
            {
                ViewBag.Message = "Lo sentimos, algo salio mal.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult BuscarActualizarProducto()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BuscarActualizarProducto(int ID)
        {
            HttpClient API_Cliente = api.Conectarse();
            var API_Respuesta = await API_Cliente.GetAsync($"api/producto/buscar/{ID}");
            var API_InfoObtenida = API_Respuesta.Content.ReadAsStringAsync().Result;
            producto_a_actualizar = JsonConvert.DeserializeObject<Producto>(API_InfoObtenida);
            
            if (producto_a_actualizar != null)
            { 
                return RedirectToAction(nameof(ActualizarProducto));
            }
            else
            {
                ViewBag.Message = "Lo sentimos, algo salio mal.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult BorrarProducto()
        {
          return View();
        }

        [HttpPost]
        public async Task<IActionResult> BorrarProducto(int ID)
        {

            HttpClient API_Cliente = api.Conectarse();
            var API_Respuesta = await API_Cliente.DeleteAsync($"api/producto/borrar/{ID}");

            if (API_Respuesta.IsSuccessStatusCode)
            {
                ViewBag.Message = "Se ha borrado el producto.";
                return View();
            }
            else
            {
                ViewBag.Message = "Lo sentimos, algo salio mal.";
                return View();
            }
        }

        public IActionResult ActualizarProducto()
        {
            return View(producto_a_actualizar);
        }

        [HttpPost]
        public IActionResult ActualizarProducto(Producto producto)
        {
            CalcularGanancia(producto);

            HttpClient API_Cliente = api.Conectarse();
            var API_Put = API_Cliente.PutAsJsonAsync("api/producto/actualizar/", producto);
            API_Put.Wait();
            var API_Respuesta = API_Put.Result;

            if (API_Respuesta.IsSuccessStatusCode)
            {
                ViewBag.Message = "Se ha actualizado el producto.";
                return View(producto);
            }
            else
            {
                ViewBag.Message = "Lo sentimos, algo salio mal.";
                return View(producto);
            }
        }

        public IActionResult LeerProducto()
        {
            return View(producto_a_leer);
        }
        public async Task<IActionResult> ListarProductos()
        {
            List<Producto> ListaProductos = new();
            HttpClient API_Cliente = api.Conectarse();
            HttpResponseMessage API_Respuesta = await API_Cliente.GetAsync("api/producto/listar");

            if (API_Respuesta.IsSuccessStatusCode)
            {
                var API_InfoObtenida = API_Respuesta.Content.ReadAsStringAsync().Result;
                ListaProductos = JsonConvert.DeserializeObject<List<Producto>>(API_InfoObtenida);
            }
            return View(ListaProductos);
        }

        public IActionResult About()
        {
            return View();
        }

        public void CalcularGanancia(Producto producto)
        {
            producto.Venta.Ganancia = producto.Venta.PrecioVenta / producto.Venta.CostoDeProduccion;
        }

    }
}
