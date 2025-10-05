public class Cadeteria
{
    private string nombre;
    private int telefono;
    private List<Cadete> cadetes;
    // private List<Pedidos> pedidosPendientes;

    private List<Pedidos> listadopedidos;
    public List<Pedidos> Listadopedidos { get => listadopedidos; set => listadopedidos = value; }


    public List<Cadete> ListaCadetes { get => cadetes; set => cadetes = value; }
    public string Nombre { get => nombre; set => nombre = value; }
    public int Telefono { get => telefono; set => telefono = value; }

    // public List<Pedidos> PedidosPendientes { get => pedidosPendientes; set => pedidosPendientes = value; }

    public Cadeteria(string nombre, int telefono)
    {
        this.Nombre = nombre;
        this.Telefono = telefono;
        this.ListaCadetes = new List<Cadete>();
        // this.PedidosPendientes = new List<Pedidos>();
        this.Listadopedidos = new List<Pedidos>();
    }

    public Cadeteria()
    {
    }

    public int JornalACobrar(int idCadete)
    {
        int pedidosEntregados = 0;

        foreach (var pedido in Listadopedidos)
        {
            if (pedido.CadeteAsignado != null &&
             pedido.CadeteAsignado.Id == idCadete &&
             pedido.Estado == "Entregado")
            {
                pedidosEntregados++;
            }
        }
        return pedidosEntregados * 500;
    }

    public string GenerarInformes()
    {
        int total = 0;
        int totalEnvios = 0;

        foreach (var cadete in ListaCadetes)
        {
            int jornal = JornalACobrar(cadete.Id);
            total += jornal;


            int pedidosEntregados = Listadopedidos.Count(
     p => p.CadeteAsignado != null && p.CadeteAsignado.Id == cadete.Id && p.Estado == "Entregado"
 );
            totalEnvios += pedidosEntregados;
        }

        double promedioEnviosCadete = 0;
        if (ListaCadetes.Count > 0)
        {
            promedioEnviosCadete = (double)totalEnvios / ListaCadetes.Count;
        }

        return $"Se generó un total de: ${total} | Promedio de envíos de cadetes: {promedioEnviosCadete}";
    }

    public string CrearPedido(Pedidos pedido)
    {
        Listadopedidos.Add(pedido);
        return "Pedido agregado correctamente, sin asignar a cadete";
    }

    public string AsignarCadeteAPedido(int idPedido, int idCadete)
    {
        Pedidos pedidoEncontrado = null;
        Cadete cadeteEncontrado = null;


        foreach (var p in Listadopedidos)
        {
            if (idPedido == p.Numero)
            {
                pedidoEncontrado = p;
                break;
            }
        }
        foreach (var c in ListaCadetes)
        {
            if (idCadete == c.Id)
            {
                cadeteEncontrado = c;
                break;
            }
        }

        if (pedidoEncontrado == null)
        {

            return "No se encontró el pedido.";
        }
        if (cadeteEncontrado == null)
        {

            return "No se encontró el cadete.";
        }


        pedidoEncontrado.CadeteAsignado = cadeteEncontrado;
        return "Pedido de numero:" + pedidoEncontrado.Numero + " fue asignado al cadete: " + cadeteEncontrado.Nombre;
    }

    public string MostrarPedidosPendientes()
    {
        // Console.WriteLine("Pedidos pendientes de la cadetería:");
        foreach (var pedido in Listadopedidos)
        {
            if (pedido.Estado == "Pendiente")
            {
                return "El pedido de numero: " + pedido.Numero + " se encuentra en estado pendiente.";
            }
        }
        return "No hay pedidos pendientes en cadeteria";
    }
    public string CambiarEstadoPedido(int numeroPedido, string nuevoEstado)
    {
        foreach (var pedido in Listadopedidos)
        {
            if (pedido.Numero == numeroPedido)
            {
                pedido.Estado = nuevoEstado;
                return "El pedido de numero: " + pedido.Numero + " se encuentra en estado: " + pedido.Estado;
            }
        }
        return "No se cambio el estado";
    }

    public string MostrarCadetesDisponibles()
    {
        // Console.WriteLine("Cadetes:");
        foreach (var aux in ListaCadetes)
        {
            return "Cadete de nombre: " + aux.Nombre + " e ID: " + aux.Id + " para asignar";
        }
        return "No hay cadetes disponibles";
    }

    public string ReAsignarPedido(int idPedido, int idCadete)
    {
        Pedidos pedidoEncontrado = null;
        Cadete cadeteNuevo = null;

        foreach (var pedido in Listadopedidos)
        {
            if (pedido.Numero == idPedido)
            {
                pedidoEncontrado = pedido;

                break;
            }
        }

        foreach (var c in ListaCadetes)
        {
            if (c.Id == idCadete)
            {
                cadeteNuevo = c;
                break;
            }
        }

        if (pedidoEncontrado == null)
        {

            return "No se encontró el pedido.";
        }
        if (cadeteNuevo == null)
        {

            return "No se encontró el cadete.";
        }

        pedidoEncontrado.CadeteAsignado = cadeteNuevo;
        return "Pedido de numero:" + pedidoEncontrado.Numero + " fue asignado al cadete: " + cadeteNuevo.Nombre;
    }

    public string MostrarCadetesDisponiblesYPedido()
    {
        // Console.WriteLine("Cadete disponible:");
        foreach (var aux in ListaCadetes)
        {
            return "El cadete de nombre: " + aux.Nombre + " e ID: " + aux.Id + " esta disponible";
        }

        foreach (var aux2 in Listadopedidos)
        {
            if (aux2.CadeteAsignado == null)
            {
                return "Pedido sin cadete: El pedido de numero: " + aux2.Numero + " esta disponible, en el estado: " + aux2.Estado + " ,del cliente: " + aux2.Cliente.Nombre;
            }
        }
        return "No hay cadetes o pedidos disponibles";
    }

    public void AgregarListaCadetes(List<Cadete> ListaCadetes)
    {
        this.cadetes = ListaCadetes;

    }

    public void AgregarListaPedidos(List<Pedidos> listadoPedidos)
    {
        this.listadopedidos = listadoPedidos;
    }
}