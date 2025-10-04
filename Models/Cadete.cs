using DatosPedidos;
namespace DatosCadete;

public class Cadete
{
    private int idCadete;
    private string nombreCadete;
    private string direccionCadete;
    private string telefonoCadete;
   
    public Cadete(int idCadete, string nombreCadete, string direccionCadete, string telefonoCadete)
    {
        this.IdCadete = idCadete;
        this.NombreCadete = nombreCadete;
        this.DireccionCadete = direccionCadete;
        this.TelefonoCadete = telefonoCadete;

    }

    public Cadete()
    {

    }

    public int IdCadete { get => idCadete; set => idCadete = value; }
    public string NombreCadete { get => nombreCadete; set => nombreCadete = value; }
    public string DireccionCadete { get => direccionCadete; set => direccionCadete = value; }
    public string TelefonoCadete { get => telefonoCadete; set => telefonoCadete = value; }




}