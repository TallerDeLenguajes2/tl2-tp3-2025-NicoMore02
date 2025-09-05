// See https://aka.ms/new-console-template for more information
Cliente cliente1 = new Cliente("Nico", "Policial 4", 3814175977, "porton negro");
Cadeteria cadeteria = new Cadeteria("Sandwicheria", 38109824912);
if (cadeteria.CrearPedido("Milanesa", "De Pollo", cliente1))
{
    Console.WriteLine("Pedido Creado con Exito");
}
else
{
    Console.WriteLine("Error");
}

if (cadeteria.EliminarPedido(1))
{
    Console.WriteLine("Pedido eliminado con exito");
}
else
{
    Console.WriteLine("Error al Eliminar pedido");
}
