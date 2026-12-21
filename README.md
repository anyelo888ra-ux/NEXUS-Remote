# NEXUS Remote

**Acceso remoto con consentimiento, permisos explícitos y rutas de conexión alternativas.**

NEXUS Remote es un proyecto en desarrollo para compartir y administrar de forma autorizada la pantalla de un equipo Windows desde un navegador u otro cliente compatible.

> **Estado actual:** existe un prototipo de interfaz para Windows y una web Viewer estática. Todavía no hay identidad de conexión funcional, contraseña de invitación, señalización, conexión WebRTC ni transmisión/control remoto. Las interfaces no deben presentarse como acceso remoto operativo.

## Componentes actuales

- **Windows Host:** proyecto WinForms para .NET 10, publicado como ejecutable autocontenido para Windows x64. Por ahora es una interfaz local.
- **Web Viewer:** interfaz Next.js con exportación estática. Por ahora no puede conectarse a un Host.
- **GitHub Actions:** compila Host y Viewer en pushes, pull requests y ejecuciones manuales.
- **GitHub Pages:** workflow separado; despliega solo cuando el repositorio es público y Pages está habilitado.
- **Releases:** una etiqueta v* activa la publicación de ZIPs si ambas compilaciones pasan.
- **Licencia:** MIT para el código propio; consulta THIRD_PARTY_NOTICES.md para dependencias externas.

## Experiencia prevista

- **Mi equipo:** ID público, invitación temporal protegida, copiar/revelar/renovar, estado real y solicitudes entrantes.
- **Conectar a otro equipo:** introducir ID y secreto, solicitar acceso y esperar la aprobación del Host.
- **Sesión:** ver pantalla, controlar ratón/teclado con permisos separados, observar métricas reales y desconectar.
- El cursor debe reflejar el movimiento real del puntero autorizado. La actividad del teclado podrá mostrarse como indicador de sesión, sin registrar ni almacenar lo que se escribe.

No se mostrarán IDs, contraseñas, FPS ni estados de conexión inventados. Las credenciales solo aparecerán cuando exista un Host real que pueda validarlas.

## Principios de seguridad

1. Consentimiento explícito del anfitrión para cada sesión.
2. Indicador visible durante toda la sesión y desconexión de emergencia.
3. Permisos separados para ver pantalla, ratón, teclado y archivos.
4. Credenciales temporales, revocables y nunca incluidas en URLs o logs.
5. El Host valida cada evento; el Viewer no puede concederse permisos.
6. Sin acceso oculto, registro de pulsaciones, captura de contraseñas ni ejecución remota arbitraria.
7. Privilegios elevados solo cuando sean necesarios, explicados y aprobados mediante UAC.
8. Cifrado en tránsito, límites de solicitudes y protección anti-abuso.

## Compilar y publicar

Consulta [docs/BUILDING.md](docs/BUILDING.md).

## Arquitectura y roadmap

- Arquitectura: docs/ARCHITECTURE.md
- Roadmap: docs/ROADMAP.md
- Política de seguridad: SECURITY.md
- Contribuir: CONTRIBUTING.md
- Avisos de terceros: THIRD_PARTY_NOTICES.md

## Limitaciones conocidas

- P2P no funciona en todas las combinaciones de NAT, CGNAT, firewalls y redes.
- TURN puede ser necesario y consume ancho de banda.
- Cloudflare Tunnel no debe tratarse como un relay de vídeo ilimitado.
- La web oficial no puede alcanzar por sí sola un Host desconectado o inaccesible.
- No se promete funcionamiento en todos los países o redes sin pruebas reales.

---

**NEXUS Remote — Your device. Your permission. Your control.**
