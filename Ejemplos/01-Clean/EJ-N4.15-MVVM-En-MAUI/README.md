# EJ-N4.15 · Una pantalla MAUI con MVVM: el ABM de localidades del laboratorio Lab-E2E.WebBlazor

**Qué demuestra.** La pantalla de localidades de una app MAUI escrita con MVVM: la página XAML declara el tipo de su ViewModel (`x:DataType`), lo recibe por inyección y lo pone como contexto de enlace; el ViewModel guarda el texto buscado, la provincia, la lista visible y el estado de la lista, y expone los comandos. No es el caso vial: es un caso de movilidad urbana.

**Tema.** T-N4.8.2 (MVVM en MAUI), en el capítulo de U-N4.8. Su contraste, la misma pantalla en Razor dentro de MAUI, es EJ-N4.16.

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-E2E.WebBlazor
- Revisión: `1f02f402054f8b256489e875e10879852dcfc16d`.
- Carpeta: `src/MovilidadUrbana.MAUI/`: las páginas en `Pages/`, los ViewModels en `Presentation/Localidades/` y `Presentation/Encuestas/`, el estado de la lista en `Presentation/ListState.cs` y el registro en `MauiProgram.cs`.

**Cómo se lee** (`SALIDA.md` tiene las órdenes y lo que imprimieron):

```bash
git clone https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
cd Lab-E2E.WebBlazor
git checkout -q 1f02f40
cd src/MovilidadUrbana.MAUI
ls Pages Presentation Presentation/Localidades
cat -n Pages/LocalidadesPage.xaml | sed -n '6p;14p;20p;30p;32p;62,64p;69p;84p'
cat -n Pages/LocalidadesPage.xaml.cs | sed -n '9,13p'
```

**Lo que no se comprobó** (SIN VERIFICAR): que compile y corra. El proyecto apunta a `net10.0-android` con `<UseMaui>true</UseMaui>`, y pide el workload de .NET MAUI y el SDK de Android, que la imagen `mcr.microsoft.com/dotnet/sdk:10.0.403` no trae. La versión de MAUI la pone el workload (`$(MauiVersion)`). Este ejemplo es una lectura: ninguna línea de `SALIDA.md` sale de una app corriendo.
