using System.Linq.Expressions;
using DatosCadete;
using DatosPedidos;
public class Cadeteria
{
    private string nombre;
    private string telefono;
    private List<Cadete> listadoCadetes;
    private List<Pedidos> listadoPedidos;

    public string Nombre { get => nombre; set => nombre = value; }
    public string Telefono { get => telefono; set => telefono = value; }
    public List<Cadete> ListadoCadetes { get => listadoCadetes; set => listadoCadetes = value; }
    public List<Pedidos> ListadoPedidos { get => listadoPedidos; set => listadoPedidos = value; }

    public Cadeteria()
    {
        this.ListadoCadetes = new List<Cadete>();
        this.ListadoPedidos = new List<Pedidos>();

    }
    public Cadeteria(string nombre, string telefono)
    {
        this.Nombre = nombre;
        this.Telefono = telefono;
        this.ListadoCadetes = new List<Cadete>();
        this.ListadoPedidos = new List<Pedidos>();
    }

    public Pedidos TomarPedido(Pedidos pedido)
    {
        int nroPedido;
        if (listadoPedidos.Count > 0)
        {
            nroPedido = listadoPedidos.Max(p => p.NumeroPedido) + 1;
        }
        else
        {
            nroPedido = 1;
        }

        Pedidos nuevoPedido = new Pedidos(nroPedido, pedido.Observacion, pedido.EstadoPedido, pedido.Cliente.Nombre, pedido.Cliente.Direccion, pedido.Cliente.Telefono, pedido.Cliente.DatosReferencia);
        listadoPedidos.Add(nuevoPedido);
        return nuevoPedido;
    }
    

    public Pedidos BuscarPedido(int nroPedido)
    {
        Pedidos pedidoBuscado = null;
        foreach (var pedidoX in ListadoPedidos)
        {
            if (pedidoX.NumeroPedido == nroPedido)
            {
                pedidoBuscado = pedidoX;
            }
        }
        return pedidoBuscado;
    }

    public bool CambiarEstado(int nroPedido, Estado nuevoEstado)
    {
        Pedidos pedido = BuscarPedido(nroPedido);
        if (pedido == null)
        {
            return false;
        }
        else
        {
            pedido.EstadoPedido = nuevoEstado;
            return true;
        }

    }

    public Cadete BuscarCadete(int idCadete)
    {
        Cadete cadeteBuscado = null;
        foreach (var cadeteX in ListadoCadetes)
        {
            if (idCadete == cadeteX.IdCadete)
            {
                cadeteBuscado = cadeteX;
            }
        }
        return cadeteBuscado;

    }
    public bool AsignarCadeteAPedido(int idCadete, int nroPedido)
    {
        Cadete cadete = BuscarCadete(idCadete);

        if (cadete == null)
        {
            return false;
        }

        Pedidos pedido = ListadoPedidos.Find(p => p.NumeroPedido == nroPedido);

        if (pedido == null)
        {
            return false;
        }

        pedido.AsignarCadete(cadete);

        return true;
    }

    public bool ReasignarPedidoACadete(int idNuevoCadete, int nroPedido)
    {
        Cadete Nuevocadete = BuscarCadete(idNuevoCadete);
        Pedidos pedido = BuscarPedido(nroPedido);

        if (pedido != null && Nuevocadete != null)
        {
            pedido.AsignarCadete(Nuevocadete);
            return true;
        }
        return false;

    }

    public int JornalAPagarCadete(int idCadete)
    {
        int montoTotal = 0, cantPedidosCadete = 0;

        foreach (var pedidoX in ListadoPedidos)
        {
            if (pedidoX.Cadete.IdCadete == idCadete)
            {
                cantPedidosCadete++;
            }

        }
        montoTotal = cantPedidosCadete * 500;
        return montoTotal;
    }

    public int TotalPagoSueldo()
    {
        int montoAcumulado = 0;
        foreach (var cadeteX in ListadoCadetes)
        {
            montoAcumulado = montoAcumulado + JornalAPagarCadete(cadeteX.IdCadete);
        }
        return montoAcumulado;
    }

    public int CantidadPedidosRecibidos()
    {
        int cantidadPedidos = 0;
        foreach (var pedidoX in listadoPedidos)
        {
            cantidadPedidos++;
        }
        return cantidadPedidos;
    }

    public int CantidadPedidosEntregados()
    {
        int cantidad = 0;
        foreach (var pedidoX in listadoPedidos)
        {
            if (pedidoX.EstadoPedido == Estado.entregado)
            {
                cantidad++;
            }
        }
        return cantidad++;
    }
    public int CantidadPedidosCancelados()
    {
        int pedidos = CantidadPedidosRecibidos();
        int pedidosEntregados = CantidadPedidosEntregados();
        int pedidosCancelados = pedidos - pedidosEntregados;
        return pedidosCancelados;
    }

    public bool EliminarPedidoPorID(int nroPedido)
    {
        var Pedido = BuscarPedido(nroPedido);
        if (Pedido is not null)
        {
            listadoPedidos.Remove(Pedido);
            return true;

        }
        return false;
    }

}