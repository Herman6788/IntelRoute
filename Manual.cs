using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;
using System.Linq;
using System.Text.RegularExpressions;

partial class IntelRoute
{
    static bool Editable(string id)
    {
        if (Store.Contains(id))
            return true;
        if (!Regex.IsMatch(id, @"^[a-zA-Z]:\\") || !id.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ||
            id.Contains(".."))
            return false;
        var path = id.ToLowerInvariant();
        var compact = Regex.Replace(path, "[^a-z0-9]", "");
        if (new[] { "unlock", "idleguard", "strata", "python", "nvidia", "cuda", "ollama", "comfyui",
                    "windowsapps", "nvpwr", "intelroute", "llamacpp", "lmstudio" }
                .Any(compact.Contains))
            return false;
        if (path.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows).ToLowerInvariant() +
                            "\\"))
            return false;
        return !Regex.IsMatch(Path.GetFileName(path),
                              @"^(nvcontainer|msedgewebview2|powershell|pwsh|cmd|node|wscript|cscript|dwm|" +
                              @"explorer|csrss|svchost|rundll32|llama-server|llama-cli)\.exe$");
    }
    static string LabelFor(object value)
    {
        var m = Regex.Match(value as string ?? "", @"(?:^|;)\s*GpuPreference=([012])(?:;|$)",
                            RegexOptions.IgnoreCase);
        return !m.Success ? "Windows" : new[] { "Windows", "Intel", "NVIDIA" }[int.Parse(m.Groups[1].Value)];
    }
    static void Choose(RegistryKey p, RegistryKey h, string id, int choice)
    {
        if (!Editable(id) || choice < 0 || choice > 2)
            throw new InvalidOperationException(T("受保護的程式，未作修改。"));
        object old = p.GetValue(id, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        if (old != null && p.GetValueKind(id) != RegistryValueKind.String)
            throw new InvalidOperationException(T("無法安全修改此偏好。"));
        string rest = string.Join(
            ";", ((string)old ?? "")
                     .Split(';')
                     .Where(x => x.Length > 0 && !x.TrimStart().StartsWith(
                                                     "GpuPreference=", StringComparison.OrdinalIgnoreCase)));
        string next = "GpuPreference=" + choice + ";" + (rest.Length == 0 ? "" : rest + ";");
        using (var b = h.CreateSubKey("Before")) using (var last = h.CreateSubKey("Last"))
        {
            if (last.GetValue(id) == null || !object.Equals(old, last.GetValue(id)))
            {
                if (old == null || (Target.Equals(old) && object.Equals(h.GetValue(id), "owned")))
                    b.DeleteValue(id, false);
                else
                    b.SetValue(id, old);
            }
            last.SetValue(id, next);
            p.SetValue(id, next);
            h.SetValue(id, "chosen");
        }
    }
    static void Revert(RegistryKey p, RegistryKey h, string id)
    {
        if (!Editable(id) || !object.Equals(h.GetValue(id), "chosen"))
            return;
        using (var b = h.CreateSubKey("Before")) using (var last = h.CreateSubKey("Last"))
        {
            var previous = b.GetValue(id);
            if (last.GetValue(id) != null && object.Equals(p.GetValue(id), last.GetValue(id)))
            {
                if (previous == null)
                    p.DeleteValue(id, false);
                else
                    p.SetValue(id, previous);
                h.DeleteValue(id, false);
            }
            else
                h.SetValue(id, "manual");
            b.DeleteValue(id, false);
            last.DeleteValue(id, false);
        }
    }
    string Selected
    {
        get {
            return list.SelectedItems.Count == 1 ? list.SelectedItems[0].SubItems[2].Text : null;
        }
    }
    void SelectApp(string id)
    {
        foreach (ListViewItem row in list.Items)
            if (string.Equals(row.SubItems[2].Text, id, StringComparison.OrdinalIgnoreCase))
            {
                row.Selected = true;
                row.Focused = true;
                row.EnsureVisible();
                break;
            }
    }
    void Change(string id, int mode)
    {
        if (id == null)
            return;
        try
        {
            if (!Editable(id))
            {
                MessageBox.Show(form, T("此程式受保護，無法分流。"), "IntelRoute");
                return;
            }
            if (mode > 0 && !Hardware())
                throw new InvalidOperationException(T("請先確認兩張顯示卡均已啟用。"));
            using (var p = Registry.CurrentUser.CreateSubKey(Pref)) using (var h =
                                                                               State.CreateSubKey("History"))
            {
                if (mode < 0)
                    Revert(p, h, id);
                else
                    Choose(p, h, id, mode);
            }
            Scan();
            SelectApp(id);
            list.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(form, ex.Message, T("未能套用設定"));
        }
    }
    readonly string[] modes = { T("Windows 決定"), T("Intel 省電"), T("NVIDIA 高效能") };
    FlowLayoutPanel ManualBar()
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, WrapContents = false,
                                          AutoScroll = true };
        var add = new Button { Text = T("＋ 加入程式…"), AutoSize = true, MinimumSize = new Size(115, 36),
                               UseVisualStyleBackColor = true };
        panel.Controls.Add(add);
        var pick = new ContextMenuStrip();
        for (int i = 0; i < 4; i++)
        {
            int choice = i == 3 ? -1 : i;
            var b = new Button { Text = i == 3 ? T("撤銷手動") : modes[i], AutoSize = true,
                                 MinimumSize = new Size(103, 36), UseVisualStyleBackColor = true,
                                 Enabled = false };
            panel.Controls.Add(b);
            b.Click += (s, a) => Change(Selected, choice);
            list.SelectedIndexChanged += (s, a) =>
            {
                b.Enabled = Selected != null &&
                            (choice >= 0 || list.SelectedItems[0].SubItems[1].Text.EndsWith(T("手動")));
            };
            if (choice >= 0)
                pick.Items.Add(modes[i], null, (s, a) => Change((string)pick.Tag, choice));
        }
        add.Click += (s, a) =>
        {
            using (var dlg = new OpenFileDialog { Title = T("選擇桌面程式，再選顯示卡"),
                                                  Filter = T("Windows 程式 (*.exe)|*.exe"),
                                                  CheckFileExists = true })
            {
                if (dlg.ShowDialog(form) != DialogResult.OK)
                    return;
                if (!Editable(dlg.FileName))
                {
                    MessageBox.Show(form, T("此程式受保護，無法分流。"), "IntelRoute");
                    return;
                }
                pick.Tag = dlg.FileName;
                pick.Show(add, 0, add.Height);
            }
        };
        list.MultiSelect = false;
        list.DoubleClick += (s, a) =>
        {
            if (Selected != null)
            {
                pick.Tag = Selected;
                pick.Show(Cursor.Position);
            }
        };
        return panel;
    }
    static void TestManual(RegistryKey p, RegistryKey h, string id)
    {
        foreach (string bad in new[] { "GPU-Unlock.exe", "Idle_Guard.exe", "pythonw.exe", "strata.exe",
                                       "nvpwr.exe", "Universal-GPU-Unlock.exe", "msedgewebview2.exe" })
            if (Editable(Path.Combine(Roots[0], bad)))
                throw new Exception(bad);
        p.SetValue(id, "GpuPreference=2;AutoHDREnable=1;");
        Choose(p, h, id, 1);
        Choose(p, h, id, 0);
        Assign(p, h, id, true);
        if (!object.Equals(p.GetValue(id), "GpuPreference=0;AutoHDREnable=1;"))
            throw new Exception("pinned");
        Revert(p, h, id);
        if (!object.Equals(p.GetValue(id), "GpuPreference=2;AutoHDREnable=1;"))
            throw new Exception("restore");
        p.DeleteValue(id);
        Assign(p, h, id, true);
        Choose(p, h, id, 2);
        Undo(p, h);
        if (p.GetValue(id) != null)
            throw new Exception("auto undo");
        var other = @"D:\Apps\Extra.exe";
        Choose(p, h, other, 1);
        p.SetValue(other, "GpuPreference=2;");
        Undo(p, h);
        if (!object.Equals(p.GetValue(other), "GpuPreference=2;"))
            throw new Exception("external");
    }
}
