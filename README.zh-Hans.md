# IntelRoute

[繁體中文](README.zh-Hant.md) · **简体中文** · [English](README.md)

用 Intel 核显处理浏览器、聊天和办公应用，为本地 AI 推理留出更多 NVIDIA 显存。

[下载 Windows x64 版](https://github.com/Herman6788/IntelRoute/releases/latest) · [MIT 许可](LICENSE)

## 使用方法

1. 将 ZIP 解压到固定文件夹，打开 **IntelRoute.exe**。程序未经数字签名，也可自行编译。
2. 在窗口底部选择简体中文、繁體中文或 English。下次打开时会记住选择。
3. 选中应用，或点击「添加应用」选择桌面程序。选择「Intel 节能」、「NVIDIA 高性能」或「Windows 决定」，再重启该应用。
4. 在「设置」中开启「自动分配」后，每两分钟检查一次已知应用。首次启动默认关闭，也可以选择登录时启动。

列表显示保存的偏好。可在任务管理器的 GPU 引擎列检查实际使用情况。自动分配会保留已有设置。应用更新后如果路径改变，可能需要重新指定。

## 还原和移除

「撤销手动」可还原单个应用。如果自动分配仍开启，原先没有偏好的白名单应用可能再次被设为节能。移除前先点击「还原并暂停」，取消登录时启动，从托盘退出工具，再删除文件夹。

## 兼容性和隐私

建议 Windows 10／11 x64、.NET Framework 4.8、Intel 核显和 NVIDIA 独显。已在 Intel UHD 搭配 RTX 4090 Laptop 上测试。请先确认 Windows 图形设置中的节能和高性能选项对应正确。外接显示器仍可能占用独显显存。

设置仅保存在当前用户的注册表中。工具不发送遥测数据，不改驱动或功耗。按名称或路径排除 GPU Unlock、Idle Guard、Python 和 Strata。可在源码目录通过 PowerShell 运行 **.\build.ps1** 编译和测试。
