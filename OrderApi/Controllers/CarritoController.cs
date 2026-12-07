using Microsoft.AspNetCore.Mvc;
using OrderApi.Services;
using OrderApi.Models;

namespace OrderApi.Controllers;

[ApiController]
[Route("orders")]
public class CarritoController : ControllerBase
{
    private readonly ICarritoService _service;

    public CarritoController(ICarritoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var carrito = _service.GetById(id);
        return carrito is null ? NotFound(new { error = $"No existe el pedido {id}." }) : Ok(carrito);
    }

    [HttpPost]
    public IActionResult Create(CreateOrderRequest request)
    {
        // Se mapea a mano: así el cliente no puede fijar Id, Estado ni Total.
        var carrito = new Carrito
        {
            Items = (request.Items ?? new()).Select(i => new Producto
            {
                NombreProducto = i.NombreProducto,
                Cantidad = i.Cantidad,
                Precio = i.Precio
            }).ToList()
        };

        try
        {
            var result = _service.Create(carrito);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
