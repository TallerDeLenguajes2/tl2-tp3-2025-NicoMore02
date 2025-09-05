public class Cadeteria
{
    private string nombre;
    private long telefono;
    private List<Cadete> Cadetes;
    private List<Pedido> pedidos;

    public List<Cadete> Cadetes1 { get => Cadetes; }

    public Cadeteria(string nombre, long telefono)
    {
        this.nombre = nombre;
        this.telefono = telefono;
        this.Cadetes = new List<Cadete>();
        this.pedidos = new List<Pedido>();
    }

    public bool AnadirCadete(int id, string nombre, string direccion, long telefono)
    {
        Cadete cadeteAnadir = new Cadete(id, nombre, direccion, telefono);
        Cadetes.Add(cadeteAnadir);
        return true;
    }

    public bool CrearPedido(string comida, string obs, Cliente cliente)
    {
        Pedido NuevoPeido = new Pedido(comida, obs, cliente);
        pedidos.Add(NuevoPeido);
        return true;
    }

    public bool AsignarCadeteAPedido(int idCadete, int NroPedido)
    {
        foreach (var pedidos in pedidos)
        {
            if (pedidos.Nro1 == NroPedido)
            {
                foreach (var cadetes in Cadetes)
                {
                    if (cadetes.Id == idCadete)
                    {
                        pedidos.Estado = Estados.EnCamino;
                        pedidos.CadeteAsignado(cadetes);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public Cadete BuscarCadete(int id)
    {
        foreach (var item in Cadetes)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    public string ReasignarPedido(int idCadeteOrigen, int nroPedido, int idCadeteDestino)
    {
        Cadete cadeteOrigen = null;
        Cadete cadeteDestino = null;
        Pedido pedidoEncontrado = null;


        foreach (var cadete in Cadetes)
        {
            if (cadete.Id == idCadeteOrigen)
            {
                cadeteOrigen = cadete;
                break;
            }
        }


        foreach (var cadete in Cadetes)
        {
            if (cadete.Id == idCadeteDestino)
            {
                cadeteDestino = cadete;
                break;
            }
        }


        if (cadeteOrigen == null)
        {
            
            return "Cadete origen no encontrado.";
        }
        if (cadeteDestino == null)
        {
            
            return "Cadete destino no encontrado.";
        }


        foreach (var pedido in pedidos)
        {
            if (pedido.Nro1 == nroPedido)
            {
                pedidoEncontrado = pedido;
            }
        }

        if (pedidoEncontrado == null)
        {
            return "El pedido no existe en el cadete origen.";
        }


        EliminarPedido(nroPedido);
        pedidos.Add(pedidoEncontrado);

        return "Pedido reasignado correctamente.";
    }


    public int TotalDeCadetes()
    {
        return Cadetes.Count;
    }

    public int PedidosTotal()
    {
        return pedidos.Count;
    }

    public string RecaudacionPorCadete()
    {
        foreach (var item in Cadetes)
        {
            for (int i = 0; i < Cadetes.Count; i++)
            {
                if (item.Id == i)
                {
                    int recau = JornalACobrar(i);
                    return $"Recaudado de {item.Nombre} es de {recau}";
                }
            }
        }
        return "Error";
    }

    public int TotalRecaudado()
    {
        int total = 0;
        foreach (var cadetes in Cadetes)
        {
            for (int i = 0; i < Cadetes.Count; i++)
            {
                if (cadetes.Id == i)
                {
                    total += JornalACobrar(i);
                }
            }
        }
        return total;
    }
    
    public void GenerarInforme()
    {
        Console.WriteLine("===================== Informe Final =====================");
        Console.WriteLine("TOTAL DE ENVIOS");
        int pedidostotal = pedidos.Count;

        Console.Write($"Total de pedidos es: {pedidostotal}");

        Console.WriteLine("RECAUDACION POR CADETE");
        foreach (var item in Cadetes)
        {
            for (int i = 0; i < Cadetes.Count; i++)
            {
                if (item.Id == i)
                {
                    int recau = JornalACobrar(i);
                    Console.WriteLine($"Recaudado de {item.Nombre} es de {recau}");
                }
            }
        }

        int total = 0;
        foreach (var cadetes in Cadetes)
        {
            for (int i = 0; i < Cadetes.Count; i++)
            {
                if (cadetes.Id == i)
                {
                    total += JornalACobrar(i);
                }
            }
        }
        Console.WriteLine($"RECAUDACION FINAL ES DE: {total}");
    }

    public int JornalACobrar(int idCadete)
    {
        int total = 0;
        foreach (var pedido in pedidos)
        {
            if (pedido.Cadete.Id == idCadete)
            {
                if (pedido.Estado == Estados.Entregado)
                {
                    total += 500;
                }

            }
        }
        return total;
    }

    public bool EliminarPedido(int Nro)
    {
        foreach (var pedido in pedidos)
        {
            if (pedido.Nro1 == Nro)
            {
                pedidos.Remove(pedido);
                return true;
            }
        }
        return false;
    }
    
    public void CambiarEstado(int Nro)
    {
        Console.WriteLine("Elija una opcion\n");
        Console.WriteLine("1- En Camino\n");
        Console.WriteLine("2- Entregado\n");
        Console.WriteLine("3- Cancelado\n");
        string eleccion = Console.ReadLine();
        int.TryParse(eleccion, out int numero);

        switch (numero)
        {
            case 1:
                foreach (var pedido in pedidos)
                {
                    if (pedido.Nro1 == Nro)
                    {
                        pedido.Estado = Estados.EnCamino;
                    }
                }
                break;
            case 2:
                foreach (var pedido in pedidos)
                {
                    if (pedido.Nro1 == Nro)
                    {
                        pedido.Estado = Estados.Entregado;
                    }
                }
                break;
            case 3:
                foreach (var pedido in pedidos)
                {
                    if (pedido.Nro1 == Nro)
                    {
                        pedido.Estado = Estados.Cancelado;
                    }
                }
                break;
        }
    }

}

