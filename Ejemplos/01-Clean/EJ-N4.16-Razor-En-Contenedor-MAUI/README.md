# EJ-N4.16 · Pantallas Razor dentro de una app MAUI, sin MVVM: el Framework-Concept de Lab-Documentos

**Qué demuestra.** El contraste de EJ-N4.15: la pantalla de localidades escrita en Razor, con el marcado y el estado en el mismo archivo, servida por un contenido Blazor WebAssembly dentro de un contenedor nativo MAUI que la muestra en un único `HybridWebView`. Ninguna clase hereda de `ObservableObject` ni asigna un `BindingContext`.

**Tema.** T-N4.8.2 (MVVM en MAUI, el contraste), en el capítulo de U-N4.8. Por qué no es Blazor Hybrid, aunque corra Razor dentro de MAUI, es de T-N13.3.1 (guía 7).

**De dónde sale.** No se copia: se cita en su repositorio público, con su revisión.
- Repositorio: https://github.com/hdcm-dev/Lab-Documentos
- Revisión: `19fa5b9b4edd788e3c94485f5fa160e2df16af5d`. El último commit que tocó la carpeta es `820541c` (2026-11-02).
- Carpeta: `Concepts/Framework-Concept/Demo/`: el contenedor en `src/FrameworkConcept.Shell/`, el contenido en `src/FrameworkConcept.Content/` (la pantalla, `Pages/Localidades.razor`).

**Cómo se lee** (`SALIDA.md` tiene las órdenes y lo que imprimieron):

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
cd Lab-Documentos
git checkout -q 19fa5b9
cd Concepts/Framework-Concept/Demo
grep -n 'UseMaui' src/FrameworkConcept.Shell/FrameworkConcept.Shell.csproj
grep -n 'new HybridWebView' src/FrameworkConcept.Shell/Pages/ContenidoPage.xaml.cs
sed -n '1p' src/FrameworkConcept.Content/FrameworkConcept.Content.csproj
grep -n '@code' src/FrameworkConcept.Content/Pages/Localidades.razor
git grep -n -E 'ObservableObject|BindingContext' -- .
```

**Lo que no se comprobó** (SIN VERIFICAR): que compile y corra. Su `README.md` pide, en «Qué hace falta», la imagen de compilación con el workload de Android que arma el propio ejemplo y un dispositivo Android con WebView 94 o mayor. Este ejemplo es una lectura.
