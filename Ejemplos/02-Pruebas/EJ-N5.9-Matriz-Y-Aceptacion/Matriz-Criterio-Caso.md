# Matriz criterio → caso

Generada por `src/EJ-N5.9.Informe` desde `criterios.psv` y `matriz.psv`: no se edita a mano. Se lee en las dos direcciones: de criterio a caso (¿qué quedó sin cubrir?) y de caso a criterio (¿qué se rompe si cambio esta regla?).

| Criterio | Casos | Niveles | Cobertura |
| --- | --- | --- | --- |
| HC-2.1 | TC-201 | integración: API y PostGIS, unitaria: Application | cubierto |
| HC-2.2 | TC-202 | integración: API y PostGIS, unitaria: Application | cubierto |
| HC-2.3 | TC-203 | unitaria: Domain, integración: API y PostGIS | cubierto |
| HC-2.4 | TC-204, TC-205 | integración: API y PostGIS, unitaria: Domain | cubierto |
| HC-2.5 | TC-206, TC-207 | integración: API y PostGIS | cubierto |
| HC-2.6 | TC-208 | integración: API y PostGIS, unitaria: Application | cubierto |
| HC-5.1 | TC-501 | integración: API y PostGIS, unitaria: Application, unitaria: Domain | cubierto |
| HC-5.2 | TC-502 | integración: API y PostGIS, unitaria: Domain, unitaria: Application | cubierto |
| HC-5.3 | TC-503, TC-504 | integración: API y PostGIS, unitaria: Domain | cubierto |
| HC-5.4 | TC-505 | integración: API y PostGIS, unitaria: Application | cubierto |

## HC-2

**HC-2.1.** Dado que la ruta RN9999 existe y el código RN99990040 no está usado, cuando doy de alta ese tramo, pavimentado, de 20 a 31,5 km, entonces queda registrado y puedo consultarlo.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-201 | el alta válida responde 201 y la consulta de esa ubicación responde 200 | integración: API y PostGIS | parte: no mira lo consultado | `N4.11-WebAPI` · `Alta_valida_201_con_la_ubicacion_y_la_consulta_de_esa_ubicacion_200` |
| TC-201 | el caso de uso guarda el tramo, confirma una vez y devuelve su id | unitaria: Application | parte: no consulta lo guardado | `N4.11-Application` · `El_alta_valida_guarda_el_tramo_confirma_una_vez_y_devuelve_su_id` |
| TC-201 | 201, y la consulta de esa ubicación devuelve el código, la superficie y las progresivas del alta | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC201_El_alta_valida_queda_registrada_y_la_consulta_devuelve_lo_dado_de_alta` |

**HC-2.2.** Dado que RN99990040 ya existe, cuando intento darlo de alta otra vez, entonces el sistema lo rechaza y dice que el código ya existe.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-202 | el mismo código otra vez: 422 con «Ya existe un tramo con el código RN99990040.» y un solo tramo en la base | integración: API y PostGIS | todo | `N4.11-WebAPI` · `El_mismo_codigo_otra_vez_422_lo_rechaza_el_caso_de_uso` |
| TC-202 | el caso de uso rechaza el código repetido y no guarda | unitaria: Application | todo | `N4.11-Application` · `El_alta_con_un_codigo_que_ya_existe_se_rechaza_y_no_guarda_nada` |

**HC-2.3.** Dado un código que no respeta el formato, como RX12, cuando intento el alta, entonces el sistema lo rechaza y dice cuál es el formato esperado.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-203 | RX12: el dominio lo rechaza | unitaria: Domain | parte: no mira el mensaje | `N4.11-Domain` · `Un_codigo_con_otro_formato_se_rechaza` ("RX12") |
| TC-203 | RX12: la API responde 422 | integración: API y PostGIS | parte: no mira el mensaje | `N4.11-WebAPI` · `Un_codigo_con_otro_formato_422_lo_rechaza_el_dominio` |
| TC-203 | RX12: 422 y el mensaje dice el formato esperado (RN, RH o RI) | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC203_Un_codigo_con_otro_formato_se_rechaza_diciendo_el_formato_esperado` |

**HC-2.4.** Dada una progresiva de destino igual o menor que la de origen, cuando intento el alta, entonces el sistema la rechaza.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-204 | destino menor que el origen: 422 y nada en la base | integración: API y PostGIS | parte: no prueba el destino igual al origen | `N4.11-WebAPI` · `Destino_menor_que_el_origen_422_lo_rechaza_el_dominio` |
| TC-204 | destino menor que el origen (20 → 12,5): el dominio lo rechaza | unitaria: Domain | parte: no prueba el destino igual al origen | `N4.11-Domain` · `Crear_con_el_destino_antes_del_origen_se_rechaza` (12.5) |
| TC-205 | destino igual al origen (10 → 10), el borde: el dominio lo rechaza | unitaria: Domain | todo | `N4.11-Domain` · `Crear_con_el_destino_antes_del_origen_se_rechaza` (10.0) |

**HC-2.5.** Dado un pedido al que le falta un dato, o con una superficie que no está en el catálogo, cuando intento el alta, entonces el sistema lo rechaza sin guardar nada.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-206 | falta la progresiva de destino: 400 | integración: API y PostGIS | parte: no mira que no se guardó nada | `N4.11-WebAPI` · `Falta_un_dato_400_sin_llegar_a_la_accion` |
| TC-206 | falta la progresiva de destino: 400 y ningún tramo RN99990040 en la base | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada` (TC-206) |
| TC-207 | superficie fuera del catálogo (Ripio, pavimentada): 400 | integración: API y PostGIS | parte: no mira que no se guardó nada | `N4.11-WebAPI` · `Una_superficie_fuera_del_catalogo_400` |
| TC-207 | superficie Ripio: 400 y ningún tramo RN99990040 en la base | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `Un_pedido_incompleto_o_fuera_del_catalogo_se_rechaza_sin_guardar_nada` (TC-207) |

**HC-2.6.** Dado un código cuya ruta no existe, como RN12340010, cuando intento el alta, entonces el sistema lo rechaza como una regla más del alta, igual que el código repetido.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-208 | RN12340010: 422 con «La ruta RN1234 no existe.» y nada en la base | integración: API y PostGIS | todo | `N4.11-WebAPI` · `Una_ruta_que_no_existe_422_lo_rechaza_el_caso_de_uso_sin_escribir` |
| TC-208 | el caso de uso rechaza la ruta que no existe y no guarda | unitaria: Application | todo | `N4.11-Application` · `El_alta_en_una_ruta_que_no_existe_se_rechaza_y_no_guarda_nada` |

## HC-5

**HC-5.1.** Dado el tramo RN99990020, de 0 a 12,5 km, cuando doy de alta un bacheo en el km 3,25 con 1,80 m², entonces queda registrado como detectado y colgado de ese tramo.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-501 | el alta válida responde 201 y la consulta lo muestra detectado en RN99990020 | integración: API y PostGIS | todo | `N4.11-WebAPI` · `Alta_valida_201_y_la_consulta_lo_muestra_detectado_en_su_tramo` |
| TC-501 | el caso de uso guarda el bacheo detectado en su tramo y confirma una vez | unitaria: Application | todo | `N4.11-Application` · `El_alta_valida_guarda_el_bacheo_detectado_en_su_tramo_y_confirma_una_vez` |
| TC-501 | el bacheo del conjunto de ejemplo nace detectado y colgado de su tramo | unitaria: Domain | parte: crea el bacheo, no lo registra | `N4.11-Domain` · `El_bacheo_del_conjunto_de_ejemplo_nace_detectado_y_colgado_de_su_tramo` |

**HC-5.2.** Dada una progresiva fuera del tramo, como el km 13, cuando intento el alta, entonces el sistema la rechaza y dice entre qué progresivas tiene que estar.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-502 | km 13: 422 con el dato progresivaKm y un mensaje que empieza «… entre » | integración: API y PostGIS | parte: no mira entre qué progresivas | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("13") |
| TC-502 | km 13: el dominio lo rechaza | unitaria: Domain | parte: no mira el mensaje | `N4.11-Domain` · `Un_bacheo_fuera_del_tramo_se_rechaza` (13) |
| TC-502 | km 13: el caso de uso no guarda ni confirma | unitaria: Application | parte: no mira el mensaje | `N4.11-Application` · `Una_regla_del_bacheo_rota_no_guarda_ni_confirma` ("ProgresivaKm") |
| TC-502 | km 13: 422 y el mensaje dice las dos progresivas del tramo (0 y 12,5) | integración: API y PostGIS | todo | `N5.9-Aceptacion` · `TC502_Una_progresiva_fuera_del_tramo_se_rechaza_diciendo_entre_que_progresivas` |

**HC-5.3.** Dada un área de cero o negativa, cuando intento el alta, entonces el sistema la rechaza.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-503 | área 0: 422 con el dato areaM2 y nada en la base | integración: API y PostGIS | parte: no prueba un área negativa | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("0","areaM2") |
| TC-504 | área 0 y área -1: el dominio las rechaza, al crear y al corregir | unitaria: Domain | todo | `N4.11-Domain` · `Un_area_que_no_es_mayor_que_cero_se_rechaza_al_crear_y_al_corregir` |

**HC-5.4.** Dado un tramo que no existe, cuando intento el alta, entonces el sistema la rechaza.

| Caso | Qué verifica | Nivel | Cubre | Prueba |
| --- | --- | --- | --- | --- |
| TC-505 | RN99990099: 422 con «No existe el tramo RN99990099.» y nada en la base | integración: API y PostGIS | todo | `N4.11-WebAPI` · `Una_regla_del_centro_rota_422_con_el_dato_y_sin_escribir` ("RN99990099") |
| TC-505 | el caso de uso rechaza el tramo que no existe, o mal escrito, nombrándolo, y no guarda | unitaria: Application | todo | `N4.11-Application` · `Un_tramo_que_no_existe_o_mal_escrito_se_rechaza_nombrando_el_tramo_y_no_se_guarda` |
