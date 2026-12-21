# Roadmap

Una función solo se marca como terminada cuando existe implementación real, pruebas y documentación. Una pantalla o botón no cuenta como conexión funcional.

## Fase 0 — Fundamentos
- [x] Crear repositorio y documentación inicial.
- [x] Definir consentimiento y permisos como requisitos.
- [x] Elegir stack inicial: WinForms/.NET 10 y Next.js/TypeScript.
- [x] Añadir licencia MIT y avisos de dependencias.
- [x] Añadir workflow inicial de compilación y publicación por etiquetas.
- [ ] Modelo de amenazas y revisión de privacidad.
- [ ] Pruebas automatizadas y análisis de dependencias.

## Fase 1 — Host real e identidad
- [ ] Servicio Host visible que pueda iniciar y detenerse de verdad.
- [ ] ID público de dispositivo generado y persistido.
- [ ] Contraseña/invitación aleatoria, temporal, oculta por defecto y revocable.
- [ ] Protección local del secreto y límites de intentos.
- [ ] Estados reales de servicio; no mostrar credenciales si no escucha.
- [ ] Ventana de solicitudes entrantes con aceptar/rechazar.
- [ ] Indicador persistente de sesión y desconexión local de emergencia.

## Fase 2 — Viewer y señalización
- [ ] Formulario real para ID y contraseña de otro equipo.
- [ ] Servicio de señalización autenticado.
- [ ] Estados reales: validando, esperando aprobación, conectado, rechazado, expirado y error.
- [ ] Intercambio SDP/ICE y autenticación de cada participante.
- [ ] Pruebas de invitaciones inválidas, caducadas, revocadas y repetidas.

## Fase 3 — Visualización remota
- [ ] Captura de pantalla local con aviso visible.
- [ ] WebRTC cifrado para transmitir pantalla.
- [ ] Viewer de solo visualización.
- [ ] Resolución adaptable y métricas reales de latencia/FPS/calidad.
- [ ] Reconexión segura y cierre de sesión.

## Fase 4 — Ratón y teclado con consentimiento
- [ ] Permisos independientes para ratón y teclado.
- [ ] Movimiento real del puntero remoto y botones del ratón.
- [ ] Eventos de teclado solo durante sesión autorizada.
- [ ] Indicador visual de actividad de teclado sin almacenar secuencias ni texto.
- [ ] Revocación inmediata de cada permiso y botón de emergencia del Host.
- [ ] Pruebas que confirmen que ningún evento se aplica sin permiso.

## Fase 5 — Red y rutas alternativas
- [ ] ICE/STUN y conexión P2P cuando sea posible.
- [ ] TURN opcional para redes incompatibles; documentar costes.
- [ ] Integración opcional con Cloudflare Tunnel.
- [ ] Punto de entrada de respaldo y comprobación de salud.
- [ ] Reautenticación al cambiar de ruta.
- [ ] Pruebas en distintas redes, NAT, CGNAT y firewalls.

## Fase 6 — Experiencia completa
- [ ] UI renovada del Host: Mi equipo, credenciales, solicitudes, permisos y ajustes.
- [ ] UI del Viewer: conectar, pantalla, barra de sesión y controles.
- [ ] Pantalla completa, calidad y resolución.
- [ ] Audio remoto opcional.
- [ ] Portapapeles y transferencia de archivos con consentimiento.
- [ ] Diseño responsive para escritorio, tablet y móvil.

## Fase 7 — Calidad y distribución
- [x] CI inicial para compilar Host y Viewer.
- [x] Releases automáticas por etiqueta v*.
- [ ] Pruebas de seguridad y permisos.
- [ ] Instalador de Windows con icono, accesos directos y desinstalador.
- [ ] Firma del instalador cuando sea viable.
- [ ] Actualizaciones verificadas y reversibles.
- [ ] Documentación de instalación y solución de problemas.

## Fuera de alcance
- Acceso silencioso o sin consentimiento.
- Ocultar la actividad de la aplicación.
- Registrar pulsaciones o contraseñas.
- Desactivar antivirus o controles del sistema.
- Ejecutar comandos arbitrarios de forma remota.
- Prometer funcionamiento ilimitado o en todas las redes.
