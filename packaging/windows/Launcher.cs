using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

static class Launcher {
    [STAThread]
    static void Main() {
        string game = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "index.html");
        if (!File.Exists(game)) { MessageBox.Show("Run the installer again to restore the game.", "The Last Bellway"); return; }
        foreach (var folder in new[] { Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.LocalApplicationData }) {
            string edge = Path.Combine(Environment.GetFolderPath(folder), @"Microsoft\Edge\Application\msedge.exe");
            if (File.Exists(edge)) {
                Process.Start(edge, "--app=\"" + new Uri(game).AbsoluteUri + "\"");
                return;
            }
        }
        Process.Start(new ProcessStartInfo(game) { UseShellExecute = true });
    }
}