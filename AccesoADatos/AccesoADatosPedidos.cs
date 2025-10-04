using DatosCadete;
using DatosPedidos;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualBasic;
using System.IO;
using System.Text.Json;

public class AccesoADatosPedidos
{
    public string rutaPedidos;

    public AccesoADatosPedidos()
    {
        rutaPedidos = "ArchivoJson/Pedidos.json";

    }

    public bool ExisteArchivo(string rutaArchivo)
    {
        var infoArchivo = new FileInfo(rutaArchivo);

        if (File.Exists(rutaArchivo) && infoArchivo.Length > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public List<Pedidos> ObtenerPedidos()
    {
        List<Pedidos> listadoPedidos = new List<Pedidos>();

        if (ExisteArchivo(rutaPedidos))
        {
            string textoJson = File.ReadAllText(rutaPedidos);
            listadoPedidos = JsonSerializer.Deserialize<List<Pedidos>>(textoJson);

        }
        return listadoPedidos;
    }

    public void GuardadPedidos(List<Pedidos> pedidos) //convertimos en un archivo json
    {
        string formatoJson = JsonSerializer.Serialize<List<Pedidos>>(pedidos);
        File.WriteAllText(rutaPedidos, formatoJson);
    }
}