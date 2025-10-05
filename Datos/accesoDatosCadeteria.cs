using System.Text.Json;

public class AccesoADatosCadeteria
{
    private string ruta = "Cadeteria.json";

    public Cadeteria Obtener()
    {
        if (!File.Exists(ruta)) 
        {
            // Si no existe el archivo, devolvemos una cadetería vacía
            return new Cadeteria
            {
                Nombre = "Default",
                Telefono = 0,
                ListaCadetes = new List<Cadete>(),
                Listadopedidos = new List<Pedidos>()
            };
        }

        string json = File.ReadAllText(ruta);

        // Case-insensitive para evitar problemas con mayúsculas/minúsculas
        var cadeteria = JsonSerializer.Deserialize<Cadeteria>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Si la deserialización falla, devolvemos una instancia vacía
        return cadeteria ?? new Cadeteria
        {
            Nombre = "Default",
            Telefono = 0,
            ListaCadetes = new List<Cadete>(),
            Listadopedidos = new List<Pedidos>()
        };
    }

    public void Guardar(Cadeteria cadeteria)
    {
        string json = JsonSerializer.Serialize(cadeteria, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ruta, json);
    }
}
