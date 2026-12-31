using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Sniper Elite 4 - 3 Allies setup")]
[assembly: AssemblyProduct("Sniper Elite 4 - 3 Allies")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

class Installer
{
    // SE4AIM 0.7.1 as its author published it.
    const string OriginalHash = "bc7eabf1a82be31044861dd42d7a9c12e792d2b86d80f438c6ce5efb7e52d77b";
    // The same file with one byte changed: HostSlotHear.StartCamQuiet returns at once,
    // so kill cams are no longer kept on the shooter's screen only.
    const int CamByte = 97324;
    const string InstalledHash = "280b9e846b8cf653ea59d82ce3c142e280dcae51dacd15867d6c0a72ac19a86c";
    const string GameExe = "SniperElite4_DX12.exe";
    const string IconName = "Sniper Elite 4 - 3 Allies.lnk";

    public string GameBin;
    public string SaveDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SniperElite4");
    public string BackupRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SE4 3 Allies save backups");
    public string ShortcutDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

    string ModExe { get { return Path.Combine(GameBin, "SE4AIM.exe"); } }
    string MissionDir { get { return Path.Combine(GameBin, "missions", "on_the_double"); } }
    string Shortcut { get { return Path.Combine(ShortcutDir, IconName); } }

    public bool GameFound { get { return GameBin != null && File.Exists(Path.Combine(GameBin, GameExe)); } }
    public bool Installed { get { return GameFound && File.Exists(ModExe); } }

    public void FindGame()
    {
        var roots = new List<string>();
        using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
        {
            var path = key == null ? null : key.GetValue("SteamPath") as string;
            if (!string.IsNullOrEmpty(path)) roots.Add(path);
        }
        roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam"));
        foreach (var root in roots.ToArray())
        {
            var list = Path.Combine(root, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(list)) continue;
            foreach (Match m in Regex.Matches(File.ReadAllText(list), "\"path\"\\s+\"([^\"]+)\""))
                roots.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
        }
        foreach (var root in roots)
        {
            var bin = Path.Combine(root.Replace('/', '\\'), @"steamapps\common\Sniper Elite 4\bin");
            if (File.Exists(Path.Combine(bin, GameExe))) { GameBin = bin; return; }
        }
    }

    void CheckReady()
    {
        if (!GameFound) throw new Exception("Sniper Elite 4 was not found. Install it in Steam first, then open this again.");
        foreach (var p in Process.GetProcesses())
            if (p.ProcessName.StartsWith("SniperElite4", StringComparison.OrdinalIgnoreCase) || p.ProcessName.Equals("SE4AIM", StringComparison.OrdinalIgnoreCase))
                if (!IgnoreRunningGame) throw new Exception("Close Sniper Elite 4 first, then try again.");
    }

    // Set only by the tests, which use a fake game folder.
    public bool IgnoreRunningGame;

    public string Install()
    {
        CheckReady();
        var mod = Resource("mod/SE4AIM.exe");
        if (Hash(mod) != OriginalHash) throw new Exception("This setup file is damaged. Download it again. Nothing was installed.");
        mod[CamByte] = 0x2A;
        if (Hash(mod) != InstalledHash) throw new Exception("This setup file is damaged. Download it again. Nothing was installed.");

        bool saved = BackUpSaves();
        File.WriteAllBytes(ModExe, mod);
        const string prefix = "mod/missions/";
        foreach (var name in Assembly.GetExecutingAssembly().GetManifestResourceNames())
        {
            if (!name.StartsWith(prefix)) continue;
            var target = Path.Combine(GameBin, "missions", name.Substring(prefix.Length).Replace('/', '\\'));
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.WriteAllBytes(target, Resource(name));
        }
        if (!File.Exists(ModExe) || Hash(File.ReadAllBytes(ModExe)) != InstalledHash)
            throw new Exception("The mod did not copy correctly. Your antivirus may have blocked it.");
        MakeShortcut();
        return "Installed. Start the game with the desktop icon \"Sniper Elite 4 - 3 Allies\"."
            + (saved ? " Your saves were backed up to Documents." : "");
    }

    public string Remove()
    {
        CheckReady();
        if (File.Exists(ModExe)) File.Delete(ModExe);
        if (Directory.Exists(MissionDir)) Directory.Delete(MissionDir, true);
        if (File.Exists(Shortcut)) File.Delete(Shortcut);
        return "The mod is removed. Your saves and backups were not touched.";
    }

    bool BackUpSaves()
    {
        var saves = Path.Combine(SaveDir, "PC_ProfileSaves");
        if (!Directory.Exists(saves)) return false;
        var baseName = Path.Combine(BackupRoot, DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss"));
        var to = baseName;
        for (int i = 2; Directory.Exists(to); i++) to = baseName + " (" + i + ")";
        foreach (var file in Directory.GetFiles(saves, "*", SearchOption.AllDirectories))
        {
            var copy = Path.Combine(to, "PC_ProfileSaves", file.Substring(saves.Length + 1));
            Directory.CreateDirectory(Path.GetDirectoryName(copy));
            File.Copy(file, copy);
            if (Hash(File.ReadAllBytes(file)) != Hash(File.ReadAllBytes(copy)))
                throw new Exception("The save backup did not copy correctly. Nothing was installed.");
        }
        return true;
    }

    void MakeShortcut()
    {
        var type = Type.GetTypeFromProgID("WScript.Shell");
        var shell = Activator.CreateInstance(type);
        var link = type.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { Shortcut });
        Action<string, object> set = (n, v) => link.GetType().InvokeMember(n, BindingFlags.SetProperty, null, link, new[] { v });
        set("TargetPath", ModExe);
        set("WorkingDirectory", GameBin);
        set("IconLocation", Path.Combine(GameBin, GameExe) + ",0");
        link.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
    }

    public static byte[] Resource(string name)
    {
        using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using (var m = new MemoryStream()) { s.CopyTo(m); return m.ToArray(); }
    }

    static string Hash(byte[] data)
    {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
    }
}

class SetupForm : Form
{
    readonly Installer installer;
    readonly Label status = new Label();
    readonly Button install = new Button();
    readonly Button remove = new Button();

    static readonly Color Ink = Color.FromArgb(236, 232, 220), Ground = Color.FromArgb(38, 42, 36), Accent = Color.FromArgb(200, 60, 44);

    public SetupForm(Installer installer)
    {
        this.installer = installer;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Sniper Elite 4 - 3 Allies";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(480, 300);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Ground;
        ForeColor = Ink;
        Font = new Font("Segoe UI", 10f);

        var title = new Label { Text = "3 Allies for Sniper Elite 4", Font = new Font("Segoe UI Semibold", 17f), AutoSize = true, Location = new Point(24, 22) };
        var about = new Label { Text = "Play the campaign with 3 players on the same team.\nAll 3 players need to install this.", Location = new Point(27, 66), Size = new Size(426, 44) };
        status.Location = new Point(27, 122);
        status.Size = new Size(426, 72);

        Style(install, Accent, new Point(27, 206), 270);
        Style(remove, Color.FromArgb(62, 68, 58), new Point(309, 206), 144);
        remove.Text = "Remove";
        install.Click += delegate { Run(installer.Install); };
        remove.Click += delegate { Run(installer.Remove); };

        var licence = new LinkLabel { Text = "Uses SE4AIM 0.7.1 by adiwrites-stack (licence)", AutoSize = true, Location = new Point(25, 264), Font = new Font("Segoe UI", 9f), LinkColor = Ink, ActiveLinkColor = Color.White };
        licence.LinkClicked += delegate { MessageBox.Show(this, System.Text.Encoding.UTF8.GetString(Installer.Resource("mod/LICENSE")), "SE4AIM licence"); };

        Controls.AddRange(new Control[] { title, about, status, install, remove, licence });
        AcceptButton = install;
        Refresh(installer.GameFound ? "Game found: " + installer.GameBin : "Sniper Elite 4 was not found. Install it in Steam first, then open this again.");
    }

    static void Style(Button b, Color back, Point at, int width)
    {
        b.Location = at;
        b.Size = new Size(width, 42);
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = back;
        b.ForeColor = Color.White;
        b.Font = new Font("Segoe UI Semibold", 11f);
    }

    void Refresh(string message)
    {
        status.Text = message;
        install.Text = installer.Installed ? "Install again / update" : "Install";
        install.Visible = installer.GameFound;
        remove.Visible = installer.Installed;
    }

    void Run(Func<string> work)
    {
        Cursor = Cursors.WaitCursor;
        string message;
        try { message = work(); }
        catch (Exception e) { message = e.Message; }
        Cursor = Cursors.Default;
        Refresh(message);
    }

    bool quiet;
    protected override bool ShowWithoutActivation { get { return quiet; } }

    // Draws the window off screen, so a test never covers what the user is doing.
    public void SavePicture(string path)
    {
        quiet = true;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-5000, -5000);
        ShowInTaskbar = false;
        Show();
        Application.DoEvents();
        using (var b = new Bitmap(Width, Height)) { DrawToBitmap(b, new Rectangle(0, 0, Width, Height)); b.Save(path); }
    }
}

static class Program
{
    // With no arguments it opens the window. For tests and scripts:
    //   --install | --remove | --picture <file>  [--game <bin>] [--saves <dir>] [--backups <dir>] [--desktop <dir>]
    [STAThread]
    static int Main(string[] args)
    {
        var installer = new Installer();
        string action = null, picture = null;
        for (int i = 0; i < args.Length; i++)
        {
            bool more = i + 1 < args.Length;
            if (args[i] == "--install" || args[i] == "--remove") action = args[i];
            else if (args[i] == "--picture" && more) picture = args[++i];
            else if (args[i] == "--game" && more) installer.GameBin = args[++i];
            else if (args[i] == "--saves" && more) installer.SaveDir = args[++i];
            else if (args[i] == "--backups" && more) installer.BackupRoot = args[++i];
            else if (args[i] == "--desktop" && more) installer.ShortcutDir = args[++i];
            else if (args[i] == "--ignore-running-game") installer.IgnoreRunningGame = true;
            else return 2;
        }
        if (installer.GameBin == null) installer.FindGame();
        if (action != null)
        {
            try { Console.WriteLine(action == "--install" ? installer.Install() : installer.Remove()); return 0; }
            catch (Exception e) { Console.WriteLine("STOPPED: " + e.Message); return 1; }
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (var form = new SetupForm(installer))
        {
            if (picture != null) form.SavePicture(picture);
            else Application.Run(form);
        }
        return 0;
    }
}
