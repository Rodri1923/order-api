namespace OrderApi.Models;

// Lo que el cliente puede enviar al crear un pedido.
// No incluye Id, Estado ni Total: los asigna el servidor.
public class CreateOrderRequest
{
    public List<OrderItemRequest>? Items { get; set; }
}

public class OrderItemRequest
{
    public string NombreProducto { get; set; } = "";

    public int Cantidad { get; set; }

    public decimal Precio { get; set; }
}
