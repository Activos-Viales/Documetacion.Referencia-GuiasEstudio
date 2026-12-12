# Contrato: lo que la batería necesita del entorno

**Feature**: `002-pruebas-e2e-nuevo-tramo` | Decisiones: [research.md](../research.md) E-02, E-04, E-05, E-11, E-13

## Variables de entorno

| Variable | Formato | Ejemplo | Sin la variable |
|----------|---------|---------|-----------------|
| `E2E__Panel` | URL HTTP del panel **vista desde el navegador** | `http://panel:8080/` | cada caso: `Assert.Ignore` |
| `E2E__Navegador` | URL WebSocket del servidor de Playwright | `ws://localhost:3000/` | cada caso: `Assert.Ignore` |
| `E2E__Api` | URL HTTP de la API **vista desde la prueba** | `http://localhost:8080/` | `http://localhost:8080/` |

Una variable presente pero no interpretable como URL hace **fallar** cada caso nombrando la variable.

## Servidor de Playwright

| Aspecto | Valor |
|---------|-------|
| Imagen | `mcr.microsoft.com/playwright:v1.62.1-noble` |
| Comando | `npx -y playwright@1.62.0 run-server --port 3000 --host 0.0.0.0` |
| Cliente | `Microsoft.Playwright` 1.62.0 (por `Microsoft.Playwright.NUnit`), `Chromium.ConnectAsync` |
| Red | la del `compose.yaml`, para que el navegador vea `panel` por su nombre |

## API: lo que se usa para **preparar** (nunca para decidir si un caso pasa)

| Pedido | Para qué | Respuesta usada |
|--------|----------|-----------------|
| `POST /desarrollo/tokens` `{"usuario":"e2e.carga","rol":"carga"}` | token de la persona de carga; además es la comprobación «la API responde» (5 s) | 200 `{"token": "…"}` |
| `POST /desarrollo/tokens` `{"usuario":"e2e.consulta","rol":"consulta"}` | token de la persona de consulta | 200 `{"token": "…"}` |
| `GET /rutas/RN9999/tramos` con el token de consulta | códigos ya ocupados, para repartir códigos libres (E-13) | 200, arreglo de `{ "codigo": … }` (se ignoran los demás campos) |

El cuerpo de `/desarrollo/tokens` y la lista de tramos están documentados en el contrato de la 001,
[`specs/001-alta-tramo/contracts/openapi.yaml`](../../001-alta-tramo/contracts/openapi.yaml). La
batería los lee con `System.Text.Json` sin referenciar `Tramos.Contracts`.

## Datos que deben existir antes de correr

| Dato | Quién lo carga | Cómo |
|------|----------------|------|
| Ruta `RN9999` | quien levanta el sistema | `INSERT INTO rutas (codigo) VALUES ('RN9999');` del quickstart de la 001 (una vez por base) |

## Resultado de la corrida

| Situación | Casos E2E | `dotnet test` |
|-----------|-----------|---------------|
| Faltan `E2E__Panel` o `E2E__Navegador` | ignorados, con el motivo | sin error si el resto pasa |
| API o panel no responden | ignorados, con qué no respondió | sin error si el resto pasa |
| Sistema arriba, navegador no responde | fallidos, con el motivo | con error |
| Sistema arriba y navegador listo | ejecutados; el que no cumple, fallido con captura | con error si alguno falla |
