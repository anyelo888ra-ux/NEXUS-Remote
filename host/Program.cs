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
    private readonly Label status;
    private readonly Button startButton;
    private readonly Button stopButton;

    public HostWindow()
    {
        Text = "NEXUS Remote — Windows Host";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(620, 480);
        Size = new Size(760, 570);
        BackColor = Color.FromArgb(13, 18, 32);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        
        var title = new Label {
            Text = "NEXUS Remote",
            Font = new Font("Segoe UI Semibold", 25, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(28, 24)
        };
        var subtitle = new Label {
            Text = "Windows Host · Prototipo local",
            ForeColor = Color.FromArgb(160, 174, 198),
            AutoSize = true,
            Location = new Point(32, 72)
        };
        status = new Label {
            Text = "●  Host detenido",
            ForeColor = Color.FromArgb(248, 184, 78),
            AutoSize = true,
            Location = new Point(32, 126),
            Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold)
        };
        var info = new Label {
            Text = "Esta versión inicial prepara la aplicación de Windows.\n" +
                   "Todavía no crea conexiones remotas ni transmite pantalla.\n\n" +
                   "Las sesiones futuras deberán requerir aprobación visible\n" +
                   "y permisos separados para cada participante.",
            ForeColor = Color.FromArgb(207, 216, 232),
            AutoSize = true,
            Location = new Point(32, 170)
        };
        startButton = new Button {
            Text = "Iniciar Host local",
            Location = new Point(32, 300),
            Size = new Size(190, 44),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(91, 104, 245),
            ForeColor = Color.White
        };
        stopButton = new Button {
            Text = "Detener",
            Location = new Point(234, 300),
            Size = new Size(130, 44),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(45, 55, 75),
            ForeColor = Color.White,
            Enabled = false
        };
        var footer = new Label {
            Text = "No se instala como servicio · No requiere administrador · Sin acceso oculto",
            ForeColor = Color.FromArgb(130, 145, 170),
            AutoSize = true,
            Location = new Point(32, 390)
        };

        startButton.Click += (_, _) => {
            status.Text = "●  Host local preparado (sin conexión remota)";
            status.ForeColor = Color.FromArgb(105, 210, 155);
            startButton.Enabled = false;
            stopButton.Enabled = true;
        };
        stopButton.Click += (_, _) => StopHost();

        Controls.AddRange([title, subtitle, status, info, startButton, stopButton, footer]);
        FormClosing += (_, _) => StopHost();
    }

    private void StopHost()
    {
        status.Text = "●  Host detenido";
        status.ForeColor = Color.FromArgb(248, 184, 78);
        startButton.Enabled = true;
        stopButton.Enabled = false;
    }
}
