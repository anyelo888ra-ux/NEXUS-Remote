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

## Releases automáticas

Al publicar una etiqueta con formato `v*` (por ejemplo `v0.1.0`), GitHub Actions compila Host y Viewer. Si ambos trabajos terminan correctamente, crea una GitHub Release con dos ZIP descargables.

Las compilaciones de `main`, pull requests y ejecuciones manuales solo generan artefactos de CI; no publican una Release.

## Alcance de esta versión

El Host actual es un prototipo de interfaz WinForms y el Viewer es una maqueta web estática. Todavía no implementan señalización, WebRTC, captura/transmisión remota ni control de entrada. No distribuirlos como si fueran una herramienta de acceso remoto funcional.
