# Roadmap

El roadmap es orientativo. Una fase no se considera terminada hasta tener código, pruebas y documentación verificables.

## Fase 0 — Fundamentos
- [x] Crear repositorio y documentación inicial.
- [x] Definir consentimiento y permisos como requisitos.
- [ ] Elegir stack Windows y web.
- [ ] Modelo de amenazas y revisión de privacidad.
- [ ] CI básico y análisis de dependencias.

## Fase 1 — Prototipo local
- [ ] Host Windows visible, iniciado y detenido por el usuario.
- [ ] Compartir pantalla localmente con indicador persistente.
- [ ] Viewer de solo visualización en red local.
- [ ] Aprobación manual de cada solicitud.
- [ ] Desconexión y revocación probadas.

## Fase 2 — Sesiones seguras
- [ ] ID público y secreto de invitación aleatorio.
- [ ] Tokens de sesión efímeros y revocables.
- [ ] Permisos separados para pantalla, ratón y teclado.
- [ ] Expiración, límites de intentos y protección anti-abuso.
- [ ] Pruebas de autorización del lado Host.

## Fase 3 — WebRTC
- [ ] Señalización autenticada.
- [ ] Conexión P2P usando ICE/STUN.
- [ ] Métricas de latencia, FPS y calidad.
- [ ] TURN opcional para redes incompatibles.
- [ ] Manejo de pérdida de red y reconexión segura.

## Fase 4 — Rutas alternativas
- [ ] Integración opcional con Cloudflare Tunnel.
- [ ] Punto de entrada de respaldo en la web oficial.
- [ ] Monitor de salud de servicios y selección de ruta.
- [ ] Reautenticación al cambiar de ruta.
- [ ] Documentar límites, costes y escenarios no compatibles.

## Fase 5 — Experiencia completa
- [ ] Panel de sesión con pantalla y opciones.
- [ ] Pantalla completa y resolución adaptable.
- [ ] Audio remoto opcional.
- [ ] Portapapeles y transferencia de archivos con consentimiento.
- [ ] Diseño responsive para tablets y móviles.

## Fase 6 — Calidad y distribución
- [ ] Pruebas de seguridad y permisos.
- [ ] Pruebas en distintas redes y escenarios NAT.
- [ ] Instalador firmado cuando sea viable.
- [ ] Actualizaciones verificadas y reversibles.
- [ ] Documentación de instalación y solución de problemas.

## Fuera de alcance por defecto
- Acceso silencioso o sin consentimiento.
- Ocultar la actividad de la aplicación.
- Desactivar antivirus o controles del sistema.
- Prometer funcionamiento ilimitado o en todas las redes.
