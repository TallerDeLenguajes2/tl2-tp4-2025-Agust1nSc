using System.Text.Json;

public class AccesoADatosJSON : IAccesoADatos
{
    private string ruta;

    public AccesoADatosJSON(string rutaArchivo)
    {
        ruta = rutaArchivo;
    }

    public Cadeteria CargarCadeteria()
    {
        if (!File.Exists(ruta))
        {
            Console.WriteLine("No se encontró el archivo JSON");
            return null;
        }

        string json = File.ReadAllText(ruta);

        Cadeteria cadeteria = JsonSerializer.Deserialize<Cadeteria>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return cadeteria;
    }

    public void GuardarCadeteria(Cadeteria cadeteria)
    {
        string json = JsonSerializer.Serialize(cadeteria, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ruta, json);

        Console.WriteLine("Datos guardados correctamente en JSON.");
    }
}