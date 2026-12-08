using OrderApi.Models;

namespace OrderApi.Services;

// Lógica para manejar el carrito de compras
public class CarritoService : ICarritoService
{
    // Simulamos una base de datos en memoria
    private readonly List<Carrito> _carrito = new();

    // El servicio es singleton y atiende pedidos en paralelo: todo acceso a la lista pasa por este lock.
    private readonly object _lock = new();

    // Obtener todos los carritos
    public List<Carrito> GetAll()
    {
        // Se devuelve una copia para no exponer la lista interna.
        lock (_lock)
        {
            return _carrito.ToList();
        }
    }

    // Buscar un carrito por id (null si no existe)
    public Carrito? GetById(int id)
    {
        lock (_lock)
        {
            return _carrito.FirstOrDefault(c => c.Id == id);
        }
    }

    // Crear un nuevo carrito
    public Carrito Create(Carrito carro)
    {
        //Validar que el carrito tenga al menos un producto
        if (carro.Items == null || !carro.Items.Any())
        {            throw new ArgumentException("El carrito debe contener al menos un producto.");
        }   

        //Validar que cada producto tenga cantidad y precio válidos
        foreach (var item in carro.Items)
        {
            if (item.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad de cada producto debe ser mayor a cero.");
            }
            if (item.Precio <= 0)
            {
                throw new ArgumentException("El precio de cada producto debe ser mayor a cero.");
            }
        }

        //Logica del carro
        carro.Total = CalculateTotal(carro);

        // Asignar el id y guardar tiene que ser atómico, o dos pedidos simultáneos podrían recibir el mismo id.
        lock (_lock)
        {
            carro.Id = _carrito.Count + 1;
            _carrito.Add(carro);
        }

        return carro;
    }

    // Método para calcular el total del carrito
    private decimal CalculateTotal(Carrito carro)
    {
        return carro.Items.Sum(item => item.Cantidad * item.Precio);
    }
}