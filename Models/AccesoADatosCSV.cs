public class AccesoADatosCSV : IAccesoADatos
{
    private string rutaCadeteria;
    private string rutaCadetes;

    public AccesoADatosCSV(string rutaCadeteria, string rutaCadetes)
    {
        this.rutaCadeteria = rutaCadeteria;
        this.rutaCadetes = rutaCadetes;
    }

    public Cadeteria CargarCadeteria()
    {
        if (!File.Exists(rutaCadeteria) || !File.Exists(rutaCadetes))
        {
            Console.WriteLine("No se encontraron los archivos CSV");
            return null;
        }

        string[] cadeteriaData = File.ReadAllLines(rutaCadeteria);
        string[] datosCadeteria = cadeteriaData[1].Split(',');
        Cadeteria cadeteria = new Cadeteria(datosCadeteria[0].Trim('"'), int.Parse(datosCadeteria[1].Trim('"')));


        string[] cadetesData = File.ReadAllLines(rutaCadetes);
        for (int i = 1; i < cadetesData.Length; i++)
        {
            string[] campos = cadetesData[i].Split(',');
            Cadete cadete = new Cadete(int.Parse(campos[0]), campos[1], campos[2], int.Parse(campos[3]));
            cadeteria.ListaCadetes.Add(cadete);
        }

        return cadeteria;
    }
    
     public void GuardarCadeteria(Cadeteria cadeteria)
    {
        Console.WriteLine("CSV solo lectura");
    }
}