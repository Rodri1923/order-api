# Tests de API con Postman y Newman

Colección de Postman versionada que prueba los dos endpoints de la API (`GET /orders` y `POST /orders`).

```
postman/
├── OrderApi.postman_collection.json   → los requests y sus tests
└── local.postman_environment.json     → variables (baseUrl = http://localhost:5285)
```

## Cómo correrla

**En Postman:** `Import` → elegir los dos archivos de `postman/` → seleccionar el environment *Order API - local* → `Run collection`.

**Por consola con Newman** (Newman es el runner de Postman para la terminal; sirve para CI):

```bash
# Terminal 1: levantar la API (arranca con datos vacíos)
dotnet run --project OrderApi

# Terminal 2: correr la colección
npx newman run postman/OrderApi.postman_collection.json \
  -e postman/local.postman_environment.json
```

> Los datos viven en memoria. Si ya creaste pedidos, **reiniciá la API** antes de correr la colección: el primer request espera la lista vacía y el flujo espera que los ids empiecen en 1.

## Qué prueba cada request

### 1. Flujo encadenado (correr en orden)

| Request | Qué verifica |
|---|---|
| Listar pedidos (API vacía) | `200` y que el body sea un array vacío. |
| Crear pedido válido | `200`, respuesta JSON, **esquema** del body, y **valores**: `id = 1`, `estado = "Pendiente"`, `total = 2×100 + 1×50 = 250`. Guarda `orderId` y `orderTotal` en el environment. |
| Crear segundo pedido | El `id` es `orderId + 1` (usa la variable guardada) y el total con decimales `3 × 19.99 = 59.97`. Guarda `secondOrderId`. |
| Listar pedidos | Hay 2 pedidos, y los ids/total guardados antes aparecen en la lista. |

### 2. Casos negativos

Todos esperan `400` y, cuando es error de negocio, el mensaje exacto que devuelve el servicio.

| Request | Por qué falla |
|---|---|
| Items vacío / sin campo `items` | Un pedido necesita al menos un producto. |
| Cantidad = 0 / negativa | La cantidad debe ser > 0. |
| Precio = 0 / negativo | El precio debe ser > 0. |
| JSON mal formado | ASP.NET lo rechaza solo, antes de llegar al servicio. |
| Cantidad como texto | No se puede convertir a `int`; ASP.NET responde `400`. |
| Pedido rechazado no se guarda | Después de todos los errores, el listado sigue con 2 pedidos. |

### 3. Rutas inexistentes

| Request | Esperado |
|---|---|
| `GET /orders/{id}` y `GET /orders/999` | `404`: la API todavía no tiene endpoint por id, así que se prueba el 404 de ruta inexistente. |
| `DELETE /orders` | `405`: la ruta existe pero no acepta ese método. |

## Conceptos clave (para explicar en una entrevista)

- **Collection**: un conjunto ordenado de requests guardado en un JSON. Al estar en el repo, se versiona y se revisa como cualquier código.
- **Environment**: un set de variables por entorno. Acá `baseUrl` es `http://localhost:5285`; para probar contra staging se cambia el environment, no los requests. Se usa con `{{baseUrl}}`.
- **Tests (`pm.test`)**: scripts JS en la pestaña *Tests* de cada request que corren después de recibir la respuesta. Cada `pm.test("nombre", () => { ... })` es un caso; adentro se usan asserts estilo Chai: `pm.expect(x).to.eql(y)`.
- **Status code**: `pm.response.to.have.status(400)`.
- **Esquema**: `pm.response.to.have.jsonSchema(schema)` valida la *forma* del JSON (campos obligatorios y tipos), distinto de validar *valores* concretos.
- **Variables encadenadas**: `pm.environment.set("orderId", orden.id)` guarda un dato de una respuesta y `pm.environment.get("orderId")` lo usa en el request siguiente. Así los requests dependen unos de otros (flujo).
- **Casos negativos**: probar que lo inválido falla *bien* (código y mensaje correctos) es tan importante como probar el camino feliz.
- **Newman**: ejecuta la colección desde la terminal, devuelve código de salida distinto de 0 si algún test falla, por lo que se puede enchufar a un pipeline de CI.
- **Orden y estado**: la API guarda en memoria, por eso la colección depende del orden y de arrancar vacía. Es una limitación conocida; con una base de datos real se limpiaría el estado antes de correr.
