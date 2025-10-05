public class Cliente
{
    private string nombre;
    private string direccion;
    private int telefono;
    private string datosreferenciadireccion;
    public string Nombre { get => nombre; set => nombre = value; }
    public string Direccion { get => direccion; set => direccion = value; }
    public int Telefono { get => telefono; set => telefono = value; }
    public string Datosreferenciadireccion { get => datosreferenciadireccion; set => datosreferenciadireccion = value; }

    public Cliente(string nombre, string direccion, int telefono, string datosreferenciadireccion)
    {
        this.Nombre = nombre;
        this.Direccion = direccion;
        this.Telefono = telefono;
        this.Datosreferenciadireccion = datosreferenciadireccion;
    }

    public Cliente()
    {
    }
}