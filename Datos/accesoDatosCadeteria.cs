using System.Text.Json;

public class AccesoADatosCadeteria
{
    private string ruta = "Cadeteria.json";

    public Cadeteria Obtener()
    {
        if (!File.Exists(ruta)) return null;

        string json = File.ReadAllText(ruta);
        return JsonSerializer.Deserialize<Cadeteria>(json);
    }
}
