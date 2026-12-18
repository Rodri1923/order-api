# Tests de API con Postman y Newman

Colección de Postman versionada que prueba los tres endpoints de la API (`GET /orders`, `GET /orders/{id}` y `POST /orders`). **Corre sola en GitHub Actions** (job *Tests de API (Newman)*) en cada push y PR: levanta la API, espera a que responda, ejecuta Newman y sube el reporte JUnit como artifact.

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
| Crear pedido válido | `201 Created`, header `Location` → `/orders/{id}`, tiempo < 1 s, respuesta JSON, **esquema** del body, y **valores**: `id = 1`, `estado = "Pendiente"`, `total = 2×100 + 1×50 = 250`. Guarda `orderId` y `orderTotal` en el environment. |
| Crear segundo pedido | El `id` es `orderId + 1` (usa la variable guardada) y el total con decimales `3 × 19.99 = 59.97`. Guarda `secondOrderId`. |
| Obtener pedido por id | `200` y que devuelva el mismo pedido que se creó (id, total, estado). |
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
| El cliente no puede fijar id/estado/total | Se manda `id: 999`, `estado: "Pagado"`, `total: 1`: el servidor los ignora (prueba de *mass assignment*). |
| Pedido rechazado no se guarda | Después de todos los errores, el listado sigue con 3 pedidos (los 2 del flujo + el de mass assignment). |

### 3. Rutas inexistentes

| Request | Esperado |
|---|---|
| `GET /orders/999` | `404` con body `{"error": "No existe el pedido 999."}`. |
| `GET /orders/abc` | `404`: la ruta exige id entero (`{id:int}`), con texto no matchea ninguna ruta. |
| `DELETE /orders` | `405`: la ruta existe pero no acepta ese método. |

## En CI

El job `api-tests` (en `.github/workflows/ci.yml`) hace: compilar → levantar la API en segundo plano → *health check* con reintentos (no corre tests contra una API que todavía arranca) → `newman run` con reporte `cli` y `junit` → subir `newman-results/` y `api.log` como artifact (también si falla, para poder diagnosticar). Si un test falla, Newman sale con código ≠ 0 y el job queda en rojo. Como la API arranca limpia en cada corrida, el orden y el estado vacío inicial están garantizados.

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
