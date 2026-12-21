"use client";

import { useState } from "react";

export default function Home() {
  const [deviceId, setDeviceId] = useState("");
  const [requested, setRequested] = useState(false);

  function requestAccess(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!deviceId.trim()) return;
    setRequested(true);
  }

  return (
    <main className="shell">
      <nav className="topbar">
        <a className="brand" href="#"><span className="brandMark">N</span>NEXUS<span>REMOTE</span></a>
        <span className="status"><i /> Prototipo de interfaz</span>
      </nav>

      <section className="hero">
        <div className="eyebrow">CONEXIÓN REMOTA · CONSENTIMIENTO PRIMERO</div>
        <h1>Tu dispositivo.<br /><em>Tu permiso.</em> Tu control.</h1>
        <p className="lead">Solicita acceso a un equipo remoto. La persona que lo administra debe aceptar la conexión y elegir los permisos.</p>

        <div className="workspace">
          <div className="panel connect">
            <div className="panelHead"><div><small>INICIAR SESIÓN</small><h2>Conectar a un dispositivo</h2></div><span className="step">01</span></div>
            <form onSubmit={requestAccess}>
              <label htmlFor="device">ID del dispositivo</label>
              <input id="device" value={deviceId} onChange={e => {setDeviceId(e.target.value); setRequested(false);}} placeholder="Ej. NX-4F8A-29C1" autoComplete="off" />
              <button type="submit">Solicitar acceso <span>↗</span></button>
            </form>
            {requested && <div className="notice">Interfaz de demostración: todavía no se envió ninguna solicitud real. El servicio de señalización aún no está conectado.</div>}
            <div className="secure"><span>⌑</span> La conexión real requerirá aprobación en el Host.</div>
          </div>

          <div className="panel preview">
            <div className="panelHead"><div><small>VISOR REMOTO</small><h2>Vista de sesión</h2></div><span className="live">● SIN SESIÓN</span></div>
            <div className="screen">
              <div className="screenIcon">▣</div>
              <strong>Esperando una conexión</strong>
              <span>La pantalla remota aparecerá aquí cuando exista una sesión autorizada.</span>
            </div>
            <div className="metrics"><div><small>LATENCIA</small><b>— ms</b></div><div><small>CALIDAD</small><b>—</b></div><div><small>FPS</small><b>—</b></div></div>
          </div>
        </div>
      </section>

      <section className="features">
        <div><b>01 / Aprobación del Host</b><p>Nadie entra sin que el anfitrión acepte.</p></div>
        <div><b>02 / Permisos separados</b><p>Visualización y control no son lo mismo.</p></div>
        <div><b>03 / Desconexión inmediata</b><p>El anfitrión puede cerrar la sesión.</p></div>
      </section>
      <footer><span>NEXUS REMOTE · EARLY PROTOTYPE</span><span>La conexión WebRTC y la señalización aún no están implementadas.</span></footer>
    </main>
  );
}
