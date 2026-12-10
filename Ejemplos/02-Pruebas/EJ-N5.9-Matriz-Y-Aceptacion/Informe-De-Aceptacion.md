# Informe de pruebas de aceptación

Generado por `src/EJ-N5.9.Informe` desde la matriz y los resultados de la corrida: no se edita a mano.

## 1. Datos de la corrida

- **Compromiso:** HC-2 y HC-5 del caso de estudio (ILUSTRATIVO).
- **Versión del código:** a9d26fc, con cambios locales sin commit.
- **Entorno:** SDK 10.0.403; base: postgis/postgis:18-3.7.
- **Fecha:** 2026-12-09 23:35 UTC.
- **Suites leídas:** N4.11-WebAPI, N4.11-Domain, N5.9-Aceptacion, N4.11-Application; 102 resultados.

## 2. Resultado por historia

| Historia | Criterios | Cumplen | Veredicto | Lo que falta |
| --- | --- | --- | --- | --- |
| HC-2 | 6 | 6 | aceptada | — |
| HC-5 | 4 | 4 | aceptada | — |

## 3. Criterio por criterio

**HC-2.1 · cumple.** Dado que la ruta RN9999 existe y el código RN99990040 no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-201 | integración: API y PostGIS | parte: no mira lo consultado | `N4.11-WebAPI` · `Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200` | 1 pasó |
| TC-201 | unitaria: Application | parte: no consulta lo guardado | `N4.11-Application` · `El_alta_valida_guarda_el_tramo_confirma_una_vez_y_devuelve_su_id` | 1 pasó |
| TC-201 | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta` | 1 pasó |

**HC-2.2 · cumple.** Dado que RN99990040 ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-202 | integración: API y PostGIS | todo | `N4.11-WebAPI` · `El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso` | 1 pasó |
| TC-202 | unitaria: Application | todo | `N4.11-Application` · `El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada` | 1 pasó |

**HC-2.3 · cumple.** Dado un código que no respeta el formato, como RX12, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-203 | unitaria: Domain | parte: no mira el mensaje | `N4.11-Domain` · `Un_codigo_con_otro_formato_se_rechaza` ("RX12") | 1 pasó |
| TC-203 | integración: API y PostGIS | parte: no mira el mensaje | `N4.11-WebAPI` · `Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio` | 1 pasó |
| TC-203 | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado` | 1 pasó |

**HC-2.4 · cumple.** Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-204 | integración: API y PostGIS | parte: no prueba el destino igual al origen | `N4.11-WebAPI` · `Destino_menor_que_el_origen_422_lo_rechaza_el_dominio` | 1 pasó |
| TC-204 | unitaria: Domain | parte: no prueba el destino igual al origen | `N4.11-Domain` · `Crear_con_el_destino_antes_del_origen_se_rechaza` (12.5) | 1 pasó |
| TC-205 | unitaria: Domain | todo | `N4.11-Domain` · `Crear_con_el_destino_antes_del_origen_se_rechaza` (10.0) | 1 pasó |

**HC-2.5 · cumple.** Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-206 | integración: API y PostGIS | parte: no mira que no se guardó nada | `N4.11-WebAPI` · `Falta_un_dato_400_sin_llegar_a_la_accion` | 1 pasó |
| TC-206 | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada` (TC-206) | 1 pasó |
| TC-207 | integración: API y PostGIS | parte: no mira que no se guardó nada | `N4.11-WebAPI` · `Una_superficie_fuera_del_catalogo_400` | 2 pasó |
| TC-207 | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada` (TC-207) | 1 pasó |

**HC-2.6 · cumple.** Dado un código cuya ruta no existe, como RN12340010, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-208 | integración: API y PostGIS | todo | `N4.11-WebAPI` · `Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir` | 1 pasó |
| TC-208 | unitaria: Application | todo | `N4.11-Application` · `El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada` | 1 pasó |

**HC-5.1 · cumple.** Dado el tramo RN99990020, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-501 | integración: API y PostGIS | todo | `N4.11-WebAPI` · `Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo` | 1 pasó |
| TC-501 | unitaria: Application | todo | `N4.11-Application` · `El_alta_valida_guarda_el_bacheo_detectado_en_su_tramo_y_confirma_una_vez` | 1 pasó |
| TC-501 | unitaria: Domain | parte: crea el bacheo, no lo registra | `N4.11-Domain` · `El_bacheo_del_conjunto_de_ejemplo_nace_detectado_y_colgado_de_su_tramo` | 1 pasó |

**HC-5.2 · cumple.** Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-502 | integración: API y PostGIS | parte: no mira entre qué progresivas | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("13") | 1 pasó |
| TC-502 | unitaria: Domain | parte: no mira el mensaje | `N4.11-Domain` · `Un_bacheo_fuera_del_tramo_se_rechaza` (13) | 1 pasó |
| TC-502 | unitaria: Application | parte: no mira el mensaje | `N4.11-Application` · `Una_regla_del_bacheo_rota_no_guarda_ni_confirma` ("ProgresivaKm") | 1 pasó |
| TC-502 | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas` | 1 pasó |

**HC-5.3 · cumple.** Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-503 | integración: API y PostGIS | parte: no prueba un área negativa | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("0","areaM2") | 1 pasó |
| TC-504 | unitaria: Domain | todo | `N4.11-Domain` · `Un_area_que_no_es_mayor_que_cero_se_rechaza_al_crear_y_al_corregir` | 2 pasó |

**HC-5.4 · cumple.** Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

| Caso | Nivel | Cubre | Prueba | Resultado |
| --- | --- | --- | --- | --- |
| TC-505 | integración: API y PostGIS | todo | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("RN99990099") | 1 pasó |
| TC-505 | unitaria: Application | todo | `N4.11-Application` · `Un_tramo_que_no_existe_o_mal_escrito_se_rechaza_nombrando_el_tramo_y_no_se_guarda` | 2 pasó |

## 4. Lo que este informe no dice

- Que la historia esté terminada: la aceptación es uno de los puntos de la definición de terminado (`Definicion-De-Terminado.md`).
- Lo que no está en la matriz: un criterio sin caso no aparece aquí como fallido, sino como «sin caso».
- La usabilidad: el apartado de usabilidad del informe es otro ejemplo (EJ-N5.10).

## 5. Conformidad

| Quién | Papel | Fecha | Firma |
| --- | --- | --- | --- |
| | Ejecutó las pruebas | | |
| | Validó el criterio de cierre | | |
