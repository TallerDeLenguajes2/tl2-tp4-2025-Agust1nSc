public class Pedidos
{
    private int numero;
    private string observaciones;
    private Cliente cliente;
    private string estado;

    private Cadete cadeteAsignado;

    public string Estado { get => estado; set => estado = value; }
    public Cliente Cliente { get => cliente; set => cliente = value; }
    public int Numero { get => numero; set => numero = value; }
    public string Observaciones { get => observaciones; set => observaciones = value; }
    public Cadete CadeteAsignado { get => cadeteAsignado; set => cadeteAsignado = value; }

    public Pedidos(int numero, string observaciones, Cliente cliente, string estado)
    {
        this.Numero = numero;
        this.Observaciones = observaciones;
        this.Cliente = cliente;
        this.Estado = estado;
        this.CadeteAsignado = cadeteAsignado;
    }

    public Pedidos()
    {
    }

    public string VerDireccionCliente()
    {
        return "Direccion del cliente: "+Cliente.Direccion+ ",datos de referencia: "+Cliente.Datosreferenciadireccion;
    }

    public string VerDatosCliente()
    {
        return "Direccion del cliente: "+Cliente.Nombre+ ",datos de referencia: "+Cliente.Telefono;
    }
}