# Compilar NEXUS Remote

## Windows Host

Requisitos: Windows 10/11, .NET 10 SDK.

Desde la raíz del repositorio:

```powershell
dotnet publish host/NexusRemote.Host.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o artifacts/windows-x64
```

El ejecutable se genera en `artifacts/windows-x64/NEXUS-Remote.exe`.

## Web Viewer

Requisitos: Node.js 22 y npm.

```powershell
cd web
npm install
npm run typecheck
npm run build
```

La web estática se exporta en `web/out/`.

## GitHub Pages

El workflow `.github/workflows/pages.yml` compila el Viewer y prepara un artefacto de Pages en cada push a `main` o ejecución manual.

- En GitHub Free, Pages requiere que el repositorio sea público. Dar permisos de Actions no elimina esa restricción.
- Si el repositorio es público, entra en **Settings → Pages** y selecciona **GitHub Actions** como método de publicación.
- El workflow omite el despliegue mientras el repositorio sea privado, pero puede generar el artefacto de compilación.
- La URL esperada para este repositorio será `https://anyelo888ra-ux.github.io/NEXUS-Remote/`.
- La compilación de Pages usa el prefijo `/NEXUS-Remote`; Vercel y el desarrollo local mantienen la ruta raíz.

No cambies el repositorio a público sin revisar antes que no haya secretos, tokens, datos privados ni archivos personales en el historial.

## Releases automáticas

Al publicar una etiqueta con formato `v*` (por ejemplo `v0.1.0`), GitHub Actions compila Host y Viewer. Si ambos trabajos terminan correctamente, crea una GitHub Release con dos ZIP descargables.

Las compilaciones de `main`, pull requests y ejecuciones manuales solo generan artefactos de CI; no publican una Release.

## Alcance de esta versión

El Host actual es un prototipo de interfaz WinForms y el Viewer es una maqueta web estática. Todavía no implementan señalización, WebRTC, captura/transmisión remota ni control de entrada. No distribuirlos como si fueran una herramienta de acceso remoto funcional.
