using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

static class Setup {
    const string Name = "The Last Bellway";
    const string RegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\LastBellway";
    static readonly string Home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", Name);
    static readonly string Link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), Name + ".lnk");

    static void Extract(string name) {
        using (var src = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using (var dest = File.Create(Path.Combine(Home, name))) { src.CopyTo(dest); }
    }

    [STAThread]
    static int Main(string[] args) {
        try {
            if (args.Length == 1 && args[0] == "/uninstall") {
                if (MessageBox.Show("Remove The Last Bellway from this PC?", Name, MessageBoxButtons.YesNo) != DialogResult.Yes) return 0;
                string temp = Path.Combine(Path.GetTempPath(), "Bellway-Remove-" + Guid.NewGuid() + ".exe");
                File.Copy(Application.ExecutablePath, temp);
                Process.Start(temp, "/remove " + Process.GetCurrentProcess().Id);
                return 0;
            }
            if (args.Length == 2 && args[0] == "/remove") {
                int pid;
                if (!int.TryParse(args[1], out pid)) return 1;
                try { using (var parent = Process.GetProcessById(pid)) { parent.WaitForExit(5000); } }
                catch (ArgumentException) { }
                File.Delete(Link);
                foreach (string file in new[] { "Bellway.exe", "index.html", "Setup.exe" }) File.Delete(Path.Combine(Home, file));
                if (Directory.Exists(Home) && Directory.GetFileSystemEntries(Home).Length == 0) Directory.Delete(Home);
                Registry.CurrentUser.DeleteSubKeyTree(RegistryPath, false);
                MoveFileEx(Application.ExecutablePath, null, 4);
                return 0;
            }
            if (MessageBox.Show("Install The Last Bellway for your Windows account?", Name, MessageBoxButtons.OKCancel) != DialogResult.OK) return 0;
            Directory.CreateDirectory(Home);
            Extract("Bellway.exe");
            Extract("index.html");
            string maintenance = Path.Combine(Home, "Setup.exe");
            if (!String.Equals(maintenance, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase))
                File.Copy(Application.ExecutablePath, maintenance, true);
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic shortcut = shell.CreateShortcut(Link);
            shortcut.TargetPath = Path.Combine(Home, "Bellway.exe");
            shortcut.WorkingDirectory = Home;
            shortcut.Save();
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath)) {
                key.SetValue("DisplayName", Name);
                key.SetValue("DisplayVersion", "0.3.0");
                key.SetValue("UninstallString", "\"" + maintenance + "\" /uninstall");
                key.SetValue("DisplayIcon", Path.Combine(Home, "Bellway.exe"));
            }
            if (MessageBox.Show("Installed. Play now?", Name, MessageBoxButtons.YesNo) == DialogResult.Yes)
                Process.Start(Path.Combine(Home, "Bellway.exe"));
            return 0;
        } catch (Exception error) {
            MessageBox.Show(error.Message, Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern bool MoveFileEx(string existing, string destination, int flags);
}


