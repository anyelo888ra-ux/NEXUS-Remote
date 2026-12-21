# Arquitectura inicial

## Stack del prototipo

- **Windows Host:** C# WinForms sobre .NET 10 (host/). La publicación CI produce un ejecutable autocontenido para Windows x64.
- **Web Viewer:** Next.js + React + TypeScript (web/), con exportación estática para poder alojarla en un sitio estático.
- **CI/CD:** GitHub Actions compila ambos componentes; las etiquetas v* publican ZIPs en GitHub Releases.
- **Licencia del código propio:** MIT. Las dependencias mantienen sus licencias originales; consultar THIRD_PARTY_NOTICES.md.

Este stack es una base de desarrollo, no la arquitectura completa de conexión remota. El Host y Viewer actuales son prototipos de interfaz.

## Componentes previstos

    Windows Host
      ├─ UI de consentimiento y permisos
      ├─ Captura de pantalla autorizada
      ├─ Agente de sesión visible
      └─ WebRTC peer
             │
             ├── P2P directo (preferido cuando funciona)
             └── TURN (relay opcional; puede tener coste)

    Web Viewer ── HTTPS ── Web oficial / frontend
                              │
                              └── Servicio de señalización
                                   ├─ autenticación
                                   ├─ solicitudes pendientes
                                   ├─ aprobación del Host
                                   └─ intercambio SDP/ICE

## Responsabilidades

- Frontend web: interfaz y controles visuales. No es autoridad de permisos.
- Servicio de señalización: autentica participantes y coordina WebRTC. No debe transportar vídeo cuando P2P funciona.
- Host: autoridad final de cada sesión. Verifica credenciales, muestra solicitudes, aplica permisos y puede desconectar.
- Canal multimedia: WebRTC cifrado. TURN retransmite tráfico cifrado cuando sea necesario.

## Rutas alternativas

1. Cloudflare Tunnel puede publicar un endpoint autorizado, sujeto a disponibilidad y condiciones del proveedor.
2. La web oficial puede ser una segunda puerta de entrada a la señalización. No sustituye automáticamente un túnel si el Host no tiene una ruta entrante.
3. WebRTC intenta conectividad directa usando ICE/STUN.
4. TURN puede actuar como ruta de retransmisión si está configurado y disponible.

La aplicación debe comprobar salud y latencia, cambiar de ruta de forma segura y volver a autenticar la sesión. Nunca debe asumir que una URL alternativa conserva permisos o identidad.

## Identidad y autorización

- ID de dispositivo: identificador público, no secreto.
- Secreto de invitación: aleatorio, de alta entropía, revocable y almacenado de forma segura.
- Token de sesión: efímero, limitado a una sesión y a un conjunto de permisos.
- Los permisos se validan en el Host; parámetros URL como permissions=control no conceden privilegios.
- El Host acepta cada solicitud y puede cambiar o revocar permisos durante la sesión.

## Permisos independientes

- view_screen: ver pantalla.
- control_pointer: controlar ratón.
- control_keyboard: controlar teclado.
- clipboard: portapapeles, si se implementa.
- file_transfer: transferencia de archivos, desactivada por defecto.
- elevated_actions: funciones específicas que requieren aprobación UAC.

## Privacidad y seguridad

- TLS para APIs y señalización.
- Secretos fuera del repositorio y del frontend.
- Rate limiting, expiración de invitaciones y protección anti-abuso.
- Indicador persistente de sesión activa en Host.
- Botón local de emergencia y cierre de conexiones.
- No ejecutar PowerShell oculto ni mecanismos de persistencia encubiertos.
- No instalar servicios ni solicitar administrador sin explicar el motivo y pedir consentimiento.

## Pendientes técnicos

Elegir servicio de señalización, proveedor TURN, almacenamiento seguro de secretos, estrategia de actualizaciones y política de telemetría. Evaluar licencias y costes antes de incorporar bibliotecas.
