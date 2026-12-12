# Relevamiento de tramos viales · repositorio del caso

El repositorio del caso de estudio de las guías: el punto de partida que los tres practicantes clonan.

## Cómo empezar

1. Copiá `.env.example` a `.env` y completá `POSTGRES_PASSWORD` con una clave tuya. `.env` no se versiona.
2. Compilá: `dotnet build src/Viales.Consola`. El SDK lo fija `global.json`.

## Qué declara este repositorio

- `LICENSE`: la licencia del código (MIT).
- `AUTHORS.md`: quiénes aportan.
- `THIRD-PARTY-NOTICES.md`: los componentes de terceros y su licencia.
- `.gitignore`: lo que no entra (secretos, compilados).
- `.env.example`: qué variables hacen falta, sin sus valores.
