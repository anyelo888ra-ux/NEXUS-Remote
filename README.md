# NEXUS Remote

**Acceso remoto con consentimiento, permisos explícitos y rutas de conexión alternativas.**

NEXUS Remote es un proyecto en desarrollo para compartir y administrar de forma autorizada la pantalla de un equipo Windows desde un navegador u otro cliente compatible.

> **Estado actual:** ya existe un prototipo de interfaz para Windows y una web Viewer estática. Aún no hay conexión remota real, señalización ni transmisión de pantalla. No se debe presentar esta versión como una herramienta de acceso remoto funcional.

## Componentes actuales

- **Windows Host:** proyecto WinForms para .NET 10, con publicación prevista como ejecutable autocontenido NEXUS-Remote.exe para Windows x64.
- **Web Viewer:** interfaz Next.js con exportación estática para alojamiento web.
- **GitHub Actions:** compila Host y Viewer en pushes, pull requests y ejecuciones manuales.
- **GitHub Pages:** workflow separado que construye el Viewer y despliega automáticamente solo cuando el repositorio es público y Pages está habilitado.
- **Releases:** al publicar una etiqueta v*, el workflow crea una GitHub Release con ZIP del Host y ZIP de la web, solo si ambas compilaciones pasan.
- **Licencia:** MIT para el código propio; consulta THIRD_PARTY_NOTICES.md para las dependencias externas.

## Objetivos del producto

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
6. **Privilegios elevados transparentes:** las funciones que requieran elevación deben usar el flujo de consentimiento de Windows (UAC).
7. **Defensa contra abuso:** límites de solicitudes, protección anti-bot, registros de seguridad y bloqueo temporal.
8. **Transporte seguro:** cifrado en tránsito y autenticación de los componentes de sesión.

## Compilar y publicar

Consulta [docs/BUILDING.md](docs/BUILDING.md) para compilar localmente, preparar GitHub Pages y conocer el flujo de Releases.

## Arquitectura y roadmap

- Arquitectura: docs/ARCHITECTURE.md
- Roadmap: docs/ROADMAP.md
- Política de seguridad: SECURITY.md
- Contribuir: CONTRIBUTING.md
- Avisos de terceros: THIRD_PARTY_NOTICES.md

## Limitaciones conocidas

- P2P no funciona en todas las combinaciones de NAT, CGNAT, firewalls y redes.
- TURN puede ser necesario y consume ancho de banda.
- Cloudflare Tunnel no debe tratarse como un servicio de retransmisión de vídeo ilimitado.
- La web oficial no puede alcanzar por sí sola un host desconectado o inaccesible.
- No se promete funcionamiento en todos los países o redes sin pruebas reales.

---

**NEXUS Remote — Your device. Your permission. Your control.**
