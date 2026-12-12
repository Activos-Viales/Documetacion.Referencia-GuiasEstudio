namespace Consola;

/// <summary>
/// El único estado del hilo: lo leen todas las superficies (lateral, hoja inferior y pantalla completa), así que
/// cambiar de superficie no crea otra conversación. Vive en el servidor, uno por circuito (Scoped), y no se guarda
/// en el navegador. No es la traza del operador: no se escribe en ningún registro.
/// </summary>
public sealed class ConversacionDeLaConsola(
    IRespondedor respondedor, CatalogoDeDestinos catalogo, OpcionesDeLaConsola opciones,
    Redactor? redactor = null, TimeProvider? reloj = null)
{
    private readonly TimeProvider reloj = reloj ?? TimeProvider.System;
    private readonly List<Turno> turnos = [];
    private CancellationTokenSource? enCurso;
    private string? borrador;

    /// <summary>Se dispara en cada cambio que la pantalla tiene que dibujar.</summary>
    public event Action? Cambio;

    public Guid Id { get; private set; } = Guid.NewGuid();
    public IReadOnlyList<Turno> Turnos => turnos;
    public OpcionesDeLaConsola Opciones => opciones;
    public bool IaEncendida => redactor is not null;
    public bool Esperando { get; private set; }
    public bool Demorada { get; private set; }
    public bool Vencida { get; private set; }

    /// <summary>El texto que se está redactando: provisional, oculto al lector y nunca la respuesta.</summary>
    public string? Borrador => borrador;

    /// <summary>Lo último que llegó, en una línea: lo que lee la región viva. Nunca el texto entero.</summary>
    public string Anuncio { get; private set; } = "";

    /// <summary>Lo que la persona había escrito, si la consulta falló: vuelve al campo.</summary>
    public string? TextoParaReponer { get; private set; }

    public EstadoDeLaConsola Estado
    {
        get
        {
            if (!opciones.Encendida) return EstadoDeLaConsola.ConsolaApagada;
            if (Vencida) return EstadoDeLaConsola.NoDisponible;
            if (borrador is not null) return EstadoDeLaConsola.Redactando;
            if (Esperando) return EstadoDeLaConsola.Pensando;
            var ultimo = turnos.LastOrDefault();
            if (ultimo is null) return EstadoDeLaConsola.Vacio;
            if (ultimo.Fallo) return EstadoDeLaConsola.Error;
            if (ultimo.Bloqueo is not null) return EstadoDeLaConsola.SinPermiso;
            if (ultimo.Opciones.Count > 0) return EstadoDeLaConsola.Aclaracion;
            return EstadoDeLaConsola.Respuesta;
        }
    }

    /// <summary>
    /// Manda una pregunta. El campo ya se vació; si algo falla, el texto vuelve (TextoParaReponer). Mientras se
    /// espera no se manda otra: no hay cola. ComoSeMuestra es lo que dice la burbuja (el rótulo de una opción elegida).
    /// </summary>
    public async Task PreguntarAsync(string texto, ContextoDePantalla? contexto, string? comoSeMuestra = null)
    {
        texto = texto.Trim();
        if (Esperando || borrador is not null || Vencida || texto.Length == 0 || texto.Length > opciones.MaximoDeCaracteres)
            return;

        var turno = new Turno { Numero = turnos.Count + 1, Pregunta = comoSeMuestra ?? texto, Hora = reloj.GetLocalNow() };
        turnos.Add(turno);
        TextoParaReponer = null;
        Esperando = true;
        Demorada = false;
        Anunciar("Buscando…");

        enCurso = new CancellationTokenSource();
        var ct = enCurso.Token;
        using var demora = new CancellationTokenSource(opciones.AvisoDeDemora, reloj);
        using var registro = demora.Token.Register(() => { Demorada = true; Anunciar("Sigue buscando…"); });
        using var corte = CancellationTokenSource.CreateLinkedTokenSource(ct);
        corte.CancelAfter(opciones.EsperaMaxima);

        Resultado resultado;
        try
        {
            resultado = await respondedor.ResponderAsync(new Consulta(texto, contexto, opciones.Rol), corte.Token);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // El corte de espera o una falla del servidor: el texto vuelve al campo y no hay destino.
            Esperando = false;
            turno.Pendiente = false;
            turno.Fallo = true;
            turno.Texto = "No pudimos responder ahora. Tu texto quedó en el campo.";
            TextoParaReponer = comoSeMuestra is null ? texto : null;
            Anunciar(turno.Texto);
            return;
        }
        catch (OperationCanceledException)
        {
            return; // nueva conversación o cierre: el turno ya no está
        }
        finally
        {
            Esperando = false;
        }

        await MostrarAsync(turno, texto, resultado, ct);
    }

    private async Task MostrarAsync(Turno turno, string pregunta, Resultado resultado, CancellationToken ct)
    {
        switch (resultado)
        {
            case NoDisponible:
                turnos.Remove(turno);
                Vencida = true;
                Anunciar("Esta conversación ya no está disponible.");
                return;

            case SinPermiso sinPermiso:
                turno.Pendiente = false;
                turno.Bloqueo = sinPermiso.Texto;
                Anunciar(sinPermiso.Texto);
                return;

            case Aclaracion aclaracion:
                turno.Pendiente = false;
                turno.Texto = aclaracion.Pregunta;
                turno.Opciones = aclaracion.Opciones;
                Anunciar("Elegí una opción.");
                return;

            case Respuesta respuesta:
                turno.Enlaces = respuesta.Destinos
                    .Select(d => catalogo.Armar(d, opciones.Rol))
                    .OfType<Enlace>()
                    .ToList();
                if (respuesta.Redactable && redactor is not null)
                    await RedactarAsync(turno, pregunta, respuesta, ct);
                else
                    turno.Texto = respuesta.Texto;
                turno.Pendiente = false;
                Anunciar(respuesta.Resumen);
                return;
        }
    }

    /// <summary>
    /// La redacción por partes. Lo provisional vive en Borrador y nunca pasa a la tarjeta: al terminar queda la versión
    /// validada o la respuesta fija, con su aviso. Detener cancela y deja la respuesta fija.
    /// </summary>
    private async Task RedactarAsync(Turno turno, string pregunta, Respuesta respuesta, CancellationToken ct)
    {
        borrador = "";
        Avisar();
        var texto = new System.Text.StringBuilder();
        try
        {
            await foreach (var parte in redactor!.RedactarAsync(pregunta, respuesta.Texto, ct))
            {
                texto.Append(parte);
                borrador = texto.ToString();
                Avisar();
            }
        }
        catch (OperationCanceledException)
        {
            borrador = null;
            turno.Texto = respuesta.Texto;
            turno.Origen = Origen.RespuestaFija;
            turno.Aviso = "Detuviste la redacción; esta es la respuesta fija.";
            return;
        }
        catch (Exception)
        {
            borrador = null;
            turno.Texto = respuesta.Texto;
            turno.Aviso = "La redacción con IA no respondió; esta es la respuesta fija.";
            return;
        }

        borrador = null;
        var redactado = texto.ToString().Trim();
        if (Redactor.EsValida(redactado, respuesta.Texto))
        {
            turno.Texto = redactado;
            turno.Origen = Origen.RedactadoConIa;
        }
        else
        {
            turno.Texto = respuesta.Texto;
            turno.Aviso = "La redacción no pasó la verificación; esta es la respuesta fija.";
        }
    }

    /// <summary>Detiene la redacción en curso. Lo provisional no queda.</summary>
    public void Detener() => enCurso?.Cancel();

    /// <summary>Empieza otra conversación: un id nuevo y el hilo vacío.</summary>
    public void Nueva()
    {
        enCurso?.Cancel();
        turnos.Clear();
        borrador = null;
        Esperando = false;
        Vencida = false;
        TextoParaReponer = null;
        Id = Guid.NewGuid();
        Anunciar("Conversación nueva.");
    }

    private void Anunciar(string texto)
    {
        Anuncio = texto;
        Avisar();
    }

    private void Avisar() => Cambio?.Invoke();
}
