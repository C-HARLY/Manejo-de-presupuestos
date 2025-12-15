
using ManejoPresupuesto.Models;
using Microsoft.AspNetCore.Mvc;

namespace ManejoPresupuesto.Controllers
{
    public class TiposCuentasController : Controller
    {
        //este es un get
        public IActionResult Crear()
        {
            return View();
        }

        //este es un post
        //accion que responda al post del formulario
        [HttpPost]
        public IActionResult Crear(TipoCuenta tipoCuenta)
        {
            //esta validacion si el campo es invalido devulve la misma vista con los errores
            if (!ModelState.IsValid)
            {
                return View(tipoCuenta);
            }
            //si es todo correcto ejecuta lo siguiente
            return View();
        }

    }
}
