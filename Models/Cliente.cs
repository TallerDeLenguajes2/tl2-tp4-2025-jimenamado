namespace DatosCliente;

public class Cliente
{
    private string nombre;
    private string direccion;
    private string telefono;
    private string datosReferencia;

    public string Nombre { get => nombre; }
    public string Direccion { get => direccion; }
    public string Telefono { get => telefono; }
    public string DatosReferencia { get => datosReferencia; }


    public Cliente(string nombre, string direccion, string telefono, string datosReferencia)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
        this.datosReferencia = datosReferencia;
    }

    public string ObtenerNombreCliente()
    {
        return nombre;
    }
    public string ObtenerDireccionCliente()
    {
        return direccion;
    }
    public string ObtenerTelefonoCliente()
    {
        return telefono;
    }
    public string ObtenerReferenciaCliente()
    {
        return datosReferencia;
    }
    
}