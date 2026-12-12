# El formato del registro y las reglas

Datos ILUSTRATIVOS: el conjunto de ejemplo de las guías, no datos del organismo.

## Un bacheo en `datos/inventario.json`

| Campo | Qué va | Ejemplo |
| --- | --- | --- |
| `id` | Un identificador único nuevo (GUID), que no esté en el archivo | `3f2a7c10-0000-4000-8000-000000000005` |
| `tramo` | El código del tramo, de 10 caracteres | `RN99990020` |
| `progresivaKm` | La progresiva en km, con punto decimal | `3.2` |
| `areaM2` | El área en m², con punto decimal | `0.6` |
| `estado` | Siempre `Detectado` al darlo de alta | `Detectado` |
| `fechaAlta` | La fecha y la hora del alta, en ISO 8601 con la zona | `2026-12-09T10:00:00-03:00` |
| `autorAlta` | El nombre de la cuenta de quien pidió el alta | `carga.ejemplo` |

Para generar el `id` alcanza con cualquier generador de GUID; por ejemplo, `python -c "import uuid; print(uuid.uuid4())"`.

## Ejemplo de objeto

```json
{"id": "3f2a7c10-0000-4000-8000-000000000005", "tramo": "RN99990020", "progresivaKm": 3.2, "areaM2": 0.6, "estado": "Detectado", "fechaAlta": "2026-12-09T10:00:00-03:00", "autorAlta": "carga.ejemplo"}
```

## Las reglas

- **El tramo existe:** su código está en `tramos`.
- **La progresiva está dentro del tramo:** entre `progresivaOrigenKm` y `progresivaDestinoKm`, las dos incluidas. `RN99990020` va de 0 a 12,5 km.
- **El área es mayor que cero.**
- **El estado nace `Detectado`.** Pasar a `Reparado` es otra operación, que esta skill no hace.
