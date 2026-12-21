# NEXUS Remote

**Acceso remoto con consentimiento, permisos explícitos y rutas de conexión alternativas.**

NEXUS Remote es un proyecto en desarrollo para compartir y administrar de forma autorizada la pantalla de un equipo Windows desde un navegador u otro cliente compatible.

> **Estado:** planificación y arquitectura inicial. Todavía no existe una versión funcional ni se garantiza disponibilidad global, conexión ilimitada o coste cero.

## Objetivos

- Aplicación Windows anfitriona (Host) y cliente web (Viewer).
- Compartición de pantalla y, cuando el anfitrión lo autorice, control de ratón y teclado.
- Solicitudes de acceso que el anfitrión debe aceptar individualmente.
- ID de dispositivo y credenciales aleatorias, revocables y separadas.
- Permisos configurables por sesión.
- Indicador permanente de sesión activa y desconexión de emergencia.
- Conexión WebRTC directa cuando la red lo permita.
- Señalización y rutas alternativas independientes; TURN solo como retransmisión cuando sea necesario.
- Interfaz adaptable a escritorio, tablet y móvil.

## Principios de seguridad

1. **Consentimiento primero:** ninguna sesión comienza sin aceptación explícita del anfitrión.
2. **Sin acceso oculto:** la aplicación informa claramente cuando comparte pantalla o permite control.
3. **Mínimo privilegio:** ver, controlar, transferir archivos y acciones elevadas son permisos separados.
4. **Credenciales protegidas:** no incluir contraseñas, tokens privados ni claves en URLs públicas, código cliente o Git.
5. **Revocación inmediata:** el anfitrión puede retirar permisos o terminar todas las sesiones.
6. **Privilegios elevados transparentes:** las funciones que requieran elevación deben usar el flujo de consentimiento de Windows (UAC); la visualización básica no debe exigir administrador.
7. **Defensa contra abuso:** límites de solicitudes, protección anti-bot, registros de seguridad y bloqueo temporal.
8. **Transporte seguro:** cifrado en tránsito y autenticación de los componentes de sesión.

## Arquitectura prevista

- **Windows Host:** aplicación de escritorio nativa, responsable de capturar la pantalla, mostrar el estado de sesión y aplicar permisos.
- **Web Viewer:** interfaz para introducir un ID, solicitar acceso y visualizar/controlar solo lo autorizado.
- **Session/signaling service:** intercambio autenticado de ofertas, respuestas y candidatos WebRTC; no debe conceder permisos por confiar en parámetros del navegador.
- **WebRTC:** transporte P2P cuando sea posible.
- **TURN:** ruta de retransmisión opcional cuando P2P no sea viable; su ancho de banda puede generar costes.
- **Conectividad alternativa:** Cloudflare Tunnel puede ser una ruta opcional para publicar un servicio autorizado, pero no sustituye la señalización, el transporte multimedia ni garantiza tráfico gratuito ilimitado. La web oficial puede servir como punto de entrada alternativo si su backend y la ruta hacia el host siguen disponibles.

Consulta [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) y [docs/ROADMAP.md](docs/ROADMAP.md).

## Experiencia prevista

### Host
- Generar y renovar ID/credenciales.
- Mostrar credenciales ocultas por defecto con acciones explícitas para revelar/copiar.
- Aprobar o rechazar solicitudes.
- Elegir permisos para cada invitado.
- Ver participantes y actividad.
- Revocar permisos, pausar o cerrar la sesión.

### Viewer
- Introducir el ID y autenticarse.
- Enviar una solicitud de acceso.
- Ver el estado de aprobación.
- Usar controles solo cuando estén concedidos.
- Consultar calidad, resolución, latencia y estado de conexión.
- Desconectarse en cualquier momento.

## Desarrollo

El repositorio comenzará con documentación y decisiones de arquitectura. Las tecnologías definitivas se elegirán tras validar compatibilidad, mantenimiento, seguridad, licencias y coste operativo.

No ejecutar comandos remotos, scripts ocultos ni instalar servicios de Windows sin explicar su función y obtener consentimiento. No desactivar antivirus ni controles de seguridad.

## Limitaciones conocidas

- P2P no funciona en todas las combinaciones de NAT, CGNAT, firewalls y redes.
- TURN puede ser necesario y consume ancho de banda.
- Cloudflare Tunnel y sus planes/condiciones no deben tratarse como un servicio de retransmisión de vídeo ilimitado.
- La web oficial no puede alcanzar por sí sola un host desconectado o inaccesible.
- No se puede prometer funcionamiento en todos los países o redes sin pruebas reales.

## Estado del proyecto

Consulta [ROADMAP.md](docs/ROADMAP.md) para ver las fases propuestas y [SECURITY.md](SECURITY.md) para informar vulnerabilidades.

---

**NEXUS Remote — Your device. Your permission. Your control.**
