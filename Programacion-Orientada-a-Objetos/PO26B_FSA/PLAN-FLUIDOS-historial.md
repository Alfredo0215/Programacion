# Historial del plan de fluidos (fases cerradas)

Archivado el 2026-11-25 desde `PLAN-FLUIDOS.md`, sin cambios en el texto. Sirve para entender por qué se decidió algo; lo vigente está en `PLAN-FLUIDOS.md`. Las referencias a "Notas", "Decisiones" o "Registro" de estas secciones apuntan a este archivo.

## Fase 0: Validación  [x] 2026-11-25
**Objetivo:** medir el coste real del solucionador y su comportamiento numérico en este equipo antes de construir la interfaz encima.
**Entregable demostrable:** al abrir `PnlProyectoFIA`, un chorro fijo de tinta entra por la izquierda y se mueve. Una etiqueta muestra los ticks, los ticks/s y los ms de paso + dibujo. Las Notas tienen la tabla de mediciones.
**Escribe:** Claude. Alfredo hace los pasos del diseñador.
**Decisiones:**
- [Firme] Para medir hay que escribir el solucionador mínimo, así que esta Fase 0 sí incluye código real (el núcleo de `CFluido`). No es un prototipo para tirar.
- [Firme] Los ms miden el **coste de cálculo** del equipo, no el tiempo de la simulación, que sigue en ticks. En la Fase 1, los ms y los ticks/s de la etiqueta pasan a mostrarse solo si una constante `bool` está activada (apagada por defecto), porque la lista previa de la Fase 4 los vuelve a necesitar.
- [Firme] **Cambio de tamaño del panel.** La cuadrícula Nx×Ny se fija al crear `CFluido` y no cambia. Su proporción sale del tamaño de diseño de **`PbxFluido`** (no del panel, 910×379, al que le quitan altura `LblFluido` y `FlpControlesFluido`): Alfredo lo anota tras los pasos del diseñador y se guarda como constante. Filas = redondeo(columnas × alto / ancho). `FlpControlesFluido` tiene altura fija desde la Fase 0 para que ese tamaño no cambie en la Fase 1. Se usa una constante y no el `ClientSize` en ejecución porque este depende de si la ventana ya está maximizada y del escalado; si la constante queda vieja, solo se ensanchan las franjas, sin deformar nada. Al dibujar se escala al mayor rectángulo con su misma proporción que cabe en `PbxFluido`, centrado; el resto queda en el color de fondo (*letterbox*). Así maximizar o cambiar de resolución no deforma el fluido. `CVistaFluido` expone ese rectángulo para que la Fase 1 lo use en `PantallaACelda`.
- [Validar en Fase 0] **Escena de prueba.** Caja cerrada, disipación 0, sin fuentes después del tick 0. Dos campos, siempre los mismos, para que cada medición se repita sobre el mismo caso con la misma N y la Fase 5 se pueda comparar. Entre N distintas, la escena ocupa la misma fracción de la caja, pero gira a otro ritmo (V está en celdas/tick y R crece con N), así que la tinta y el pulso solo se comparan con la misma N; r no se ve afectado, porque es un cociente:
  - **Vórtice suave** (tinta, pulso y Fase 5): velocidad tangencial v_θ(ρ) = V · s · e^((1 − s²)/2), con s = ρ / R y ρ la distancia al centro de la caja. Su máximo es exactamente V en ρ = R y tiende a 0 sin saltos, hacia el centro y hacia fuera. Tinta 1 solo en la mitad superior del disco ρ ≤ R, para que girar la transporte de verdad.
  - **Fuente radial** (solo r): (u, v) = A · (x − xc, y − yc) · e^(−ρ²/R²), con A = V · √2 · e^(1/2) / R. Su rapidez A·ρ·e^(−ρ²/R²) tiene el máximo en ρ = R/√2 (no en R, a diferencia del vórtice), y ese máximo vale V. Tiene divergencia en todo el disco, que es lo que la proyección debe quitar.
  - R = máx(3, redondeo(Ny / 8)) celdas, para que el vórtice ocupe la misma fracción de la caja con cualquier N y no roce las paredes (con ~23 filas, un R = 6 fijo las rozaría; cifra estimada, se confirma con el `Size` de `PbxFluido`). V = 1.5 celdas/tick (número de Courant: celdas que avanza el fluido por tick). **Unidades:** la velocidad se guarda en celdas por unidad de tiempo y el desplazamiento de un tick es u·`dt` celdas; la escena fija el **producto** V·`dt` = 1.5, así que si un test cambia `dt`, la velocidad de la escena se divide entre ese `dt`. El número de Courant que se mide es máx|u|·`dt`. R y V son hipótesis, del orden de un arrastre rápido; V se confirma en la Fase 1 con el tope de fuerza.
  - Descartado: un disco con rotación rígida. El salto de velocidad en su borde crea una divergencia y un pico de vorticidad artificiales, que falsean r y el pulso, y su tinta uniforme apenas cambia al girar.
- [Firme] **La disipación se aplica solo a la tinta.** La velocidad no lleva amortiguación propia: la advección ya apaga los remolinos (ver la fila "sin difusión" del Registro), y lo que se satura en la demo es la tinta.
- [Validar en Fase 0] **N y k.** Criterio fijado antes de medir: se elige la cuadrícula más ancha de {64, 96, 128, 160} columnas (filas según la proporción de `PbxFluido`) que cumpla **a la vez** el tiempo y r. Primero se descartan las combinaciones que no cumplen **r ≤ 0.2**: ese cálculo sale del test de diagnóstico (ver la tolerancia del test de proyección). Para cada N se queda el k más bajo de {20, 40} que cumple r. El tiempo se comprueba **a mano, sin barrido automático**: el tamaño de la cuadrícula es una constante en `MesaDePracticas4.cs`, se empieza por la N más ancha que pasó r (lo probable es 160) y Alfredo abre el panel. Cumple si los **ticks/s con carga son ≥ 90 % de los ticks/s sin carga** (mismo `Interval`), el **máximo de ms paso + dibujo es ≤ 10 ms** y no se ven tirones, con `NearestNeighbor`, el panel maximizado y Release + Ctrl+F5. El criterio usa el total por tick; `LblFluido` muestra además el paso y el dibujo por separado, solo para saber qué parte arreglar. **Revisado tras medir (ver Registro, "Tope de 10 ms en la pantalla de la demo"):** en la Fase 0 bastan los ticks/s ≥ 90 % y que no se vean tirones en el monitor de Alfredo; el máximo ≤ 10 ms se comprueba en la pantalla de la demo (lista previa de la Fase 4), y si no se cumple, la demo se hace sin maximizar. Si no cumple **y domina el paso**, Claude baja la constante a la siguiente N y se repite. Si **domina el dibujo**, bajar N no sirve: el coste del dibujo depende de los píxeles de pantalla (agrandar el `Bitmap` a la ventana maximizada, más la copia del doble búfer de `PictureBox`), no de N; se para y se decide en el punto de revisión. Lo más probable es que 160 cumpla a la primera en el paso (estimación del solucionador: ~10 000 celdas × 40 iteraciones ≈ 1-2 ms por tick; sin medir); el coste del dibujo no está estimado. Por eso no compensa automatizar la búsqueda. Las cifras son hipótesis de partida. r entra en el criterio porque depende de N por dos efectos opuestos: Gauss-Seidel converge peor cuanto mayor es la cuadrícula (con el mismo k, peor r), pero con N mayor R crece, el campo queda más suave en celdas y el piso de discretización baja (mejor r). No se sabe cuál gana: lo dice el diagnóstico. Los ticks/s miden el ritmo que verá el público: el ratón no se retrasa aunque el tick vaya justo (Windows entrega la entrada antes que `WM_PAINT` y `WM_TIMER`, y `WM_TIMER` no se acumula), pero si el trabajo pasa del periodo del reloj los ticks/s caen. Esa caída es un salto, no una bajada gradual (inferencia sobre `SetTimer`): mientras el tick dura menos de ~15.6 ms se mantienen ~64 ticks/s, y si lo pasa, el siguiente disparo cae en el múltiplo siguiente (~32 ticks/s). Por eso el criterio de ticks/s por sí solo no deja margen: un tick de 14 ms lo aprueba y puede caer a la mitad el día de la demo. El tope de 10 ms en el máximo es ese margen. Si ni 64 columnas con k = 20 cumple el tiempo por culpa del paso → cambio de plan: Jacobi o rojo-negro con `Parallel.For` (ningún hilo toca controles). Si ninguna combinación cumple r → se mira el piso antes de nada (decisión de SOR).
- [Firme] **Ticks/s sin carga.** Una constante `bool` temporal en `MesaDePracticas4.cs` hace que el `Tick` solo cuente ticks, sin `Paso()` ni `Refresh()`. Alfredo abre el panel ~10 s con ella activada, anota los ticks/s y se desactiva. Se retira en la Fase 1.
- [Firme] **Contenido de `LblFluido` en la Fase 0:** "Ticks: N · ticks/s: X · ms paso: media / máx · ms dibujo: media / máx · ms total: media / máx", con la media y el máximo de los últimos 60 ticks. El total es la suma de paso y dibujo **en cada tick** (su máximo no es la suma de los dos máximos). Los ticks/s se calculan con un `Stopwatch` sobre esos mismos 60 ticks. Se actualiza una vez por segundo para que se pueda leer. **Lectura que cuenta:** se ignoran los primeros 3 s (el código se está compilando con JIT y el máximo sale alto); de ahí en adelante se anota la peor lectura de máximo y la de ticks/s más baja.
- [Validar en Fase 0] **SOR como primer recurso si r falla.** Gauss-Seidel con sobre-relajación: p ← (1 − ω)·p + ω·(valor nuevo de Gauss-Seidel), con ω = 1.7 como hipótesis (ω entre 1 y 2; ω = 1 es Gauss-Seidel normal). Cambia una línea de `Proyectar` y cuesta lo mismo por iteración, pero suele converger bastante más rápido. **SOR solo ayuda si el fallo es de convergencia**, así que la decisión se toma con el piso de esa N (fila con k = 2000, ver la tolerancia del test de proyección):
  - r con k = 40 claramente por encima del piso → el fallo es de convergencia: SOR tiene sentido.
  - r ≈ piso, o piso > 0.2 → el fallo es de discretización (la divergencia usa diferencias centrales anchas y la presión el Laplaciano compacto de 5 puntos; aunque la presión fuera exacta, queda divergencia). SOR no lo baja. Opciones, en este orden: escena más suave (R mayor), revisar el umbral 0.2 con Alfredo y registrarlo, MAC ("Después del MVP").
- [Firme] **Configuración de la demo:** Release + Ctrl+F5 (aceptado por Alfredo). No se mide Debug + F5: solo serviría para poder usar F5, y eso no aporta nada a la demo.
- [Validar en Fase 0, a la vista] **Interpolación del dibujo.** N y k se eligen con `NearestNeighbor`, que es la opción por defecto y la de reserva. Al cerrar la fase, Alfredo prueba `Bilinear` con la combinación elegida: se queda si se ve mejor y sigue cumpliéndose el criterio de tiempo revisado (≥ 90 % de los ticks/s sin carga y sin tirones, leído en `LblFluido`; el máximo ≤ 10 ms se comprueba en la pantalla de la demo, ver Registro "Tope de 10 ms en la pantalla de la demo"). Con `NearestNeighbor` el máximo maximizado ya es 10-14.5 ms, así que exigir ≤ 10 ms aquí descartaría `Bilinear` siempre. Es una decisión de aspecto; los ms solo se miran para no perder el margen.
- [Validar en Fase 0] **Tolerancia del test de proyección.** r es un cálculo determinista: no depende del equipo. Se calcula en `CFluidoTests.Diagnostico_PorCombinacion` (`[TestCategory("Diagnostico")]`). Ese test recorre las 8 combinaciones N×k, sin SOR y con SOR (16 filas), más una fila de **piso** por cada N (k = 2000, sin SOR: 4 filas) y una fila de **comprobación del piso** para la N más ancha (k = 4000, sin SOR), y escribe `diagnostico.txt` en la carpeta de salida de los tests. El piso es el r que queda cuando Gauss-Seidel ya casi convergió: lo que no baja con más iteraciones es error de discretización, no de convergencia. Que k = 2000 baste es una inferencia (Gauss-Seidel corrige muy despacio los errores de onda larga, pero esos dejan poca divergencia): si el r con k = 4000 difiere en más de un 5 % del de k = 2000, el piso no es fiable y la decisión de SOR se toma con la fila de 4000. En la misma pasada mide la tinta, el pulso y la velocidad máxima con chorro (decisiones de abajo), que tampoco dependen del equipo. No falla nunca: solo mide. Como es lento, las ejecuciones normales de "Hecho siempre incluye" lo excluyen con `dotnet test PO26B_FSA.Tests\PO26B_FSA.Tests.csproj --no-build --filter "TestCategory!=Diagnostico"`, y se lanza aparte con `--filter "TestCategory=Diagnostico"`. Se ejecuta **después** de los pasos del diseñador (necesita Ny, que sale del `Size` de `PbxFluido`) y **antes** de la prueba de tiempo, así que la decisión de SOR queda tomada antes de medir el tiempo. Se mide el cociente r = máx|div después| / máx|div antes| en las **celdas interiores** (de 1 a Nx y de 1 a Ny; en el borde, un máximo lo decidiría una sola celda pegada a la pared) en cada combinación N×k (para el criterio de N y k), sobre la fuente radial antes de proyectar y con la misma fórmula de divergencia que usa `Proyectar`. El umbral del test será 2·r, con el r de la combinación elegida: con valores en el centro de las celdas r no tiene un valor esperado previo, así que 2·r detecta que el código empeora, y el límite absoluto es r ≤ 0.2 (ver Resumen); por eso el umbral nunca pasa de 0.4. Un `Proyectar` que no hace nada da r ≈ 1 y falla.
- [Validar en Fase 0] **Tinta total.** Límite fijado antes de medir: con el vórtice suave, 200 ticks, la suma de tinta en las **celdas interiores** (de 1 a Nx y de 1 a Ny; las de borde son copias de su vecina y contarían doble) varía **≤ 5 %**. El test usa ese 5 % fijo, no lo medido (un umbral sacado del propio resultado aprobaría cualquier cosa). Se anota la variación real; si supera el 5 % es un hallazgo que se investiga, no un umbral nuevo. **Salida fijada antes de medir** (para que la fase no se atasque: "Hecho siempre incluye" exige tests en verde): hasta 30 min buscando un error (orden de los pasos de `Paso()`, regla de bordes de la tinta, i/j cambiados, retroceso de la advección recortado a la caja). Si aparece, se corrige y se vuelve a medir. Si no, se acepta la cifra como propiedad del método (la advección semi-lagrangiana no conserva la masa), se registra en el Registro de decisiones con la cifra medida, y el test pasa a ese límite redondeado al entero superior. Es una decisión registrada y revisada por Alfredo, no un umbral automático.
- [Validar en Fase 0] **Disipación de los remolinos (pulso).** Se mide en `Diagnostico_PorCombinacion` para cada combinación que cumple r, y se lee la fila de la N y la k elegidas. Se usa el vórtice suave (su perfil sin saltos pone el máximo en el núcleo, no en un borde artificial): se cuentan los ticks hasta que el máximo de |vorticidad| en las celdas interiores, sin el anillo de borde (ahí la regla de paredes da valores artificiales), baja al 10 % de su pico. Tope: 2000 ticks; si no ha bajado, se anota "> 2000". Si son **< 120 ticks** (hipótesis: unos 2 s a ~60 ticks/s) → la Fase 5 pasa a ser requisito y se hace antes que la Fase 3.
- [Validar en Fase 0] **Velocidad máxima con el chorro continuo.** En la caja cerrada, el chorro añade fuerza en cada tick y la velocidad no tiene amortiguación. En `Diagnostico_PorCombinacion`, para cada combinación que cumple r, se anota el máx|velocidad|·`dt` (en celdas/tick, el número de Courant) en las celdas interiores cada 100 ticks, durante 2000 ticks de chorro. Hipótesis: se estabiliza en **≤ 3 celdas/tick** (2 × V). Si sube sin parar o pasa de 3, en este orden: bajar la fuerza del chorro; si no basta, amortiguar la velocidad multiplicándola por un factor menor que 1 en cada tick, **solo mientras hay chorro o arrastre**, para no alterar la medición del pulso.
- [Validar en Fase 0] **`Interval`.** Se fija `Interval = 15`. Hipótesis: el Timer de WinForms dispara en múltiplos del reloj de Windows (~15.6 ms), así que 15 da ~64 ticks/s, 16 redondearía a ~31 ms (~32 ticks/s) y un valor menor que 15 no va más rápido, porque el reloj es el mínimo. Por eso no hay un `Interval` alternativo que probar. Si los ticks/s sin carga con 15 salen por debajo de 60, la causa no es el `Interval`: se anotan los programas abiertos, se cierran los que no hagan falta y se repite la medición.
**Tareas:**
- *Alfredo, en el diseñador de `MesaDePracticas4`* (estilo de los controles: igual que el acuario; mira las propiedades de `PbxAcuario` y `LblEstadisticas`):
  1. Dentro de `PnlProyectoFIA`, agrega un `Label` llamado `LblFluido`, `Dock = Top`.
  2. Selecciona `BtnIniciarPausar` y anota en Propiedades su `Size` (el alto) y su `Margin` (arriba y abajo; por defecto 3 y 3). Agrega un `FlowLayoutPanel` llamado `FlpControlesFluido`, `Dock = Bottom`, `AutoSize = False`, vacío por ahora. En `Size`, pon de alto: alto del botón + `Margin` de arriba + `Margin` de abajo (así mide lo mismo vacío que con los botones de la Fase 1).
  3. Agrega un `PictureBox` llamado `PbxFluido`, `Dock = Fill`, `BackColor` `245; 244; 238`. Clic derecho → Traer al frente.
  4. Desde el Cuadro de herramientas, agrega un `Timer` llamado `TmrFluido`, `Interval = 15`, `Enabled = False`.
  5. Ver → Otras ventanas → Esquema del documento: comprueba que `PbxFluido` está arriba (al frente) dentro de `PnlProyectoFIA`.
  6. Selecciona `PbxFluido`, anota su `Size` y pásaselo a Claude (es el tamaño de diseño de la proporción).
  7. Guarda y cierra el diseñador.
- *Claude:*
  - `Fluidos\CFluido.cs`: constructor `(nx, ny)` con parámetros (`dt`, disipación, k) que los tests puedan cambiar; arreglos reservados una sola vez; `AgregarTinta`, `AgregarFuerza`, `AgregarChorro()` (el chorro fijo, en `CFluido` para que el formulario y el diagnóstico de velocidad usen el mismo), `Paso()` (fuentes → advección de velocidad → proyección → advección de tinta → disipación de la tinta; sin difusión, ver Registro), paredes, `GetTicks()`, `Vorticidad()` con diferencias centrales (se adelanta de la Fase 2 porque la necesita la medición del pulso). `Advectar`, `Proyectar` y `Divergencia` son `internal`, no `private`, porque los tests los llaman por separado (los ven por `InternalsVisibleTo`). Los campos se leen con getters que devuelven el arreglo (`GetTinta()`, etc.); eso no es solo lectura de verdad (quien recibe el arreglo puede escribir en él) y se acepta: solo lo leen `CVistaFluido` y los tests, y copiarlo en cada tick costaría memoria sin evitar ningún error real hoy.
  - `Fluidos\CVistaFluido.cs`: `ColorTinta(d)`, cálculo del rectángulo de dibujo con *letterbox* y relleno del `Bitmap` (que se crea una vez). Fórmula: t = 1 − e^(−d/d₀) lleva [0, ∞) a [0, 1) sin cortes bruscos, con d₀ = 1 como constante ([Validar en Fase 0, a la vista]; la tinta 1 de la escena da t ≈ 0.63). Si t ≤ 0.7: color = Lerp(fondo `#F5F4EE`, ocre `#8C6420`, t / 0.7); si no: Lerp(ocre, `#2B2A27`, (t − 0.7) / 0.3). Dividir entre 0.7 y entre 0.3 hace que cada tramo llegue a su extremo y que no haya salto en t = 0.7; el tramo oscuro hace que mucha tinta se vea oscura en un proyector. El `Bitmap` se dibuja con `PixelOffsetMode.Half`: con el modo por defecto, GDI+ suele desplazar media celda al agrandar (comportamiento conocido, no comprobado aún aquí).
  - `MesaDePracticas4.cs`: `PnlProyectoFIA.VisibleChanged` y `TmrFluido.Tick` suscritos en código. Crea `CFluido` la primera vez que el panel se muestra (como el acuario), con N y k tomadas de constantes. Llama a `AgregarChorro()` en cada tick. [Firme] El `Tick` repinta con `PbxFluido.Refresh()`, en la medición y en la demo: así se mide lo mismo que se ejecuta (`Invalidate()` dejaría el pintado fuera del tick y del cronómetro). Medición con un `Stopwatch` que toma tres lecturas por tick (antes de `Paso()`, entre `Paso()` y `Refresh()`, y después de `Refresh()`) para obtener paso, dibujo y total; se muestra en `LblFluido` (formato en las Decisiones), y la constante de ticks/s sin carga.
    - **Ejecución:** en Release + Ctrl+F5, con la ventana maximizada antes de abrir el panel. Alfredo deja correr el chorro ~20 s (los primeros 3 s no cuentan) y anota en las Notas lo que dice `LblFluido`, el `ClientSize` de `PbxFluido` (Claude lo muestra una vez en la etiqueta) y qué programas tenía abiertos (hipótesis sin fuente: en Windows 11 no está claro que otros procesos cambien la resolución de `SetTimer`; se anota por si acaso). La prueba de `Bilinear` es a la vista.
  - `PO26B_FSA.Tests\CFluidoTests.cs` con los tests de abajo.
  - Agregar los dos `.cs` al `.csproj`.
**Hecho cuando:** el chorro se ve moverse sin deformarse con la ventana normal y maximizada; la tabla de mediciones de las Notas tiene las 16 filas de r (8 combinaciones N×k, sin SOR y con SOR), las 4 de piso (k = 2000) y la de comprobación del piso (k = 4000), de `diagnostico.txt`, los ticks/s y los ms (paso, dibujo y total) de cada N probada en Release + Ctrl+F5 (de `LblFluido`) y la interpolación elegida a la vista; la tinta, el pulso y la velocidad máxima con chorro están medidos con la escena de prueba; cada [Validar en Fase 0] tiene su resultado y la decisión que provoca; los tests pasan con los umbrales ya fijados.
**Verificación:**
- Automática (`CFluidoTests`):
  - `Proyectar_ReduceLaDivergencia` (umbral 2·r).
  - `Advectar_CampoUniforme_SigueUniforme`: la bilineal conserva exactamente un campo constante.
  - `Advectar_NoCreaMaximosNuevos`: la interpolación es una mezcla ponderada de vecinos.
  - `Advectar_VelocidadUniforme_DesplazaElCentroDeLaTinta`: distingue un `Advectar` correcto de uno que no hace nada, que pasaría los dos tests anteriores.
  - `Paredes_VelocidadNormalEsCero`: mide el **promedio** entre la celda de borde y su vecina interior, que es la velocidad en la pared. La celda de borde sola no vale 0 (Stam le asigna el negativo de su vecina), así que comprobarla directamente fallaría con código correcto.
  - `CuadriculaRectangular_TintaApareceEnLaCeldaPedida`: atrapa el error de cambiar i por j cuando Nx ≠ Ny.
  - `MilPasosConFuerzasGrandes_SinNaN`.
  - `TintaTotal_SinDisipacion_DentroDelMargen` (5 % fijo antes de medir; tras la investigación, 68 % como detector de regresiones: ver Registro).
  - `ColorTinta_CeroEsElFondo`.
  - `RectanguloDibujo_ConservaLaProporcion`: con un control más ancho y otro más alto que la cuadrícula, el rectángulo tiene la proporción Nx:Ny, está centrado y cabe dentro.
  - `Vorticidad_RotacionRigida_EsConstante` (se adelanta de la Fase 2 con la función). Solo comprueba las celdas interiores sin el anillo de borde, donde la regla de paredes da valores artificiales.
- Medición: tiempo leído en `LblFluido`, con el panel maximizado, en Release + Ctrl+F5. r, tinta, pulso y velocidad máxima: `diagnostico.txt`, sin pantalla.
**Fuera de alcance:** ratón, botones, vistas, obstáculo. No se optimiza más allá de reservar memoria una vez.
**Riesgos:**
- Ningún N cumple → cambio de plan (ver Decisiones).
- La velocidad se acumula con el chorro → ver la decisión de velocidad máxima.
- La proyección reduce poco → SOR; si no basta, revisar la arquitectura antes de la Fase 2, que depende de ella.
- Con `Bilinear`, GDI+ suele mezclar el borde del `Bitmap` agrandado con transparente y deja un marco desvanecido (comportamiento conocido de GDI+, no comprobado aún en este proyecto) → `ImageAttributes.SetWrapMode(WrapMode.TileFlipXY)` al dibujar.
- La Fase 0 concentra mucho trabajo (solucionador, vista, 11 tests y el test de diagnóstico); si pasa de 1.5× su estimación, se para en el punto de revisión como dice el Presupuesto.
**Qué debes entender:**
- Qué es la **divergencia** de una celda: cuánto fluido sale de ella menos cuánto entra en un tick. Un líquido no se comprime, así que debería valer 0 en todas partes. Si es positiva, la celda se "vacía"; si es negativa, se "amontona". Con celdas de lado 1: div = 0.5 · (u[i+1] − u[i−1] + v[j+1] − v[j−1]). Stam la guarda con el signo cambiado; da igual, siempre que la divergencia y la presión usen el mismo signo.
- Qué hace la **proyección**: busca una presión p cuyo gradiente, restado a la velocidad, deje la divergencia en (casi) 0. Para hallar p resuelve una ecuación (de Poisson) con **Gauss-Seidel**: recorre las celdas y pone en cada una el promedio de las presiones de sus 4 vecinas, corregido por su divergencia. Usa enseguida los valores que acaba de calcular. Cada pasada acerca p a la solución. Con k pasadas no se llega del todo, y por eso r no es 0. SOR exagera cada corrección (ω > 1) para llegar en menos pasadas.
- Por qué `dt` fijo por tick hace la simulación determinista (misma entrada, mismo resultado) aunque el equipo vaya lento: va más lenta, pero no cambia.
- Por qué la advección semi-lagrangiana es estable con cualquier `dt`: cada celda sigue la velocidad hacia atrás, hasta el punto de donde vino su fluido, e interpola entre las cuatro celdas de alrededor. Una mezcla de vecinas nunca da un valor mayor que ellas, así que nada crece sin control; a cambio, suaviza el detalle (disipación numérica).
- Por qué la prueba de proyección mide una **reducción** y no un cero: hay dos causas distintas. (1) Discretización: con valores en el centro de las celdas, la divergencia usa vecinas a 2 celdas y la presión se resuelve con las 4 vecinas inmediatas; esas fórmulas no encajan, así que queda divergencia aunque la presión sea exacta (el piso). (2) Convergencia: k iteraciones no llegan a la presión exacta. SOR solo ataca la (2); la fila de piso dice cuánto pesa la (1).
**Punto de revisión:** ¿cambian N, k o la configuración de la demo? ¿La Fase 5 pasa por delante de la 3?
**Notas:** (se llena al ejecutar)

- `ClientSize` de `PbxFluido` maximizado: 2354×1111 (monitor de Alfredo, 2560×1440); la cuadrícula se dibuja en ~2354×868
- Programas abiertos durante la medición: no se registran (Alfredo: no afectan en su equipo). En otro equipo, la lista previa de la Fase 4 repite la prueba de tiempo.
- Ticks/s sin carga (`Interval` 15): 63.4 (ventana normal); 62-65 maximizada
- Escena de prueba (combinación elegida, 160×59, k = 20, ω = 1.7): r = 0.0502 · variación de tinta = 67.87 % · pulso hasta el 10 % = 424 ticks · velocidad máxima con chorro = 0.70 celdas/tick (estable)

- Tests (2026-11-25, Debug, `--filter "TestCategory!=Diagnostico"`): 58 de 58 en verde, incluida la tinta con el límite del 68 %. Los dos `.csproj` compilan sin errores.
- Interpolación elegida a la vista: `NearestNeighbor`. Prueba de `Bilinear` (maximizada, 2026-11-25): 60.5 ticks/s, ms dibujo 10.81 / 11.36, ms total 14.05 / 15.12; con `NearestNeighbor`: 60.7 ticks/s, dibujo 7.83 / 11.38, total 11.27 / 15.01. `Bilinear` suaviza los bordes entre celdas (Alfredo: "se ve más plano") y cuesta ~3 ms más de media; `NearestNeighbor` deja más margen y muestra la cuadrícula, lo que apoya el guion ("un número por celda").
- Chorro sin deformarse (ventana normal y maximizada): sí, en las dos (Alfredo, 2026-11-25).
- Color de la tinta (d₀ = 1, oscuro final): se ve bien; se queda d₀ = 1 (Alfredo, 2026-11-25).
- Horas de la Fase 0: aproximadamente lo estimado (2.5 h), dentro del Presupuesto.
- **Punto de revisión (2026-11-25):** N, k y configuración de la demo cambian respecto al criterio inicial: 160×59, k = 20, SOR ω = 1.7, Release + Ctrl+F5 (ver Registro). La Fase 5 **no** pasa por delante de la 3: con SOR el pulso es 424 ticks ≥ 120.
- Observación: el máximo de ms total maximizado ya llega a ~15 ms, cerca del periodo del reloj (~15.6 ms). En el monitor de Alfredo no baja de ~60 ticks/s; el tope de ≤ 10 ms se comprueba en la pantalla de la demo (Fase 4).

Diagnóstico sin pantalla (`diagnostico.txt`; tinta, pulso y velocidad solo en las filas que cumplen r; las filas de piso llevan k = 2000, la de comprobación k = 4000, y solo r):

| Columnas×filas | k | SOR (ω) | r | Variación de tinta (%) | Pulso (ticks) | Velocidad máx. con chorro (celdas/tick) |
|---|---|---|---|---|---|---|
| 64×24 | 20 | 1.0 | 0.1771 | 47.6 | 72 | 0.67, estable |
| 64×24 | 20 | 1.7 | 0.1359 | 86.1 | 94 | 0.67, estable |
| 64×24 | 40 | 1.0 | 0.1479 | 79.1 | 89 | 0.66, estable |
| 64×24 | 40 | 1.7 | 0.1357 | 86.3 | 93 | 0.66, estable |
| 96×35 | 20 | 1.0 | 0.1717 | 72.0 | 67 | 0.66, estable |
| 96×35 | 20 | 1.7 | 0.0865 | 88.2 | 173 | 0.68, estable |
| 96×35 | 40 | 1.0 | 0.1142 | 64.7 | 138 | 0.68, estable |
| 96×35 | 40 | 1.7 | 0.0851 | 89.1 | 171 | 0.69, estable |
| 128×47 | 20 | 1.0 | 0.2713 | — | — | — (no cumple r) |
| 128×47 | 20 | 1.7 | 0.0503 | 81.2 | 357 | 0.69, estable |
| 128×47 | 40 | 1.0 | 0.1389 | 81.2 | 130 | 0.70, estable |
| 128×47 | 40 | 1.7 | 0.0435 | 87.4 | 388 | 0.70, estable |
| 160×59 | 20 | 1.0 | 0.3398 | — | — | — (no cumple r) |
| 160×59 | 20 | 1.7 | 0.0502 | 67.9 | 424 | 0.70, estable |
| 160×59 | 40 | 1.0 | 0.1773 | 213.2 | 105 | 0.70, estable |
| 160×59 | 40 | 1.7 | 0.0368 | 83.6 | 525 | 0.71, estable |
| 64×24 (piso) | 2000 | 1.0 | 0.1355 | | | |
| 96×35 (piso) | 2000 | 1.0 | 0.0845 | | | |
| 128×47 (piso) | 2000 | 1.0 | 0.0398 | | | |
| 160×59 (piso) | 2000 | 1.0 | 0.0297 | | | |
| 160×59 (comprobación) | 4000 | 1.0 | 0.0296 | | | |

Lectura del diagnóstico (2026-11-24, pendiente de revisión de Alfredo):
- **Piso:** fiable (k = 4000 difiere un 0.3 % de k = 2000). En 160×59, k = 40 da r = 0.177 frente a un piso de 0.030: el fallo es de convergencia, así que SOR tiene sentido (r = 0.037 con k = 40 y 0.050 con k = 20).
- **Criterio tal como estaba fijado:** 160×59, k = 40, sin SOR (cumple r ≤ 0.2 por poco). **Cambiado por Alfredo** a 160×59, k = 20, SOR ω = 1.7 (ver Registro); umbral del test 2·r = 0.100.
- **Pulso:** 105 ticks < 120 con la combinación del criterio → según la decisión, la Fase 5 pasa a requisito antes de la Fase 3. Con SOR sube a 424-525 ticks y no lo sería.
- **Velocidad con chorro:** se estabiliza en ~0.6-0.7 celdas/tick en todas las filas: muy por debajo de 3; no hace falta amortiguar.
- **Tinta: no cumple el 5 % en ninguna fila (48 % a 213 %).** Investigado dentro de los 30 min: no se encontró un error de código. Con la velocidad del vórtice congelada (solo advección de tinta), se pierde el 100 % en 200 ticks. Causa: el retroceso de un solo paso en línea recta (Euler) sale por la tangente; con un giro de 0.2-0.35 rad por tick, cada celda lee de un radio mayor y la tinta se encoge hacia el centro. En el paso completo, la proyección incompleta deja divergencia hacia fuera y empuja en sentido contrario, por eso el signo varía. Prueba con un retroceso de punto medio (RK2), velocidad congelada: −6.4 % (V completa), pero −29.6 % con V/3, que no está explicado. Resuelto: se aplicó la salida prevista (límite del 68 %, ver Registro).
- **Segunda sonda de la tinta** (160×59, k = 20, ω = 1.7, 200 ticks; variación de la tinta total):

  | Caso | Euler V | RK2 V | Euler V/3 | RK2 V/3 |
  |---|---|---|---|---|
  | Velocidad congelada, tinta con borde brusco | −100 % | −6.4 % | −68.1 % | −29.6 % |
  | Velocidad congelada, mancha gaussiana suave | −99.2 % | −6.4 % | −66.4 % | −29.2 % |
  | Paso completo, borde brusco | −67.9 % | +63.1 % | −38.3 % | −11.0 % |
  | Paso completo, mancha suave | −62.8 % | +60.6 % | −37.6 % | −11.1 % |

  Lectura: (1) la forma de la tinta no importa, así que se descarta que el borde brusco sea la causa; (2) RK2 arregla el caso congelado, pero en el paso completo solo cambia el signo del error (−68 % → +63 %): ahí manda cómo evoluciona la velocidad (divergencia que la proyección no ve), no el retroceso; (3) la pérdida de RK2 con V/3 sigue sin explicar, y no se persigue porque no cambia la decisión. Ningún cambio barato acerca el paso completo al 5 %.

Tiempo en Release + Ctrl+F5 (`LblFluido`, cada N probada):

| Columnas×filas | k | ms paso (media / máx) | ms dibujo (media / máx) | ms total (media / máx) | Ticks/s con carga | Ticks/s sin carga |
|---|---|---|---|---|---|---|
| 160×59 (ventana normal, área 910×297, una lectura a los 15 s) | 40 | 5.92 / 7.21 | 1.53 / 1.86 | 7.45 / 8.78 | 63.8 | 63.4 |
| 160×59 (maximizada, ~20 s; rangos de los máximos que vio Alfredo) | 40 | máx 5.8-7 | máx ≈ 7-8 (deducido: total − paso) | máx 13-14.5 | 62-65 | 62-65 |

Lectura (2026-11-24): maximizada **no cumple** el máximo ≤ 10 ms (13-14.5); los ticks/s sí cumplen. Paso y dibujo pesan parecido (~6-7 ms cada uno): ninguno domina, así que se aplica "se para y se decide en el punto de revisión". Confirmado por Alfredo: Release + Ctrl+F5. Decisión: SOR (k = 20, ω = 1.7) y `Bitmap` en `Format32bppPArgb` (este último revertido después: ver Registro).

| Columnas×filas | k | ms paso (máx) | ms dibujo (máx) | ms total (máx) | Ticks/s con carga |
|---|---|---|---|---|---|
| 160×59, SOR ω = 1.7, `PArgb` (maximizada, ~20 s) | 20 | 3.3-4.5 | 7.80-11.65 | 10-14.5 | 61-64 |

Lectura: el paso bajó a la mitad, como se esperaba; ahora **domina el dibujo** y el total sigue sin cumplir ≤ 10 ms → punto de revisión. Sonda sin pantalla (Release, superficie 1750×650): `Actualizar` 0.42 ms; `DrawImage` 2.5 ms sobre superficie Argb y 1.3 ms sobre PArgb; `ImageAttributes` y el formato del origen no cambian nada. Es decir, ~3 ms de los 8-11 medidos son el propio dibujo; el resto (inferencia) está fuera de `DrawImage`: fondo del `PictureBox`, su doble búfer y la copia a pantalla.

---

## Fase 1: Interacción con el ratón  [x] 2026-11-25
**Objetivo:** que el usuario añada tinta y empuje el fluido arrastrando, con pausa y reinicio.
**Entregable demostrable:** arrastrar con el botón izquierdo sobre `PbxFluido` deja tinta y la arrastra; los botones pausan y reinician; al abrir el panel arranca una escena inicial que se mueve sola. Esto ya es una demo completa.
**Escribe:** Claude. Alfredo hace los pasos del diseñador.
**Decisiones:**
- [Firme] El desplazamiento del ratón se **acumula** entre ticks y se gasta en el siguiente `Paso()`, porque `MouseMove` y `Tick` no llegan al mismo ritmo.
- [Firme] Un arrastre rápido se pinta a lo largo del segmento entre dos posiciones, no solo en el punto final.
- [Firme] La fuerza del ratón tiene un tope, para que un tirón brusco no produzca valores enormes. El tope no supera V, la velocidad de la escena de prueba de la Fase 0; si hace falta más, se repite `TintaTotal_SinDisipacion_DentroDelMargen` con el nuevo V.
- [Firme] Celda = 1 + ⌊(x − r.X) · Nx / r.Width⌋ (y lo mismo en vertical con r.Y, r.Height y Ny), recortada a [1, Nx] (las celdas 0 y Nx + 1 son el borde), donde r es el rectángulo de dibujo con *letterbox* de la Fase 0 calculado con el `ClientSize` actual. Así maximizar la ventana no rompe la puntería, y un clic en las franjas laterales cae en la celda del borde más cercana.
- [Firme] Escena inicial: el chorro de la Fase 0, con la fuerza ajustada para que se vea bien.
- [Firme] La pausa la decide el usuario y es independiente de ocultar el panel, igual que en el acuario.
**Tareas:**
- *Alfredo, en el diseñador:* dentro de `FlpControlesFluido`, dos `Button`: `BtnFluidoPausar` (texto "Pausar") y `BtnFluidoReiniciar` (texto "Reiniciar"), con el mismo estilo que `BtnIniciarPausar`. Doble clic en cada uno para crear su `_Click`.
- *Claude:* `CVistaFluido.PantallaACelda`; eventos `MouseDown`/`MouseMove`/`MouseUp` de `PbxFluido` suscritos en código; handlers de los botones; `LblFluido` muestra "Ticks: N" y, solo con la constante `bool` de medición activada, también los ticks/s y los ms (no se borra ese código: la Fase 4 lo usa); se retira la constante de ticks/s sin carga. `Diagnostico_PorCombinacion` se queda en los tests: no toca la interfaz y la Fase 5 lo usa para comparar el pulso.
**Hecho cuando:** arrastrar en las cuatro esquinas y en el centro, con la ventana normal y maximizada, deja tinta justo bajo el cursor; pausar congela la imagen y los ticks; reiniciar vuelve a la escena inicial respetando la pausa; los tests pasan.
**Verificación:**
- Automática: `PantallaACelda_EsquinasYCentro` (las esquinas dan las celdas 1 y Nx, no 0 y Nx − 1) y `PantallaACelda_FueraDelControl_SeRecorta`, con dos tamaños de control distintos, uno de ellos con otra proporción (para que haya franjas de *letterbox*).
- Manual: el arrastre, porque depende de eventos reales del ratón.
**Fuera de alcance:** vistas, obstáculo, botón derecho.
**Riesgos:** la tinta sale desplazada medio píxel o una celda → revisar el redondeo de `PantallaACelda` (`PixelOffsetMode.Half` ya va desde la Fase 0).
**Qué debes entender:** por qué se acumula el ratón entre ticks en lugar de llamar a `Paso()` desde `MouseMove` (un solo reloj manda en la simulación).
**Punto de revisión:** ¿el ritmo real permite la demo? ¿Hace falta ajustar la disipación para que no se sature de color?
**Notas:**
- 2026-11-25: Alfredo verificó a mano esquinas, centro, ventana normal y maximizada, pausa y reinicio en pausa; 61 tests pasan. Estilo de los botones aplicado por Claude en el `.Designer.cs` con el diseñador cerrado (Pausar relleno ocre, Reiniciar con contorno, como el acuario).
- Pincel y fuerza: ver Registro (2026-11-25, Fase 1). Si la tinta sale desplazada, revisar `PantallaACelda` antes que el pincel.
- Con el clic quieto, `AgregarTinta` (+1 por tick) dejaba una mancha casi negra que tapaba el flujo → se cambió a `AsegurarTinta` (máx(tinta, 1)), la regla del chorro. Test `AsegurarTinta_RepetidaNoCreceSinLimite`.
- `FuerzaChorro` (0.1) no se cambió; Alfredo no pidió ajustarlo tras la prueba manual.
- Punto de revisión: tras ~3500 ticks la caja se llena de tinta y baja el contraste (con disipación 0.003 la tinta tarda ~230 ticks en perder la mitad). Alfredo decidió mantener 0.003: cerrado.
- Una línea vertical en una captura fue ruido de la captura (confirmado por Alfredo), no del cálculo.

---

## Fase 4, versión para demo en vivo (archivada el 2026-11-26)
Sustituida por la Fase 4 para vídeo de `PLAN-FLUIDOS.md` (Cambio de plan 2026-11-26). Se conserva tal como estaba.

**Objetivo:** que la demo de 5 minutos salga igual en vivo que en el ensayo.
**Entregable demostrable:** dos ensayos cronometrados de principio a fin sin tocar código, y la lista previa marcada.
**Depende de:** Fase 2 (la Fase 3 es opcional; si no está, se salta el minuto 3). Se ejecuta después de las fases 5 y 6 (Cambio de plan 2026-11-26).
**Escribe:** Alfredo ensaya; Claude escribió el guion (abajo) y lo ajusta a lo que exista.
**Decisiones:** [Firme] la demo se ejecuta en Release + Ctrl+F5, como decidió la Fase 0 (F5 no se mide).
**Tareas:**

*Guion (5 min)*

| Minuto | Qué se hace | Qué se dice |
|---|---|---|
| 0:00–0:45 | Abrir Mesa 4 → "Proyecto Final IA". El chorro ya se mueve. | "Es una simulación de fluido 2D con el método Stable Fluids de Jos Stam. En cada tick hace tres cosas: empujar, transportar y corregir la presión." |
| 0:45–1:45 | Arrastrar tinta en varias direcciones; dejar que se arremoline y se disipe. | "La tinta no tiene animación propia: es un número por celda que el fluido transporta. Lo que ven son los datos pintados." |
| 1:45–3:00 | Vista Presión → Vorticidad. Volver a Tinta, esperar a que se calme y apagar la proyección; arrastrar en línea recta; encenderla y repetir. | "Ocre es presión alta, ciruela baja. En la vorticidad, ocre gira como las agujas del reloj y ciruela al revés. Sin este paso, el empujón sigue recto y no se enrolla en remolinos: la presión es lo que obliga a que entre tanto fluido como sale, y eso es lo que lo hace comportarse como un líquido." (Esta parte se hace en la vista Tinta.) |
| 3:00–4:15 | Activar el obstáculo; esperar la estela. | "El fluido rodea el círculo y detrás se sueltan remolinos alternos, como el humo detrás de un poste." |
| 4:15–5:00 | Enseñar el Explorador de pruebas en verde, con los resultados de la ejecución hecha antes de la demo (no se pulsa "Ejecutar todas" en vivo: también lanzaría el diagnóstico, que es lento). Cierre. | "Las pruebas comprueban propiedades del método: que la proyección reduce la divergencia y que el transporte no inventa valores mayores que los que ya había." |

*Respuestas de una frase*
- **¿Qué es la presión aquí?** El número que el método calcula en cada celda para que entre tanto fluido como sale; su gradiente empuja de alta a baja presión.
- **¿Por qué no explota aunque arrastre fuerte?** El transporte mira hacia atrás e interpola entre valores que ya existen, así que no inventa valores mayores con ningún paso de tiempo; y la fuerza del ratón tiene un tope, porque las fuerzas sí suben la velocidad en cada tick. Además, una prueba aplica 1000 pasos con fuerzas grandes y no aparece ningún NaN. (No se dice que la presión "no añade energía": eso vale para una proyección exacta, y esta es aproximada.)
- **¿Por qué se apagan los remolinos?** Interpolar promedia vecinas en cada tick y eso suaviza el detalle; es una disipación numérica conocida del método.
- **¿Dónde está la programación orientada a objetos?** `CFluido` encapsula el estado y las reglas, `CVistaFluido` traduce datos a color y el formulario solo conecta, así que la física se prueba sin pantalla.
- **¿Es física exacta?** No: conserva la incompresibilidad de forma aproximada y puede perder o ganar mucha tinta (en la prueba, casi un 68 % en 200 ticks); sirve para gráficos, no para ingeniería.

*Lista previa (el día de la demo)*
- [ ] Compilado en la configuración decidida en la Fase 0, antes de llegar.
- [ ] Tests ejecutados antes de la demo, para que el Explorador de pruebas ya muestre el verde. En el Explorador: agrupar por rasgo (*trait*) y ejecutar solo el grupo sin `Diagnostico`, o ejecutar `dotnet test ... --no-build --filter "TestCategory!=Diagnostico"` y abrir el Explorador después.
- [ ] Portátil conectado a la corriente.
- [ ] Ratón, no touchpad.
- [ ] Probado con la resolución del proyector o de la pantalla duplicada.
- [ ] En esa pantalla, Presión y Vorticidad se leen: ocre y ciruela se distinguen y los remolinos destacan sobre el fondo. Si se ven pálidas, se cambia la constante `ExponenteColor` de `CVistaFluido` de 1.0 a 0.7 (cambiar una constante no cuenta como cambiar código; ver Registro), se compila y se vuelve a mirar.
- [ ] En esa pantalla, en Release + Ctrl+F5 y maximizado, el máximo de ms total es ≤ 10 (se activa la constante `bool` de medición de la Fase 1, se compila y se vuelve a apagar; cambiar una constante no cuenta como cambiar código). Si no lo es, la demo se hace con la ventana sin maximizar.
- [ ] Comprobación del ritmo: abrir el panel 10 s y ver que "Ticks" sube unas 10 × los ticks/s medidos en la Fase 0 (~60).

**Hecho cuando:** dos ensayos seguidos entran en 5:00 ± 0:30 sin errores y la lista está marcada.
**Verificación:** manual, cronometrada.
**Fuera de alcance:** cambiar código. Si el ensayo revela un fallo, se anota y se corrige en la fase que corresponde.
**Riesgos:** te pasas de tiempo → recortar el minuto 3 (obstáculo) antes que el 2 (presión).
**Qué debes entender:** las cinco respuestas de arriba, con tus palabras.
**Punto de revisión:** ¿queda tiempo para la Fase 5?
**Notas:**

---

## Registro de decisiones archivado
Filas reemplazadas o que solo describen cómo se midió en las fases 0 y 1. Las vigentes siguen en `PLAN-FLUIDOS.md`.

| Fecha | Fase | Decisión | Alternativa descartada | Motivo |
|---|---|---|---|---|
| 2026-11-24 | 0 | Límite absoluto (5 %) para la tinta total | Umbral = 2 × lo medido | Un umbral sacado del propio resultado solo detecta regresiones, no si el código está bien |
| 2026-11-24 | 0 | *(Reemplazada por "Sin barrido automático")* Barrido con ticks reales y suma paso + dibujo por tick | Bucle de pasos sin dibujo y dibujo medido aparte | Elegir N necesita el dibujo, y la mediana de una suma no es la suma de medianas; además no congela la ventana y da los ticks/s con carga |
| 2026-11-24 | 0 | Criterio por ticks/s con carga (≥ 90 % de sin carga) *(el p95 ≤ 25 ms se quitó en la revisión)* | Mediana ≤ 16 ms; bajar a ≤ 10 ms | La entrada del ratón se atiende antes que `WM_TIMER`, así que el riesgo real es que caigan los ticks/s; se mide eso directamente |
| 2026-11-24 | 0 | Proporción de la cuadrícula desde `PbxFluido`, como constante; `FlpControlesFluido` con altura fija | Proporción del panel (910×379); `ClientSize` en ejecución; `AutoSize` | El fluido se dibuja en el `PictureBox`; una constante no depende de si la ventana está maximizada; con `AutoSize` el tamaño cambiaría en la Fase 1 |
| 2026-11-24 | 0 | *(Reemplazada: el tiempo se lee en `LblFluido`; r, tinta, pulso y velocidad van en `diagnostico.txt`)* Resultados del diagnóstico en `diagnostico-fluido.txt` | `LblFluido`; `Debug.WriteLine` | En una etiqueta no caben 8 filas; `Debug.WriteLine` no se ve en Release + Ctrl+F5; Claude lee el archivo sin errores de copia |
| 2026-11-24 | 0 | r entra en el criterio de N y k; SOR (ω = 1.7) antes que MAC | Elegir N solo por tiempo; pasar directamente a MAC si r falla | Gauss-Seidel converge peor con N mayor, así que el criterio de tiempo solo empujaba hacia la N que más arriesga fallar r; SOR cambia una línea, MAC rehace el solucionador |
| 2026-11-24 | 0 | Salida fijada si la tinta supera el 5 %: 30 min de investigación y, si no hay error, límite registrado | Sin salida ("se investiga") | "Hecho siempre incluye" exige tests en verde; sin salida, la fase no se podía cerrar |
| 2026-11-24 | 0 | Interpolación decidida a la vista, con `NearestNeighbor` por defecto | Medir `Bilinear` en ms (≤ 3 ms) en una segunda ejecución | Es una decisión de aspecto; quita trabajo a una Fase 0 ya cargada |
| 2026-11-24 | 0 | r en un test de diagnóstico, antes del barrido | r dentro del barrido de la interfaz | r no depende del equipo; separarlo decide SOR antes del diseñador |
| 2026-11-24 | 0 | De mayor a menor N, parando en la primera que cumple (ahora a mano, cambiando una constante); el k más bajo que cumple r | Las 8 combinaciones siempre | Estimación de ~1-2 ms por tick con 160 columnas: lo probable es que cumpla a la primera |
| 2026-11-24 | 0 | Medir la velocidad máxima con el chorro (≤ 3 celdas/tick) | No vigilarla | Caja cerrada, fuerza en cada tick y sin amortiguación: la velocidad puede acumularse |
| 2026-11-24 | 0 | Sin barrido automático: N como constante, se empieza por la más ancha que pasa r y se baja a mano si los ticks/s no cumplen; `LblFluido` muestra ticks/s y ms | Barrido automático con el Timer, `GC.Collect`, calentamiento, p95 y archivo | Todo eso se retiraba en la Fase 1 y la estimación dice que 160 cumple a la primera: construir la medición costaba más que la decisión que aporta |
| 2026-11-24 | 0 | *(Reemplazada por "Diseñador antes del diagnóstico")* Orden: diagnóstico de r antes del diseñador | Diseñador primero | El "Estado actual" contradecía la decisión de tomar SOR antes de tocar el diseñador |
| 2026-11-24 | 0 | *(Reemplazada por "`Interval = 15` sin alternativa")* `Interval = 15` fijo; 16 solo se prueba si 15 da < 60 ticks/s sin carga | Medir siempre 15 y 16 | La hipótesis del reloj de ~15.6 ms hace improbable que gane 16 |
| 2026-11-24 | 0 | Fila de piso (k = 2000) por cada N; SOR solo si r está claramente por encima del piso | SOR y luego MAC sin distinguir la causa | El desajuste entre divergencia ancha y Laplaciano compacto deja un r que no baja con k ni con SOR; sin el piso, un fallo de discretización mandaría a SOR en vano |
| 2026-11-24 | 0 | r en celdas interiores | Máximo en toda la cuadrícula | En el borde, el máximo lo decidiría una sola celda pegada a la pared |
| 2026-11-24 | 0 | La escena fija V·`dt` = 1.5; Courant = máx\|u\|·`dt` | V en celdas/tick sin mencionar `dt` | `dt` es un parámetro que los tests pueden cambiar; sin esto, el Courant medido cambiaría con `dt` |
| 2026-11-24 | 0 | `Interval = 15` sin alternativa; si da < 60 ticks/s sin carga se busca la causa fuera del `Interval` | Probar 16 si 15 da < 60 | Según la propia hipótesis del reloj, 16 es más lento y menos de 15 no es más rápido: la rama del 16 nunca podía ganar |
| 2026-11-24 | 0 | Criterio de tiempo: además de ≥ 90 % de ticks/s, máximo de ms paso + dibujo ≤ 10 ms | Solo ticks/s | La caída de ticks/s es un salto al pasar ~15.6 ms: los ticks/s solos no dan margen para el día de la demo |
| 2026-11-24 | 0 | Diseñador antes del diagnóstico | Diagnóstico antes del diseñador | El diagnóstico necesita Ny, que sale del `Size` de `PbxFluido`; los pasos del diseñador no dependen de SOR |
| 2026-11-24 | 0 | `LblFluido` muestra paso, dibujo y total; si domina el dibujo, no se baja N sino que se para en el punto de revisión | Solo el total; bajar N siempre | El dibujo escala con los píxeles de pantalla, no con N: bajar N no lo arregla. El criterio sigue usando el total por tick |
| 2026-11-24 | 0 | Fila de comprobación del piso con k = 4000 en la N más ancha | Suponer que k = 2000 converge | Gauss-Seidel corrige despacio los errores de onda larga; sin comprobarlo, la decisión de SOR podría apoyarse en un piso falso |
| 2026-11-24 | 0 | Pulso con tope de 2000 ticks ("> 2000" si no baja); los primeros 3 s de `LblFluido` no cuentan | Sin tope; cualquier lectura | Sin tope el test no termina; el primer segundo incluye la compilación JIT |
| 2026-11-24 | 0 | *(Revertida)* `Bitmap` en `Format32bppPArgb` | `Format32bppArgb` | Hipótesis refutada: sin pantalla, el formato del `Bitmap` de origen no cambia el coste de `DrawImage` (1.33 ms frente a 1.33 ms). Lo que pesa es el formato de la **superficie** de destino (Argb 2.5 ms, PArgb 1.3 ms) y lo que pasa fuera de `DrawImage`. Se vuelve a Argb |
| 2026-11-25 | 0 | `Bilinear` se acepta con el criterio de tiempo revisado (ticks/s ≥ 90 % y sin tirones) | Exigir máximo ≤ 10 ms | Con `NearestNeighbor` ya da 10-14.5 ms maximizado: la condición anterior no se podía cumplir nunca |
