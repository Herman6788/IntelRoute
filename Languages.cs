using System;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Win32;

partial class IntelRoute
{
    static bool reload;
    static int language = ReadLanguage();
    static int ReadLanguage()
    {
        var culture = CultureInfo.CurrentUICulture.Name;
        int fallback =
            culture.StartsWith("zh")
                ? (culture.Contains("CN") || culture.Contains("SG") || culture.Contains("Hans") ? 1 : 0)
                : 2;
        var saved = Registry.GetValue(@"HKEY_CURRENT_USER\Software\IntelRoute", "Language", fallback);
        return saved is int && (int)saved >= 0 && (int)saved <= 2 ? (int)saved : fallback;
    }
    static string T(string key)
    {
        switch (key)
        {
        case " · 手動":
            return language == 0 ? key : language == 1 ? " · 手动" : " · Manual";
        case "排除":
            return language == 0 ? key : language == 1 ? "排除" : "Excluded";
        case "Intel · 自動":
            return language == 0 ? key : language == 1 ? "Intel · 自动" : "Intel · Auto";
        case " · 原有":
            return language == 0 ? key : language == 1 ? " · 原有" : " · Existing";
        case "保留手動選擇":
            return language == 0 ? key : language == 1 ? "保留手动选择" : "User override";
        case "待分流":
            return language == 0 ? key : language == 1 ? "待分配" : "Pending";
        case "自動分流":
            return language == 0 ? key : language == 1 ? "自动分配" : "Automatic routing";
        case "登入時啟動":
            return language == 0 ? key : language == 1 ? "登录时启动" : "Start at sign-in";
        case "未偵測到兩張指定顯示卡":
            return language == 0   ? key
                   : language == 1 ? "未检测到 Intel 核显和 NVIDIA 显卡"
                                   : "Intel integrated and NVIDIA graphics required";
        case "自動分流中":
            return language == 0 ? key : language == 1 ? "自动分配中" : "Automatic routing on";
        case "已暫停":
            return language == 0 ? key : language == 1 ? "已暂停" : "Auto routing off";
        case "   ·   已自動設定 ":
            return language == 0 ? key : language == 1 ? "   ·   已自动设置 " : "   ·   Auto preferences: ";
        case " 項   ·   ":
            return language == 0 ? key : language == 1 ? " 项   ·   " : "   ·   ";
        case "檢查失敗  ":
            return language == 0 ? key : language == 1 ? "检查失败  " : "Scan failed: ";
        case "運作中":
            return language == 0 ? key : language == 1 ? "运行中" : "Active";
        case "請查看狀態":
            return language == 0 ? key : language == 1 ? "请查看状态" : "Check status";
        case "暫停分流並撤銷本工具的自動及手動 GPU 偏好？原有設定會保留。":
            return language == 0   ? key
                   : language == 1 ? "暂停分配并撤销本工具的自动及手动 GPU 偏好？原有设置会保留。"
                                   : "Pause automatic routing and undo IntelRoute changes? Previous " +
                                     "preferences will be preserved.";
        case "還原分流":
            return language == 0 ? key : language == 1 ? "还原设置" : "Restore preferences";
        case "查看分流清單":
            return language == 0 ? key : language == 1 ? "查看分配列表" : "Show app list";
        case "還原並暫停…":
            return language == 0 ? key : language == 1 ? "还原并暂停…" : "Restore and pause…";
        case "結束工具":
            return language == 0 ? key : language == 1 ? "退出工具" : "Exit IntelRoute";
        case "選擇程式使用的顯示卡":
            return language == 0 ? key : language == 1 ? "选择应用使用的显卡" : "Choose a GPU for each app";
        case ("選取一個程式，再按上方選項。手動偏好優先，重開該程式後生效。GPU Unlock 及 Idle Guard " +
              "受保護。"):
            return language == 0 ? key
                   : language == 1
                       ? "选择应用后点击上方选项。手动偏好优先，重开应用后生效。GPU Unlock 和 Idle Guard " +
                         "受保护。"
                       : "Select an app and choose a preference above. Manual choices take priority. " +
                         "Restart the app to apply. GPU Unlock and Idle Guard are excluded.";
        case "應用程式 GPU 偏好":
            return language == 0 ? key : language == 1 ? "应用 GPU 偏好" : "App GPU preferences";
        case "程式":
            return language == 0 ? key : language == 1 ? "应用" : "App";
        case "偏好":
            return language == 0 ? key : language == 1 ? "偏好" : "Preference";
        case "路徑或套件識別碼":
            return language == 0 ? key : language == 1 ? "路径或包标识符" : "Path or package ID";
        case "收起至工作列":
            return language == 0 ? key : language == 1 ? "最小化到托盘" : "Hide to tray";
        case "立即檢查":
            return language == 0 ? key : language == 1 ? "立即检查" : "Scan now";
        case "設定":
            return language == 0 ? key : language == 1 ? "设置" : "Settings";
        case "受保護的程式，未作修改。":
            return language == 0   ? key
                   : language == 1 ? "受保护的应用，未作修改。"
                                   : "Protected app. No changes made.";
        case "無法安全修改此偏好。":
            return language == 0   ? key
                   : language == 1 ? "无法安全修改此偏好。"
                                   : "This preference cannot be edited safely.";
        case "此程式受保護，無法分流。":
            return language == 0   ? key
                   : language == 1 ? "此应用受保护，无法分配。"
                                   : "IntelRoute excludes this app.";
        case "請先確認兩張顯示卡均已啟用。":
            return language == 0   ? key
                   : language == 1 ? "请先确认两张显卡均已启用。"
                                   : "Enable both GPUs before changing preferences.";
        case "未能套用設定":
            return language == 0 ? key : language == 1 ? "无法应用设置" : "Could not apply preference";
        case "Windows 決定":
            return language == 0 ? key : language == 1 ? "Windows 决定" : "Let Windows decide";
        case "Intel 省電":
            return language == 0 ? key : language == 1 ? "Intel 节能" : "Intel power saving";
        case "NVIDIA 高效能":
            return language == 0 ? key : language == 1 ? "NVIDIA 高性能" : "NVIDIA high performance";
        case "＋ 加入程式…":
            return language == 0 ? key : language == 1 ? "＋ 添加应用…" : "+ Add app…";
        case "撤銷手動":
            return language == 0 ? key : language == 1 ? "撤销手动" : "Undo manual";
        case "手動":
            return language == 0 ? key : language == 1 ? "手动" : "Manual";
        case "選擇桌面程式，再選顯示卡":
            return language == 0   ? key
                   : language == 1 ? "选择桌面应用，再选择显卡"
                                   : "Select an app, then choose a GPU";
        case "Windows 程式 (*.exe)|*.exe":
            return language == 0   ? key
                   : language == 1 ? "Windows 应用 (*.exe)|*.exe"
                                   : "Windows apps (*.exe)|*.exe";

        default:
            return key;
        }
    }
    void AddLanguage(FlowLayoutPanel bar)
    {
        var picker =
            new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 138,
                           AccessibleName = "Language / 語言 / 语言", Margin = new Padding(8, 8, 8, 0) };
        picker.Items.AddRange(new string[] { "繁體中文", "简体中文", "English" });
        picker.SelectedIndex = language;
        picker.SelectionChangeCommitted += (s, e) =>
        {
            if (picker.SelectedIndex == language)
                return;
            language = picker.SelectedIndex;
            State.SetValue("Language", language);
            reload = true;
            ExitThread();
        };
        bar.Controls.Add(picker);
    }
    [System.Runtime.InteropServices.DllImport(
        "kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, ExactSpelling = true)]
    static extern int GetPackagesByPackageFamily(string family, ref uint count, IntPtr names, ref uint length,
                                                 IntPtr buffer);
    static bool Installed(string id)
    {
        uint count = 0, length = 0;
        return GetPackagesByPackageFamily(id.Split('!')[0], ref count, IntPtr.Zero, ref length,
                                          IntPtr.Zero) == 122 &&
               count > 0;
    }
}
