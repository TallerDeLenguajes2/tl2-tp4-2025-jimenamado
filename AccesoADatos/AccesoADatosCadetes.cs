using DatosCadete;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualBasic;
using System.IO;
using System.Text.Json;

public class AccesoADatosCadetes
{
    public string rutaCadete;

    public AccesoADatosCadetes()
    {
        rutaCadete = "ArchivoJson/Cadete.json";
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

    public List<Cadete> ObtenerCadetes()
    {
        List<Cadete> listadoCadetes = new List<Cadete>();

        if (ExisteArchivo(rutaCadete))
        {
            string textoJson = File.ReadAllText(rutaCadete);
            listadoCadetes = JsonSerializer.Deserialize<List<Cadete>>(textoJson);

        }
        return listadoCadetes;
    }
}