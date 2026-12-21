# Arquitectura inicial

## Estado actual

- **Windows Host:** C# WinForms sobre .NET 10 (host/). Es solo una interfaz local; todavía no genera una identidad de conexión ni acepta sesiones.
- **Web Viewer:** Next.js + React + TypeScript (web/). Es una interfaz estática; todavía no puede conectarse a un Host.
- **CI/CD:** GitHub Actions compila ambos componentes; las etiquetas v* publican ZIPs en GitHub Releases.

No mostrar IDs, contraseñas, latencia, FPS ni estados de conexión inventados. La interfaz debe indicar claramente cuándo una función todavía no está disponible.

## Experiencia objetivo

### Windows Host — Mi equipo
- Crear una identidad de dispositivo al iniciar el servicio de Host real.
- Mostrar un ID público estable y una contraseña/invitación temporal aleatoria, revocable y con caducidad.
- Ocultar el secreto por defecto; permitir revelar/copiar/regenerar con confirmación.
- Mostrar estado real: detenido, iniciando, esperando aprobación, conectado o error.
- Mostrar cada solicitud entrante con identidad de sesión, permisos solicitados y botones explícitos para aceptar o rechazar.
- Mantener un indicador visible durante toda la sesión y un botón local para desconectar inmediatamente.
- No generar ni mostrar credenciales hasta que el Host de red esté realmente escuchando y pueda validarlas.

### Viewer — Conectar a otro equipo
- Campos para ID del dispositivo y contraseña/invitación.
- Validación real contra el servicio de señalización; nunca fingir que se envió una solicitud.
- Mostrar estados reales: validando, esperando aprobación, conectado, rechazado, expirado o error.
- No guardar secretos en URL, localStorage, telemetría ni registros.
- El Viewer no puede concederse permisos a sí mismo: el Host es la autoridad.

## Arquitectura de red prevista

    Windows Host ── autenticación ── Servicio de señalización
          │                                  │
          └──────── WebRTC / ICE ────────────┘
                         │
                  Viewer en navegador
                         │
              TURN opcional como relay

- La señalización autentica participantes y coordina el intercambio SDP/ICE; no concede permisos.
- WebRTC transporta medios/datos cifrados. P2P se intenta cuando la red lo permite; TURN puede ser necesario y tener coste.
- Cloudflare Tunnel puede ser una ruta de entrada opcional, sujeto a disponibilidad y límites del proveedor.
- La web pública por sí sola no puede alcanzar un Host que esté desconectado o sin ruta de red.

## Permisos y control remoto

Permisos independientes por sesión:
- `view_screen`: ver pantalla.
- `control_pointer`: enviar movimiento y botones del ratón.
- `control_keyboard`: enviar eventos de teclado.
- `clipboard`: portapapeles, si se implementa.
- `file_transfer`: transferencia de archivos, desactivada por defecto.

El Host valida cada evento y permiso antes de aplicarlo. El control debe detenerse al revocar permisos, perder autenticación o finalizar la sesión.

### Cursor y teclado visibles
- El movimiento del cursor remoto debe producirse mediante eventos reales de puntero autorizados; el cursor normal aparecerá en la captura de pantalla del Host.
- El Viewer puede mostrar un indicador discreto de actividad de teclado (por ejemplo, “teclado remoto activo” o una tecla recibida) solo durante una sesión autorizada.
- No crear un keylogger, no guardar secuencias de teclas, no capturar contraseñas y no enviar eventos fuera de la sesión activa.
- El Host debe poder revocar teclado y ratón por separado y mantener siempre un control local de emergencia.

## Seguridad y privacidad

- Consentimiento explícito del Host para cada sesión.
- TLS para APIs y señalización; WebRTC cifrado.
- ID público separado de los secretos. Invitaciones de alta entropía, expirables, revocables y limitadas por intentos.
- Tokens de sesión efímeros y limitados a permisos.
- Secretos fuera del repositorio, URLs, frontend y logs.
- Límites de solicitudes, expiración y protección anti-abuso.
- Sin acceso oculto, persistencia encubierta ni ejecución remota arbitraria.
- No solicitar privilegios de administrador salvo para una función explicada que realmente los necesite; usar el flujo UAC de Windows.

## Etapas de implementación

1. Host real con identidad, secreto temporal, almacenamiento protegido y estado de escucha.
2. Servicio de señalización autenticado y flujo de invitación/aceptación.
3. WebRTC de solo visualización, primero en una red de prueba.
4. Permisos de ratón y teclado separados, con revocación y pruebas.
5. TURN opcional, reconexión segura, métricas reales y rutas alternativas.
6. Instalador, actualizaciones verificadas, pruebas de seguridad y distribución.

No declarar una etapa terminada por tener solo su interfaz: debe tener implementación, pruebas y documentación.
