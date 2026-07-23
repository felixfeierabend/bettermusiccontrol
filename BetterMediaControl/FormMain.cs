using System.Reflection;
using System.Runtime.InteropServices;

namespace BetterMediaControl
{
    public partial class FormMain : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private NotifyIcon playPauseIcon;
        private NotifyIcon prevIcon;
        private NotifyIcon nextIcon;
        private ContextMenuStrip trayMenu = new ContextMenuStrip();

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        private const int KEYEVENTF_KEYUP = 0x0002;
        private const byte VK_NEXT_TRACK = 0xB0;
        private const byte VK_PREV_TRACK = 0xB1;
        private const byte VK_PLAY_PAUSE = 0xB3;

        public FormMain()
        {
            trayMenu.Items.Add("Exit", null, (s, e) => Exit());

            prevIcon = new NotifyIcon()
            {
                Icon = LoadEmbeddedIcon("skip_prev.ico"),
                Text = "Previous Track",
                ContextMenuStrip = trayMenu,
                Visible = true
            };
            prevIcon.Click += (s, e) => SendMediaKey(VK_PREV_TRACK);

            playPauseIcon = new NotifyIcon()
            {
                Icon = LoadEmbeddedIcon("play_pause.ico"),
                Text = "Play/Pause Track",
                ContextMenuStrip = trayMenu,
                Visible = true
            };
            playPauseIcon.Click += (s, e) => SendMediaKey(VK_PLAY_PAUSE);

            nextIcon = new NotifyIcon()
            {
                Icon = LoadEmbeddedIcon("skip_next.ico"),
                Text = "Next Track",
                ContextMenuStrip = trayMenu,
                Visible = true
            };
            nextIcon.Click += (s, e) => SendMediaKey(VK_NEXT_TRACK);

            trayIcon = new NotifyIcon()
            {
                Icon = LoadEmbeddedIcon("music.ico"),
                ContextMenuStrip = trayMenu,
                Text = "Better Media Controller",
                Visible = true
            };            

        }

        private void Exit()
        {
            trayIcon.Visible = false;
            playPauseIcon.Visible = false;
            prevIcon.Visible = false;
            nextIcon.Visible = false;

            prevIcon.Dispose();
            playPauseIcon.Dispose();
            nextIcon.Dispose();
            trayIcon.Dispose();


            Application.Exit();
        }

        private void SendMediaKey(byte keyCode)
        {
            keybd_event(keyCode, 0, 0, 0);
            keybd_event(keyCode, 0, KEYEVENTF_KEYUP, 0);
        }

        private Icon LoadEmbeddedIcon(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();

            string fullResourcePath = $"BetterMediaControl.Resources.{resourceName}";

            using (Stream? stream = assembly.GetManifestResourceStream(fullResourcePath))
            {
                if (stream == null)
                {
                    throw new FileNotFoundException($"Icon '{fullResourcePath}' wurde nicht als eingebettete Ressource gefunden.");
                }
                return new Icon(stream);
            }

        }
    }
}
