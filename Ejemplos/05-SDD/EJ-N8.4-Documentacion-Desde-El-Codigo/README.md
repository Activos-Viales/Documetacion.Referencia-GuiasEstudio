# EJ-N8.4 · Contraejemplo: documentación escrita mirando el código

**Tema:** T-N8.1.1 (qué es SDD y por qué existe), guía 5, «SDD (Spec Kit)». Es un ejemplo externo (E): esta carpeta no copia nada del original, sólo dice dónde está y guarda la salida de la orden que lo lista.

**Qué muestra.** El vecino de SDD que se llama «documentación escrita mirando el código». Es una demo pública de Lab-Documentos que documenta una aplicación que ya existe sin copiar su código: fija el commit del código en `source.lock`, y cada regla de negocio tiene su ficha con anclas de la forma `ruta#Símbolo@SHA`, que una compuerta comprueba contra ese commit. Su `README.md` rotula las fichas «ficha propia, sin SDD». En la documentación escrita desde el código, el código es la referencia y el documento lo sigue; en SDD, la referencia es la spec, escrita antes.

**Dónde está.** En el repositorio público [hdcm-dev/Lab-Documentos](https://github.com/hdcm-dev/Lab-Documentos), revisión `4510b22` (4/11/2026, el último commit que toca la carpeta), carpeta `Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo/`. Lo que enseña está en la sección 7 de su `README.md`, «El caso real: RN-LOC-01 y el 60/80».

**Cómo se reproduce.** Precondición: `git`.

```bash
git clone https://github.com/hdcm-dev/Lab-Documentos.git
git -C Lab-Documentos ls-tree -r --name-only 4510b22 -- Guides/Documentacion-Tecnica/Sistema-De-Documentacion-E-Integracion/Examples/MovilidadUrbana-Mini-Demo
```

**Resultado esperado:** diez archivos, ninguno de ellos una spec. La salida y las citas comprobadas están en `SALIDA.md`.
