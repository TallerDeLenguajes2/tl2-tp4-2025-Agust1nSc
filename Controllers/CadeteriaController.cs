using Microsoft.AspNetCore.Mvc;

namespace CadeteriaApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria cadeteria; //Cadeteria ya no es clase estática
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;
        public CadeteriaController()
        {
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();
            cadeteria = ADCadeteria.Obtener();

            cadeteria.AgregarListaCadetes(ADCadetes.Obtener());
            cadeteria.AgregarListaPedidos(ADPedidos.Obtener());

        }
        [HttpGet("GetPedidos")]
        public IActionResult GetPedidos()
        {
            return Ok(cadeteria.Listadopedidos);
        }

        [HttpGet("GetCadetes")]
        public IActionResult GetCadetes()
        {
            return Ok(cadeteria.ListaCadetes);
        }

        [HttpGet("GetInforme")]
        public IActionResult GetInforme()
        {
            return Ok(cadeteria.GenerarInformes());
        }
        [HttpPost("AgregarPedido")]
        public ActionResult<Pedidos> AgregarPedido([FromBody] Pedidos pedidoRecibido)
        {
        
            int numero = cadeteria.Listadopedidos.Count + 1;

            var nuevoPedido = new Pedidos
            {
                Numero = numero,
                Observaciones = pedidoRecibido.Observaciones,
                Estado = "Pendiente"
            };

            cadeteria.CrearPedido(nuevoPedido);
            ADPedidos.Guardar(cadeteria.Listadopedidos);

            
            return Created($"api/Cadeteria/AgregarPedido/{numero}", nuevoPedido);
        }

        [HttpPut("AsignarPedido")]

        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            string resultado = cadeteria.AsignarCadeteAPedido(idPedido, idCadete);
            if (resultado.Contains("No se encontró")) return NotFound("Pedido o cadete no encontrado");
            ADPedidos.Guardar(cadeteria.Listadopedidos);
            return Ok("Pedido asignado correctamente");
        }

        [HttpPut("CambiarEstadoPedido")]

        public IActionResult CambiarEstadoPedido(int numeroPedido, string nuevoEstado)
        {
            string resultado = cadeteria.CambiarEstadoPedido(numeroPedido, nuevoEstado);
            if (resultado.Contains("No se cambio el estado")) return NotFound("Pedido no encontrado");
            ADPedidos.Guardar(cadeteria.Listadopedidos);
            return Ok("Estado cambiado correctamente a " + nuevoEstado);
        }

        [HttpPut("CambiarCadetePedido")]

        public IActionResult CambiarCadetePedido(int idPedido, int idCadete)
        {
            string resultado = cadeteria.ReAsignarPedido(idPedido, idCadete);
            if (resultado.Contains("No se encontró")) return NotFound("Pedido o cadete no encontrado");
            ADPedidos.Guardar(cadeteria.Listadopedidos);
            return Ok("Cadete asignado correctamente");
        }
    }
}

