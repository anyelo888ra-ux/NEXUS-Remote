# Política de seguridad

## Principios

NEXUS Remote está diseñado para acceso remoto autorizado. El anfitrión debe ver y aprobar cada solicitud, conocer los permisos concedidos y poder terminar la sesión localmente.

## Reportar una vulnerabilidad

No publiques credenciales, tokens, datos personales ni detalles explotables en issues públicos. Hasta que se habilite un canal privado específico, contacta al mantenedor mediante las opciones privadas de contacto disponibles en el perfil de GitHub e incluye:

- Descripción y alcance del problema.
- Versión o commit afectado.
- Pasos mínimos para reproducirlo en un entorno propio.
- Impacto observado y mitigaciones posibles.

No pruebes vulnerabilidades contra equipos o cuentas de terceros.

## Requisitos para contribuciones

- Nunca incluir secretos, claves privadas, contraseñas o tokens reales.
- No añadir ejecución oculta, persistencia encubierta ni captura sin aviso.
- No eludir UAC, antivirus, controles de acceso o consentimiento.
- Validar autorización en el Host/backend, no solo en la interfaz.
- Usar dependencias mantenidas y revisar sus licencias.
- Añadir pruebas para autenticación, autorización, expiración y revocación.
- Minimizar registros y evitar guardar contenido de pantalla o archivos transferidos.

## Respuesta a incidentes

Una versión afectada debe poder desactivar sesiones, revocar credenciales y publicar una actualización verificable. Los usuarios deben poder desconectar el Host inmediatamente.
