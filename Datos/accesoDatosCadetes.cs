using System.Text.Json;

public class AccesoADatosCadetes
{
    private string ruta = "Cadetes.json";

    public List<Cadete> Obtener()
    {
        if (!File.Exists(ruta)) return new List<Cadete>();

        string json = File.ReadAllText(ruta);

        
        return JsonSerializer.Deserialize<List<Cadete>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<Cadete>();
    }
}
