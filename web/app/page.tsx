"use client";

import { useState } from "react";

export default function Home() {
  const [deviceId, setDeviceId] = useState("");
  const [invite, setInvite] = useState("");
  const [tab, setTab] = useState<"connect" | "session">("connect");

  return (
    <main className="app-shell">
      <header className="topbar">
        <a className="brand" href="#"><span className="brand-mark">N</span><span>NEXUS</span><small>REMOTE</small></a>
        <div className="top-status"><i /> SERVICIO NO DISPONIBLE</div>
      </header>

      <section className="intro">
        <div className="eyebrow">REMOTE ACCESS · CONSENT FIRST</div>
        <h1>Conecta tus<br /><span>dispositivos.</span></h1>
        <p>Acceso remoto con aprobación visible y permisos controlados por la persona que comparte su equipo.</p>
      </section>

      <section className="main-grid">
        <aside className="panel connect-panel">
          <div className="panel-heading"><div><small>CONEXIÓN</small><h2>Unirse a un equipo</h2></div><span className="number">01</span></div>
          <div className="tabs">
            <button className={tab === "connect" ? "tab active" : "tab"} onClick={() => setTab("connect")}>Conectar</button>
            <button className={tab === "session" ? "tab active" : "tab"} onClick={() => setTab("session")}>Mi sesión</button>
          </div>
          {tab === "connect" ? (
            <div className="form-area">
              <label htmlFor="device-id">ID del dispositivo</label>
              <input id="device-id" value={deviceId} onChange={e => setDeviceId(e.target.value)} placeholder="Introduce el ID que te compartieron" autoComplete="off" />
              <label htmlFor="invite-code">Contraseña de invitación</label>
              <input id="invite-code" type="password" value={invite} onChange={e => setInvite(e.target.value)} placeholder="Contraseña temporal" autoComplete="off" />
              <button className="primary" disabled>Conectar <span>↗</span></button>
              <div className="inline-warning"><b>Conexiones aún no habilitadas</b><br />El servicio de señalización y la validación de invitaciones todavía no están implementados. No se enviará ninguna solicitud.</div>
            </div>
          ) : (
            <div className="empty-state"><div className="empty-icon">⌁</div><b>No hay una sesión activa</b><p>Cuando la conexión real esté disponible, aquí podrás consultar su estado y permisos.</p></div>
          )}
          <div className="privacy-note"><span>◈</span> El Host siempre debe aprobar cada solicitud.</div>
        </aside>

        <section className="panel viewer-panel">
          <div className="panel-heading"><div><small>ESCRITORIO REMOTO</small><h2>Pantalla compartida</h2></div><span className="session-pill">● DESCONECTADO</span></div>
          <div className="remote-screen">
            <div className="screen-symbol">▣</div>
            <b>Esperando una conexión autorizada</b>
            <p>La pantalla del otro dispositivo aparecerá aquí después de establecer una sesión WebRTC real.</p>
          </div>
          <div className="session-tools">
            <div><small>LATENCIA</small><b>—</b></div><div><small>FPS</small><b>—</b></div><div><small>CALIDAD</small><b>—</b></div>
          </div>
          <div className="permission-row"><span>Ratón</span><b>Pendiente</b><span>Teclado</span><b>Pendiente</b></div>
        </section>
      </section>

      <section className="trust-grid">
        <article><span>01</span><b>Aprobación obligatoria</b><p>El anfitrión acepta o rechaza cada solicitud.</p></article>
        <article><span>02</span><b>Permisos independientes</b><p>Ver pantalla, ratón y teclado se autorizan por separado.</p></article>
        <article><span>03</span><b>Control visible</b><p>El anfitrión puede revocar permisos y desconectar.</p></article>
      </section>
      <footer><span>NEXUS REMOTE · PREVIEW</span><span>Interfaz preparada · Motor de conexión en desarrollo</span></footer>
    </main>
  );
}
