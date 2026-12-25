using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.Win32;
using System.Management;
using System.Threading;
using System.Linq;

partial class IntelRoute : ApplicationContext
{
    const string Pref = @"Software\Microsoft\DirectX\UserGpuPreferences", Own = @"Software\IntelRoute",
                 Run = @"Software\Microsoft\Windows\CurrentVersion\Run", Target = "GpuPreference=1;";
    static readonly string Cmd = "\"" + Application.ExecutablePath + "\" /tray";
    static readonly string[] Names =
        ("chrome msedge firefox brave vivaldi opera ego Weixin WeChat WeChatAppEx Telegram Signal Discord " +
         "Slack Zoom Notion OneDrive GoogleDriveFS Dropbox aDrive shandianshuo clash-verge Excel WinWord " +
         "POWERPNT Outlook ONENOTE PDFXEdit PXCEditor AcroRd32 FoxitPDFReader pdf24 Spotify vlc " +
         "PotPlayerMini64 Thunderbird 7zFM WinRAR")
            .Split(' ');
    static readonly string[] Store = {
        "Microsoft.OutlookForWindows_8wekyb3d8bbwe!Microsoft.OutlookforWindows",
        "MSTeams_8wekyb3d8bbwe!MSTeams",
        "DuckDuckGo.DesktopBrowser_ya2fgkz3nks94!App",
        "5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App",
        "OpenAI.Codex_2p2nqsd0c76g0!App",
        "OpenAI.ChatGPT-Desktop_2p2nqsd0c76g0!ChatGPT",
        "NousResearch.HermesBundled_e60prshbsznhj!HermesBundled",
        "Claude_pzs8sxrjxfjjc!Claude"
    };
    static string Local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    static string[] Roots = { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                              Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), Local,
                              Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) };
    static bool Allowed(string path)
    {
        if (Store.Contains(path))
            return true;
        if (!Roots.Any(r => r.Length > 0 && path.StartsWith(r + "\\", StringComparison.OrdinalIgnoreCase)))
            return false;
        if (!path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || path.Contains(".."))
            return false;
        string lower = path.ToLowerInvariant();
        if (new[] { "unlock", "idle_guard", "idleguard", "idle guard", "nvidia", "strata", "python",
                    "windowsapps", "cuda", "ollama", "comfyui", ".venv" }
                .Any(lower.Contains))
            return false;
        return Names.Contains(Path.GetFileNameWithoutExtension(path), StringComparer.OrdinalIgnoreCase) ||
               Path.GetFileName(path).Equals("Grok Bot.exe", StringComparison.OrdinalIgnoreCase);
    }
    static SortedSet<string> Find()
    {
        var set = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var id in Store)
            if (Installed(id))
                set.Add(id);
        string drive = Path.Combine(Roots[0], @"Google\Drive File Stream");
        if (Directory.Exists(drive))
            foreach (var dir in Directory.GetDirectories(drive))
            {
                string file = Path.Combine(dir, "GoogleDriveFS.exe");
                if (File.Exists(file) && Allowed(file))
                    set.Add(file);
            }
        foreach (var p in Process.GetProcesses())
            using (p)
            {
                try
                {
                    if (Names.Contains(p.ProcessName, StringComparer.OrdinalIgnoreCase) ||
                        p.ProcessName == "Grok Bot")
                    {
                        string s = p.MainModule.FileName;
                        if (Allowed(s))
                            set.Add(s);
                    }
                }
                catch (System.ComponentModel.Win32Exception)
                {
                }
                catch (InvalidOperationException)
                {
                }
            }
        foreach (string name in Names)
            using (var k = Registry.CurrentUser.OpenSubKey(
                       @"Software\Microsoft\Windows\CurrentVersion\App Paths\" + name + ".exe"))
            {
                if (k != null)
                {
                    var s = (k.GetValue("") as string ?? "").Trim('"');
                    if (File.Exists(s) && Allowed(s))
                        set.Add(s);
                }
            }
        foreach (string r in Roots)
        {
            foreach (var f in new[] { @"Google\Chrome\Application\chrome.exe",
                                      @"Microsoft\Edge\Application\msedge.exe",
                                      @"Microsoft OneDrive\OneDrive.exe", @"Microsoft\OneDrive\OneDrive.exe",
                                      @"Mozilla Firefox\firefox.exe",
                                      @"Citro Labs\ego lite\Application\ego.exe", @"Grok Bot\Grok Bot.exe",
                                      @"Clash Verge\clash-verge.exe", @"Shandianshuo\shandianshuo.exe",
                                      @"Tencent\Weixin\Weixin.exe", @"PDF-XChange\PDF Editor\PXCEditor.exe",
                                      @"7-Zip\7zFM.exe", @"WinRAR\WinRAR.exe", @"VideoLAN\VLC\vlc.exe",
                                      "EXCEL.EXE", "WINWORD.EXE", "POWERPNT.EXE", "OUTLOOK.EXE",
                                      "ONENOTE.EXE" })
            {
                var s = Path.Combine(r, f.Contains("\\") ? f : @"Microsoft Office\root\Office16\" + f);
                if (File.Exists(s) && Allowed(s))
                    set.Add(s);
            }
        }
        return set;
    }
    static bool Hardware()
    {
        bool intel = false, rtx = false;
        using (var query = new ManagementObjectSearcher("SELECT Name,ConfigManagerErrorCode FROM " +
                                                        "Win32_VideoController")) using (
            var result = query.Get()) foreach (ManagementObject obj in result) using (obj)
        {
            if (Convert.ToInt32(obj["ConfigManagerErrorCode"]) != 0)
                continue;
            string n = (string)obj["Name"];
            intel |= n.Contains("Intel") &&
                     (n.Contains("UHD") || n.Contains("Iris") || n.Contains("HD Graphics") ||
                      n.Contains("Arc(TM) Graphics") || n.Contains("Intel(R) Graphics"));
            rtx |= n.Contains("NVIDIA");
        }
        return intel && rtx;
    }
    static string Assign(RegistryKey prefs, RegistryKey history, string id, bool apply)
    {
        if (Editable(id) && object.Equals(history.GetValue(id), "chosen"))
            return LabelFor(prefs.GetValue(id)) + T(" · 手動");
        if (!Allowed(id))
            return T("排除");
        var v = prefs.GetValue(id, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        var mark = history.GetValue(id) as string;
        if (mark == "owned" && !Target.Equals(v))
        {
            history.SetValue(id, "manual");
            mark = "manual";
        }
        if (mark == "owned")
            return T("Intel · 自動");
        if (v != null)
            return LabelFor(v) + T(" · 原有");
        if (mark == "manual")
            return T("保留手動選擇");
        if (!apply)
            return T("待分流");
        history.SetValue(id, "owned");
        prefs.SetValue(id, Target, RegistryValueKind.String);
        return T("Intel · 自動");
    }
    static void Undo(RegistryKey prefs, RegistryKey history)
    {
        foreach (var id in history.GetValueNames())
        {
            if (object.Equals(history.GetValue(id), "chosen"))
            {
                Revert(prefs, history, id);
                continue;
            }
            if (!Allowed(id) || !object.Equals(history.GetValue(id), "owned"))
                continue;
            if (Target.Equals(prefs.GetValue(id)))
                prefs.DeleteValue(id, false);
            history.DeleteValue(id, false);
        }
    }
    static RegistryKey State = Registry.CurrentUser.CreateSubKey(Own);
    static bool Enabled
    {
        get {
            return (int)State.GetValue("Enabled", 0) == 1;
        }
        set {
            State.SetValue("Enabled", value? 1: 0);
        }
    }
    NotifyIcon tray = new NotifyIcon();
    Form form = new Form();
    ListView list = new ListView();
    Label status = new Label();
    ToolStripMenuItem toggle = new ToolStripMenuItem(T("自動分流")),
                      login = new ToolStripMenuItem(T("登入時啟動"));
    System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    EventWaitHandle show;
    void Scan()
    {
        try
        {
            bool ok = Hardware(), apply = ok && Enabled;
            var items = new List<ListViewItem>();
            int owned = 0;
            using (var prefs = Registry.CurrentUser.CreateSubKey(Pref)) using (
                var history = State.CreateSubKey("History"))
            {
                foreach (var id in Find().Union(history.GetValueNames(), StringComparer.OrdinalIgnoreCase))
                {
                    if (!Editable(id) || (!Allowed(id) && !object.Equals(history.GetValue(id), "chosen")))
                        continue;
                    var state = Assign(prefs, history, id, apply);
                    if (state == T("Intel · 自動"))
                        owned++;
                    var name = id.Contains("!") ? id.Split('_')[0] : Path.GetFileNameWithoutExtension(id);
                    if (name == "OpenAI.Codex")
                        name = "ChatGPT (Codex)";
                    if (name == "OpenAI.ChatGPT-Desktop")
                        name = "ChatGPT Classic";
                    if (name == "5319275A.WhatsAppDesktop")
                        name = "WhatsApp";
                    items.Add(new ListViewItem(new[] { name, state, id }) { ToolTipText = id });
                }
            }
            var saved = Selected;
            list.BeginUpdate();
            list.Items.Clear();
            list.Items.AddRange(items.ToArray());
            list.EndUpdate();
            if (saved != null)
                SelectApp(saved);
            status.Text = (!ok     ? T("未偵測到兩張指定顯示卡")
                           : apply ? T("自動分流中")
                                   : T("已暫停")) +
                          T("   ·   已自動設定 ") + owned + T(" 項   ·   ") +
                          DateTime.Now.ToString("HH:mm:ss");
        }
        catch (Exception ex)
        {
            status.Text = T("檢查失敗  ") + ex.Message;
        }
        toggle.Checked = Enabled;
        login.Checked = Cmd.Equals(Registry.GetValue(@"HKEY_CURRENT_USER\" + Run, "IntelRoute", null));
        tray.Text =
            "IntelRoute  ·  " + (status.Text.StartsWith(T("自動分流中")) ? T("運作中") : T("請查看狀態"));
    }
    void Open()
    {
        Scan();
        form.Show();
        form.WindowState = FormWindowState.Normal;
        form.Activate();
    }
    void Restore()
    {
        if (MessageBox.Show(T("暫停分流並撤銷本工具的自動及手動 GPU 偏好？原有設定會保留。"), T("還原分流"),
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            return;
        Enabled = false;
        using (var p = Registry.CurrentUser.CreateSubKey(Pref)) using (var h = State.CreateSubKey("History"))
            Undo(p, h);
        Scan();
    }
    IntelRoute(bool silent, EventWaitHandle e)
    {
        show = e;
        var menu = new ContextMenuStrip();
        menu.Items.Add(T("查看分流清單"), null, (s, a) => Open());
        menu.Items.Add(toggle);
        menu.Items.Add(login);
        toggle.Click += (s, a) =>
        {
            Enabled = !Enabled;
            Scan();
        };
        login.Click += (s, a) =>
        {
            using (var key = Registry.CurrentUser.CreateSubKey(Run))
            {
                if (login.Checked)
                    key.DeleteValue("IntelRoute", false);
                else
                    key.SetValue("IntelRoute", Cmd);
            }
            Scan();
        };
        menu.Items.Add(T("還原並暫停…"), null, (s, a) => Restore());
        menu.Items.Add(T("結束工具"), null, (s, a) => ExitThread());
        tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        form.Icon = tray.Icon;
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += (s, a) => Open();
        tray.Visible = true;
        form.Text = "IntelRoute";
        form.Font = new Font("Segoe UI", 10);
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ClientSize = new Size(970, 620);
        form.MinimumSize = new Size(850, 480);
        form.Padding = new Padding(20);
        form.BackColor = SystemColors.Window;
        form.ForeColor = SystemColors.WindowText;
        var title = new Label { Text = T("選擇程式使用的顯示卡"),
                                Font = new Font(form.Font.FontFamily, 16, FontStyle.Bold),
                                Dock = DockStyle.Top, Height = 42 };
        status.Dock = DockStyle.Top;
        status.Height = 34;
        var note =
            new Label { Text = T("選取一個程式，再按上方選項。手動偏好優先，重開該程式後生效。GPU Unlock " +
                                 "及 Idle Guard 受保護。"),
                        Dock = DockStyle.Bottom, Height = 56, TextAlign = ContentAlignment.MiddleLeft };
        list.View = View.Details;
        list.Dock = DockStyle.Fill;
        list.FullRowSelect = true;
        list.ShowItemToolTips = true;
        list.Sorting = SortOrder.Ascending;
        list.AccessibleName = T("應用程式 GPU 偏好");
        list.Columns.Add(T("程式"), 200);
        list.Columns.Add(T("偏好"), 160);
        list.Columns.Add(T("路徑或套件識別碼"), 680);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46,
                                        FlowDirection = FlowDirection.RightToLeft };
        foreach (var text in new[] { "收起至工作列", "立即檢查", "還原並暫停…", "設定" })
        {
            var btn = new Button { Tag = text,
                                   Text = T(text),
                                   AutoSize = true,
                                   Height = 36,
                                   MinimumSize = new Size(96, 36),
                                   UseVisualStyleBackColor = true };
            btn.Click += (s, a) =>
            {
                switch ((string)((Button)s).Tag)
                {
                case "設定":
                    menu.Show((Control)s, new Point(0, 0));
                    break;
                case "立即檢查":
                    Scan();
                    break;
                case "還原並暫停…":
                    Restore();
                    break;
                default:
                    form.Hide();
                    break;
                }
            };
            bar.Controls.Add(btn);
        }
        AddLanguage(bar);
        form.Controls.AddRange(new Control[] { list, ManualBar(), status, title, note, bar });
        form.FormClosing += (s, a) =>
        {
            if (a.CloseReason == CloseReason.UserClosing)
            {
                a.Cancel = true;
                form.Hide();
            }
        };
        var next = DateTime.UtcNow.AddMinutes(2);
        timer.Interval = 1000;
        timer.Tick += (s, a) =>
        {
            if (show.WaitOne(0))
                Open();
            if (DateTime.UtcNow >= next)
            {
                if (Enabled)
                    Scan();
                next = DateTime.UtcNow.AddMinutes(2);
            }
        };
        timer.Start();
        if (silent)
            Scan();
        else
            Open();
    }
    protected override void ExitThreadCore()
    {
        timer.Stop();
        timer.Dispose();
        tray.Visible = false;
        tray.Dispose();
        form.Dispose();
        base.ExitThreadCore();
    }
    static void Test()
    {
        string root = Own + @"\Test" + Guid.NewGuid().ToString("N");
        using (var p = Registry.CurrentUser.CreateSubKey(root)) using (var h = p.CreateSubKey("History"))
        {
            var id = Path.Combine(Roots[0], "Chrome.exe");
            foreach (var bad in new[] { "strata.exe", "pythonw.exe", "Idle Guard.exe",
                                        "GPU Unlock\\chrome.exe", "python.exe", "nvcontainer.exe",
                                        "msedgewebview2.exe", "unknown.exe" })
                if (Assign(p, h, Path.Combine(Roots[0], bad), true) != T("排除"))
                    throw new Exception(bad);
            Assign(p, h, id, true);
            if (!Target.Equals(p.GetValue(id)))
                throw new Exception("apply");
            Undo(p, h);
            if (p.GetValue(id) != null)
                throw new Exception("undo");
            p.SetValue(id, "GpuPreference=2;AutoHDR=1;");
            Assign(p, h, id, true);
            Undo(p, h);
            if (!"GpuPreference=2;AutoHDR=1;".Equals(p.GetValue(id)))
                throw new Exception("existing");
            p.DeleteValue(id);
            Assign(p, h, id, true);
            p.SetValue(id, "GpuPreference=2;");
            Undo(p, h);
            if (!"GpuPreference=2;".Equals(p.GetValue(id)))
                throw new Exception("manual");
            TestManual(p, h, id);
        }
        Registry.CurrentUser.DeleteSubKeyTree(root);
    }
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Contains("/test"))
        {
            for (language = 0; language < 3; language++)
                Test();
            return;
        }
        Application.EnableVisualStyles();
        bool first;
        using (var e = new EventWaitHandle(false, EventResetMode.AutoReset,
                                           @"Local\IntelRouteShow_" + Environment.UserName, out first))
        {
            if (!first)
            {
                if (!args.Contains("/tray"))
                    e.Set();
                return;
            }
            bool hidden = args.Contains("/tray");
            do
            {
                reload = false;
                using (var app = new IntelRoute(hidden, e)) Application.Run(app);
                hidden = false;
            } while (reload);
        }
    }
}
