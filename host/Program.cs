using System.Drawing;
using System.Windows.Forms;

namespace NexusRemote.Host;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HostWindow());
    }
}

internal sealed class HostWindow : Form
{
    private readonly Color surface = Color.FromArgb(20, 29, 46);
    private readonly Color muted = Color.FromArgb(151, 165, 190);

    public HostWindow()
    {
        Text = "NEXUS Remote";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 600);
        Size = new Size(900, 680);
        BackColor = Color.FromArgb(9, 14, 26);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        Padding = new Padding(24);

        var header = new Label { Text = "NEXUS  /  REMOTE", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(157, 174, 255), AutoSize = true, Location = new Point(26, 22) };
        var title = new Label { Text = "Centro de dispositivos", Font = new Font("Segoe UI", 25, FontStyle.Bold), AutoSize = true, Location = new Point(24, 62) };
        var subtitle = new Label { Text = "Administra este equipo y prepara sesiones autorizadas.", ForeColor = muted, AutoSize = true, Location = new Point(28, 112) };
        var tabs = new TabControl { Location = new Point(24, 158), Size = new Size(820, 430), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
        tabs.Appearance = TabAppearance.Normal;

        var device = new TabPage("Mi equipo") { BackColor = Color.FromArgb(12, 19, 33), ForeColor = Color.White };
        var connect = new TabPage("Conectar") { BackColor = Color.FromArgb(12, 19, 33), ForeColor = Color.White };
        var activity = new TabPage("Actividad") { BackColor = Color.FromArgb(12, 19, 33), ForeColor = Color.White };

        device.Controls.Add(CardTitle("IDENTIDAD DEL DISPOSITIVO", "Este equipo"));
        device.Controls.Add(InfoBox("ID del dispositivo", "Aún no disponible", 28, 100));
        device.Controls.Add(InfoBox("Contraseña de invitación", "Aún no disponible", 28, 190));
        device.Controls.Add(InfoBox("Estado del Host", "● Servicio de conexión no instalado", 28, 280));
        device.Controls.Add(new Label { Text = "Las credenciales solo aparecerán cuando el servicio de conexión real esté activo y pueda validarlas.", ForeColor = muted, AutoSize = false, Size = new Size(700, 48), Location = new Point(30, 360) });

        connect.Controls.Add(CardTitle("NUEVA SESIÓN", "Conectar a otro equipo"));
        connect.Controls.Add(FieldLabel("ID del dispositivo", 32, 104));
        connect.Controls.Add(ReadOnlyField("El servicio de señalización aún no está disponible", 32, 132));
        connect.Controls.Add(FieldLabel("Contraseña / invitación", 32, 196));
        connect.Controls.Add(ReadOnlyField("La validación de invitaciones aún no está implementada", 32, 224));
        connect.Controls.Add(new Label { Text = "La conexión se habilitará cuando exista señalización autenticada y el Host remoto pueda aprobar la solicitud.", ForeColor = muted, AutoSize = false, Size = new Size(700, 55), Location = new Point(32, 292) });

        activity.Controls.Add(CardTitle("SESIÓN Y SEGURIDAD", "Actividad reciente"));
        activity.Controls.Add(new Label { Text = "No hay sesiones activas.\n\nCuando se implemente la conexión, aquí aparecerán las solicitudes, permisos concedidos y eventos de desconexión.", ForeColor = muted, AutoSize = false, Size = new Size(700, 120), Location = new Point(32, 105) });

        tabs.TabPages.AddRange([device, connect, activity]);
        Controls.AddRange([header, title, subtitle, tabs]);
        var footer = new Label { Text = "PROTOTIPO DE INTERFAZ · SIN CONEXIONES DE RED ACTIVAS", ForeColor = Color.FromArgb(120, 136, 164), AutoSize = true, Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Location = new Point(28, 610) };
        Controls.Add(footer);
    }

    private Control CardTitle(string eyebrow, string title) => new Label { Text = eyebrow + "\n" + title, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(28, 25) };
    private Control FieldLabel(string text, int x, int y) => new Label { Text = text, ForeColor = muted, AutoSize = true, Location = new Point(x, y) };
    private Control ReadOnlyField(string text, int x, int y) => new TextBox { Text = text, ReadOnly = true, Location = new Point(x, y), Size = new Size(680, 38), BackColor = surface, ForeColor = muted, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };
    private Control InfoBox(string label, string value, int x, int y)
    {
        var panel = new Panel { Location = new Point(x, y), Size = new Size(700, 72), BackColor = surface };
        panel.Controls.Add(new Label { Text = label.ToUpperInvariant(), ForeColor = Color.FromArgb(139, 155, 184), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(14, 10) });
        panel.Controls.Add(new Label { Text = value, ForeColor = Color.White, Font = new Font("Segoe UI", 11), AutoSize = true, Location = new Point(14, 34) });
        return panel;
    }
}
