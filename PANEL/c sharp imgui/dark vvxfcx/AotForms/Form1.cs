using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Client;
using ImGuiNET;
using Reborn;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AotForms
{
    public partial class Form1 : Form
    {


        IntPtr mainHandle;
        public Form1(IntPtr handle)
        {
            InitializeComponent();
            mainHandle = handle;

        }

        private void UpdateStatuss(string statusText, Color Color)
        {
            status.Text = statusText;
            noti.FillColor = Color;
        }

        private async Task LaunchCheat()
        {
            Config.Notif();


            var processes = Process.GetProcessesByName("HD-Player");

            if (processes.Length != 1)
            {
                MessageBox.Show("Open emulator.");
                return;
            }

            var process = processes[0];
            string mainModulePath = Path.GetDirectoryName(process.MainModule?.FileName);

            if (string.IsNullOrEmpty(mainModulePath))
            {
                MessageBox.Show("Reinstall emulator.");
                return;
            }

            var adbPath = Path.Combine(mainModulePath, "HD-Adb.exe");
            if (!File.Exists(adbPath))
            {
                MessageBox.Show("Adb not Found. Reinstall emulator.");
                return;
            }
            status.Text = "Connecting..";


            var adb = new Adb(adbPath);
            await adb.Kill();
            //await Task.Delay(500);
            if (!await adb.Start())
            {
                MessageBox.Show("Adb Error");
                Environment.Exit(0);
                return;
            }
            //await Task.Delay(500);
            var moduleAddr = await adb.FindModule("com.dts.freefireth", "libil2cpp.so");

            if (moduleAddr == 0)
            {
                MessageBox.Show("Go to Lobby then Logout then try to apply.");
                Environment.Exit(0);
                return;
            }

            status.Text = "Connected inject please..";
            Offsets.Il2Cpp = (uint)moduleAddr;
            Core.Handle = FindRenderWindow(mainHandle);



        }



        private async void loginBtn_Click(object sender, EventArgs e)
        {

        }

        private async void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            KillProcess("HD-Adb");
            await Task.Delay(2000);
            KillProcess("HD-Player");
            await Task.Delay(1000);
            Environment.Exit(0);
        }
        public void KillProcess(string processName)
        {
            var processes = Process.GetProcessesByName(processName);
            foreach (var process in processes)
            {
                process.Kill();
                process.WaitForExit();
            }
        }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        static IntPtr FindRenderWindow(IntPtr parent)
        {
            IntPtr renderWindow = IntPtr.Zero;
            WinAPI.EnumChildWindows(parent, (hWnd, lParam) =>
            {
                StringBuilder sb = new StringBuilder(256);
                WinAPI.GetWindowText(hWnd, sb, sb.Capacity);
                string windowName = sb.ToString();
                if (!string.IsNullOrEmpty(windowName))
                {
                    if (windowName != "HD-Player")
                    {
                        renderWindow = hWnd;
                    }
                }
                return true;
            }, IntPtr.Zero);

            return renderWindow;
        }
        private async void FormAh_Load(object sender, EventArgs e)
        {

        }
        // Define them outside the method if you want to access them globally
        ImFontPtr smallFont;
        ImFontPtr bigFont;

        private void connectbtn_Click(object sender, EventArgs e)
        {
            // Create ImGui context
            ImGui.CreateContext();
            ImGuiIOPtr io = ImGui.GetIO();

            // Embedded resource name (format: {DefaultNamespace}.{Folder}.{Filename})
            string resourceName = "Client.Fonts.poppins.extrabold.otf";

            // Load embedded font as stream
            using (Stream fontStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (fontStream == null)
                {
                    MessageBox.Show("Failed to load embedded font resource.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Copy to memory stream
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    fontStream.CopyTo(memoryStream);
                    byte[] fontData = memoryStream.ToArray();

                    unsafe
                    {
                        fixed (byte* fontPtr = fontData)
                        {
                            ImFontPtr smallFont = io.Fonts.AddFontFromMemoryTTF(new IntPtr(fontPtr), fontData.Length, 16f);
                            ImFontPtr bigFont = io.Fonts.AddFontFromMemoryTTF(new IntPtr(fontPtr), fontData.Length, 18f);

                            FontManager.SmallFont = smallFont;
                            FontManager.BigFont = bigFont;
                        }
                    }
                }
            }

            io.Fonts.Build();

            //MessageBox.Show("Fonts loaded from embedded resource!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LaunchCheat();
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            var esp = new ESP();
            await esp.Start();

            new Thread(Data.Work) { IsBackground = true }.Start();
            new Thread(Aimbot.Work) { IsBackground = true }.Start();
            new Thread(AimLockd.Start) { IsBackground = true }.Start();

            // new Thread(AimSilent.Work) { IsBackground = true }.Start();
            // new Thread(AimSilentV2.Work) { IsBackground = true }.Start();
            new Thread(UpPlayer.Work) { IsBackground = true }.Start();
            new Thread(TeleKil.Work) { IsBackground = true }.Start();
            new Thread(Aimsilentv2.Work) { IsBackground = true }.Start();
        }
    }
}
