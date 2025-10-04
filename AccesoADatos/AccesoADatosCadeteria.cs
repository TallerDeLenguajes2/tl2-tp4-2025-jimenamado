using DatosCadete;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualBasic;
using System.IO;
using System.Text.Json;
public class AccesoADatosCadeteria
{
    public string rutaCadeteria;

    public AccesoADatosCadeteria()
    {
        rutaCadeteria = "ArchivoJson/cadeteria.json";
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

    public Cadeteria ObtenerCadeteria()
    {
        Cadeteria cadeteria = null;

        if (ExisteArchivo(rutaCadeteria))
        {
            string textoJson = File.ReadAllText(rutaCadeteria);
            cadeteria = JsonSerializer.Deserialize<Cadeteria>(textoJson);
        }
        return cadeteria;
    }
}