using Microsoft.AspNetCore.Mvc;

namespace CadeteriaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria _cadeteria;
        private AccesoADatosJSON _accesoADatos;
        public CadeteriaController()
        {
            var accesoADatos = new AccesoADatosJSON("Models/Cadeteria.json");
            _cadeteria = accesoADatos.CargarCadeteria();

          

        }
        [HttpGet("GetPedidos")]
        public IActionResult GetPedidos()
        {
            return Ok(_cadeteria.Listadopedidos);
        }

        [HttpGet("GetCadetes")]
        public IActionResult GetCadetes()
        {
            return Ok(_cadeteria.ListaCadetes);
        }

        [HttpGet("GetInforme")]
        public IActionResult GetInforme()
        {
            return Ok(_cadeteria.GenerarInformes());
        }

        [HttpPost("AgregarPedido")]
        public IActionResult AgregarPedido(Pedidos pedido)
        {
            _cadeteria.CrearPedido(pedido);
            return Ok(pedido);
        }

        [HttpPut("AsignarPedido")]

        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            string resultado = _cadeteria.AsignarCadeteAPedido(idPedido, idCadete);
            if (resultado.Contains("No se encontró")) return NotFound("Pedido o cadete no encontrado");
            return Ok("Pedido asignado correctamente");
        }

        [HttpPut("CambiarEstadoPedido")]

        public IActionResult CambiarEstadoPedido(int numeroPedido, string nuevoEstado)
        {
            string resultado = _cadeteria.CambiarEstadoPedido(numeroPedido, nuevoEstado);
            if (resultado.Contains("No se cambio el estado")) return NotFound("Pedido no encontrado");
            return Ok("Estado cambiado correctamente a " +nuevoEstado);
        }

        [HttpPut("CambiarCadetePedido")]

        public IActionResult CambiarCadetePedido(int idPedido, int idCadete)
        {
            string resultado = _cadeteria.ReAsignarPedido(idPedido, idCadete);
            if (resultado.Contains("No se encontró")) return NotFound("Pedido o cadete no encontrado");
            return Ok("Cadete asignado correctamente");
        }
    }
}

