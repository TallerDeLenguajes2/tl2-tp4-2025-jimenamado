using DatosCadete;
using DatosPedidos;
using Microsoft.AspNetCore.Mvc;

namespace tl2_tp4_2025_jimenamado.Controllers;

[ApiController]
[Route("[controller]")]
public class CadeteriaController : ControllerBase
{
    private readonly ILogger<CadeteriaController> _logger;
    private readonly Cadeteria _cadeteria;
    private AccesoADatosCadeteria ADCadeteria;
    private AccesoADatosCadetes ADCadetes;
    private AccesoADatosPedidos ADPedidos;

    public CadeteriaController(ILogger<CadeteriaController> logger)
    {
        ADCadeteria = new AccesoADatosCadeteria();
        ADCadetes = new AccesoADatosCadetes();
        ADPedidos = new AccesoADatosPedidos();
        
        _cadeteria = ADCadeteria.ObtenerCadeteria();
        _cadeteria.ListadoCadetes = ADCadetes.ObtenerCadetes();
        _cadeteria.ListadoPedidos = ADPedidos.ObtenerPedidos();
        _logger = logger;
    }

    [HttpPost]
    [Route("AltaPedido")]
    public ActionResult<string> AgregarPedido(Pedidos pedido)
    {
        var NuevoPedido = _cadeteria.TomarPedido(pedido);
        ADPedidos.GuardadPedidos(_cadeteria.ListadoPedidos);
        return Ok(NuevoPedido);
    }

    [HttpGet]
    [Route("Pedidos")]
    public ActionResult<List<Pedidos>> ObtenerPedidos()
    {
        var pedidos = _cadeteria.ListadoPedidos;
        return Ok(pedidos);
    }

    [HttpGet]
    [Route("Cadetes")]
    public ActionResult<List<Cadete>> ObtenerCadetes()
    {
        var cadetes = _cadeteria.ListadoCadetes;
        return Ok(cadetes);
    }

    [HttpGet]
    [Route("Informe")]
    public ActionResult<Informe> ObtenerInforme()
    {
        Informe informe = new Informe(_cadeteria);

        return Ok(informe);
    }

    [HttpPut]
    [Route("AsignarPedido")]
    public IActionResult AsignarPedido(int nroPedido, int idCadete)
    {
        bool resultado = _cadeteria.AsignarCadeteAPedido(idCadete, nroPedido);

        if (resultado)
        {
            ADPedidos.GuardadPedidos(_cadeteria.ListadoPedidos);
            return Ok("Pedido asignado con exito");
        }
        else
        {
            return NotFound("No se pudo asignar");
        }
    }

    [HttpPut]
    [Route("CambiarEstadoPedido")]
    public IActionResult CambiarEstadoPedido(int nroPedido, Estado nuevoEstado)
    {
        bool resultado = _cadeteria.CambiarEstado(nroPedido, nuevoEstado);
        if (resultado)
        {
            ADPedidos.GuardadPedidos(_cadeteria.ListadoPedidos);
            return Ok("Estado modificado con exito");
        }
        else
        {
            return NotFound("Estado NO modificado");
        }
    }

    [HttpPut]
    [Route("CambiarCadete")]
    public IActionResult CambiarCadetePedido(int idNuevoCadete, int nroPedido)
    {
        bool resultado = _cadeteria.ReasignarPedidoACadete(idNuevoCadete, nroPedido);

        if (resultado)
        {
            ADPedidos.GuardadPedidos(_cadeteria.ListadoPedidos);
            return Ok("Pedido Reasignado con exito");
        }
        else
        {
            return NotFound("No se pudo reasignar");
        }
    }

    [HttpPut]
    [Route("EliminarPedido")]
    public IActionResult DeletePedidoPorId(int nroPedido)
    {
        bool resultado = _cadeteria.EliminarPedidoPorID(nroPedido);
        if (resultado)
        {
            ADPedidos.GuardadPedidos(_cadeteria.ListadoPedidos);
            return Ok("Pedido eliminado exitosamente");

        }
        else
        {
            return NotFound("No se pudo elimiar");
        }
    }
    
}
