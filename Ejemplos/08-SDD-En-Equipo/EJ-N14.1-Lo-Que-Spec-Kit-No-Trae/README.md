# EJ-N14.1 · Lo que Spec Kit no trae

**Qué demuestra.** Cuántas veces aparecen, en el repositorio de Spec Kit, trece términos de la gestión de un equipo («sprint», «backlog», «assign», «interview»…), y qué es cada aparición. Sirve para separar lo que el equipo encuentra en el repositorio (la spec, el plan y las tareas) de lo que tiene que armar aparte: dónde se anota el trabajo, quién toma qué y cómo se sigue.

**Tema.** T-N14.1.1, del capítulo U-N14.1 de la guía 8, «SDD en equipo».

**No hay código del caso ni datos del caso.** Es una búsqueda de texto en un repositorio público, en una etiqueta fija: con la misma etiqueta, da lo mismo cada vez. No depende de un modelo ni de un agente.

## Qué hay en la carpeta

| Archivo | Qué es |
| --- | --- |
| `cuenta.sh` | La orden: cuenta archivos y líneas por término en dos alcances, lista cada aparición y lee los dos catálogos de extensiones |
| `catalogo.py` | Lee un catálogo de extensiones (JSON) por la entrada estándar y lista las entradas que nombran alguno de los términos |
| `SALIDA.md` | La salida completa de una corrida sobre la etiqueta `v1.4.9`, qué es cada aparición y lo que la corrida no dice |

## Precondiciones

- Haber leído la guía 5, «SDD (Spec Kit)»: qué son la spec, el plan y las tareas.
- `git`, `bash` y Python 3, y conexión para clonar. No hace falta instalar Spec Kit, un agente ni un contenedor. La salida registrada se obtuvo en Linux, con git 2.47.3, GNU bash 5.2.37 y Python 3.13.5.
- En Windows hace falta una terminal con `bash`, como Git Bash o WSL. Ahí no se corrió.

## Cómo se usa

Desde esta carpeta:

```bash
git clone --branch v1.4.9 https://github.com/github/spec-kit.git
./cuenta.sh spec-kit
```

`cuenta.sh` busca con `git grep` en el árbol de la etiqueta, no en la carpeta de trabajo: un cambio local no altera la cuenta. Un segundo argumento elige otra etiqueta (`./cuenta.sh spec-kit <etiqueta>`), pero entonces la salida ya no es la de `SALIDA.md`.

## Resultado esperado

El de `SALIDA.md`: una tabla con la cantidad de archivos y de líneas por término, en los dos alcances, y el término de control, `spec-driven`, con más de cero. Si el control diera cero, la búsqueda estaría mal armada y los ceros de los demás términos no dirían nada.

## Lo que este ejemplo no muestra

Qué hace una extensión comunitaria ni si funciona: de las que nombran estos términos sólo se lee su entrada en el catálogo, no su código. Tampoco busca sinónimos ni otros idiomas, y sus ceros valen para el alcance que se indica.
