using DatosCliente;
namespace DatosPedidos;
using DatosCadete;

public enum Estado
{
    pendiente = 1,
    entregado = 2,
    cancelado = 3
}
public class Pedidos
{
    private int numeroPedido;
    private string observacion;
    private Estado estadoPedido;
    private Cliente cliente;
    private Cadete cadete;

    public Pedidos(int numeroPedido, string observacion, Estado estadoPedido, string nombreCliente, string direccionCliente, string telefonoCliente, string datosReferenciaCliente)
    {
        this.numeroPedido = numeroPedido;
        this.observacion = observacion;
        this.estadoPedido = estadoPedido;
        cliente = new Cliente(nombreCliente, direccionCliente, telefonoCliente, datosReferenciaCliente); //al dar de alta un pedido se crea un

    }

    public Pedidos()
    {
    
    }

    public int NumeroPedido { get => numeroPedido; set => numeroPedido = value; }
    public string Observacion { get => observacion; set => observacion = value; }
    public Cliente Cliente { get => cliente; set => cliente = value; }
    public Estado EstadoPedido { get => estadoPedido; set => estadoPedido = value; }
    public Cadete Cadete { get => cadete; set => cadete = value; }

    public string VerDireccionCliente()
    {
        return cliente.Direccion;
    }

    public void AsignarCadete(Cadete cadete)
    {
        this.cadete = cadete;
    }

}