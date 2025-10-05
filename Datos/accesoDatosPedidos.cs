using System.Text.Json;

public class AccesoADatosPedidos
{
    private string ruta = "Pedidos.json";

    public List<Pedidos> Obtener()
    {
        if (!File.Exists(ruta)) return new List<Pedidos>();

        string json = File.ReadAllText(ruta);

        
        return JsonSerializer.Deserialize<List<Pedidos>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<Pedidos>();
    }

    public void Guardar(List<Pedidos> pedidos)
    {
        string json = JsonSerializer.Serialize(pedidos, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ruta, json);
    }
}
