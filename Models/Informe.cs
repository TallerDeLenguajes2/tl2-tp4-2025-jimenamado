using DatosCadete;
using DatosPedidos;

public class Informe
{
    private int cantidadPedidos;
    private int cantidadPedidosEntregados;
    private int cantidadPedidosCancelados;
    private int montoTotal;

    public Informe(Cadeteria cadeteria)
    {
        this.CantidadPedidos = cadeteria.CantidadPedidosRecibidos();
        this.CantidadPedidosEntregados = cadeteria.CantidadPedidosEntregados();
        this.CantidadPedidosCancelados = cadeteria.CantidadPedidosCancelados();
        this.MontoTotal = cadeteria.TotalPagoSueldo();
    }

    public int CantidadPedidos { get => cantidadPedidos; set => cantidadPedidos = value; }
    public int CantidadPedidosEntregados { get => cantidadPedidosEntregados; set => cantidadPedidosEntregados = value; }
    public int CantidadPedidosCancelados { get => cantidadPedidosCancelados; set => cantidadPedidosCancelados = value; }
    public int MontoTotal { get => montoTotal; set => montoTotal = value; }


    public int GetCantidadPedidos()
    {
        return cantidadPedidos;
    }
    public int GetCantidadEntregados()
    {
        return cantidadPedidosEntregados;
    }
    public int GetCantidadCancelados()
    {
        return cantidadPedidosCancelados;
    }
    public int GetTotalSueldosAPagar()
    {
        return montoTotal;
    }

}