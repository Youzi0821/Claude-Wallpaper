<img src="docs/launcher.png" align="right" width="128" alt="橙发壁纸入口">

# Claude Wallpaper

把 Wallpaper Engine 里的动态壁纸放到 Windows 版 Claude 桌面窗口下方。点击橙发小挂件，就能搜索、预览缩略图和更换壁纸。

**[下载一键安装器 · Windows x64](https://github.com/Youzi0821/Claude-Wallpaper/releases/latest/download/ClaudeWallpaper-Setup.exe)** · [完整 ZIP 和校验文件](https://github.com/Youzi0821/Claude-Wallpaper/releases/latest) · [排查问题](#排查问题) · [English](#english)

独立社区项目。需自行安装 Claude 桌面端和 Steam 版 Wallpaper Engine，运行环境为 Windows x64 和 .NET Framework 4.8。发布包不含壁纸。

## 一键安装

> [!IMPORTANT]
> **看到“Windows 已保护你的电脑”或“未知发布者”？** 本项目的安装器和插件目前没有数字签名。Windows 可能无法验证发布者，[SmartScreen](https://learn.microsoft.com/zh-cn/windows/apps/package-and-deploy/smartscreen-reputation) 也可能因下载信誉不足而提醒你。单凭这类提示不能判定文件含有病毒。
>
> 只从[本项目的 Releases](https://github.com/Youzi0821/Claude-Wallpaper/releases) 下载。若安全软件明确检出木马、病毒等威胁，或校验值不一致，**请勿运行**，也不要关闭防护或添加排除项。

<details>
<summary>如何核对下载文件的 SHA-256？</summary>

在下载目录打开 PowerShell，运行下面的命令。如果下载的是 ZIP，请把文件名换成实际的 ZIP 文件名。

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\ClaudeWallpaper-Setup.exe
```

用记事本打开同一版本、同一文件名对应的 `.sha256` 文件，逐位比对开头的 64 个字符和命令输出的 `Hash` 值，忽略大小写。校验一致只能确认文件与发布页提供的校验值相符，不能证明程序绝对安全。

</details>

1. 首次使用 Claude 请先打开一次，再从应用菜单选择 **退出**。若有独立版壁纸伴侣，也从系统托盘退出。
2. 双击 **[ClaudeWallpaper-Setup.exe](https://github.com/Youzi0821/Claude-Wallpaper/releases/latest/download/ClaudeWallpaper-Setup.exe)**，等到安装完成提示。单文件已内置插件，无需下载其他文件。如果下载的是完整 ZIP，请先完整解压，再双击 **Install.cmd**。
3. 启动 Wallpaper Engine 和 Claude，单击右下角橙发人物，选择壁纸并点 **应用到 Claude**。可按名称或工坊 ID 搜索，也可在顶部切到 **画面调节** 实时调节模糊、亮度、对比度、饱和度、适配构图、水平翻转、透明度、暗化与播放速度（`0.25x–2.00x`）。只运行你信任的网页壁纸，网页脚本由 Wallpaper Engine 执行。

安装在当前用户的 `%LOCALAPPDATA%\ClaudeWallpaper\app`，不需要管理员权限。安装后可以移走下载文件。程序不会强制退出或自动重启 Claude。

安装器查找 Claude-Data、传统 Roaming 和 Windows 应用包本地缓存下的 Claude 配置。如果找到多份，请选择实际使用的配置文件。它会合并 `mcpServers.claude-wallpaper`，兼容旧版手动配置，保留其他字段。修改已有配置前会在同目录生成 `claude_desktop_config.json.<时间及标识>.bak`。**备份可能包含其他插件的密钥，请勿上传。** 配置格式错误或同名命令不匹配时会停止。

## 便携试用与手动配置（可选）

只想试用时，解压完整 ZIP，运行 `ClaudeWallpaper.exe`。独立模式通过托盘图标打开面板，不显示橙发挂件。

<details>
<summary>手动配置挂件（已经一键安装的用户无需操作）</summary>
把解压后的文件夹放在固定位置。打开 Claude 桌面端的开发者设置，找到用于配置本地 MCP 服务器的 `claude_desktop_config.json`。先备份该文件，完全退出 Claude 后编辑，保留其他设置。

在解压目录打开 PowerShell，运行 `.\show-config.ps1` 可打印当前路径对应的 JSON。脚本只输出示例，不会修改配置。也可参照下面的写法，替换为你自己的绝对路径。

```json
{
  "mcpServers": {
    "claude-wallpaper": {
      "command": "C:\\Tools\\Claude-Wallpaper\\ClaudeWallpaper.exe",
      "args": ["--claude-extension"]
    }
  }
}
```

如果已有 `mcpServers`，只将 `"claude-wallpaper"` 这一项并入原对象，注意逗号。保存后重新启动 Claude。首次使用需手动选择一张壁纸，之后会尝试恢复上次启用的项目。

</details>

## 画面调节与播放速度

在设置面板顶部切换到 **「画面调节」**，所有滑块均实时生效，双击任意参数名称可单独复位，也可按分组或一键「全部重置」，设置自动保存到 `options.ini`：

- **画面滤镜**（视频壁纸通过内建 HLSL `ps_2_0` GPU 着色器 + 高斯模糊渲染）：壁纸模糊（`0–30 px`）、亮度（`30%–200%`）、对比度（`30%–200%`）、饱和度（`0%–200%`）。
- **构图与适配**：适配模式（`覆盖 / 填充 / 居中 / 拉伸`）、水平翻转、水平/垂直位置（`0%–100%`）、缩放（`50%–200%`）。
- **底色、遮罩与倍速**：壁纸透明度（`0%–100%`）、暗化遮罩（`0%–100%`）、播放速度（`0.25x–2.00x`，附快捷倍速档位）。
- 视频壁纸由内置 GPU 舞台原生硬件解码（支持 H.264 / HEVC 等，隐藏自动暂停，异常自动回退 Wallpaper Engine）；动态场景与网页壁纸由 Wallpaper Engine 渲染，实时支持壁纸强度、壁纸透明度与暗化遮罩。

## 挂件操作

把鼠标移到橙发人物头顶，无需点击，她会轻轻低头、闭眼脸红，旁边飘出爱心。左右来回摸会再次触发，停着不动不会循环。

待机时，人物会眨眼和呼吸，约每 5–8 秒做一个动作。比耶挥手、花朵发饰旋转闪光、长发轻摆、握拳加油、歪头眨眼会随机轮换，每轮各出现一次。悬停、拖动、打开右键菜单或隐藏窗口时，待机动作暂停。

| 操作 | 效果 |
| --- | --- |
| 单击人物 | 打开壁纸设置 |
| 按住左键拖动 | 移动挂件，保存相对位置 |
| 悬停并滚动滚轮 | 每格调整 8 个逻辑像素，范围 48–192 |
| 右键 | 选择尺寸或开关待机动画，默认大小为 104。关闭待机动画后仍可摸头 |
| 点击「恢复默认」 | 停止壁纸并取消下次自动恢复，挂件仍保留 |

## 工作方式与隐私

程序使用独立的 Wallpaper Engine 播放窗口，随 Claude 移动、缩放和隐藏。通过 Windows 窗口合成显示背景，无需修改 Claude 的安装文件。挂件模式使用标准输入输出跟随 Claude 启停，不提供模型可调用的工具，不监听网络端口。

- **标准模式**调整整个 Claude 窗口的透明度，文字和图片也会略微变淡。可从 5% 开始尝试。
- **文字保护**默认关闭。开启后会使用 Windows 的 `PrintWindow` 在本机内存中读取 Claude 窗口画面，可能包含聊天内容，用于改善前景对比度。插件不会将这些画面保存到磁盘或上传。该模式会增加开销，快速滚动可能出现残影。
- 本机设置保存在 `%USERPROFILE%\.claude-wallpaper` 和 `%LOCALAPPDATA%\ClaudeWallpaper`，包含所选壁纸路径、强度、挂件设置及运行状态。提交问题时请隐去私人路径和聊天内容。

## 排查问题

| 现象 | 建议 |
| --- | --- |
| 未显示人物 | 确认托盘中的独立模式已退出，JSON 路径正确，Claude 支持并允许本地 MCP 服务器。完全退出 Claude 再打开，检查状态目录中的 `status.txt`。 |
| 壁纸库为空 | 确认 Steam 下载已完成、Wallpaper Engine 正在运行，再点「刷新壁纸库」。 |
| 文字模糊或残影 | 降低强度，或关闭文字保护后重新应用。切换明暗主题后也建议重新应用。 |
| 窗口异常透明 | 先点「恢复默认」。如果插件已被强制结束，请完全退出并重新启动 Claude。 |

多窗口时优先跟随最靠前的 Claude 主窗口。截图、录屏和屏幕共享可能无法捕获与屏幕相同的合成效果。

## 更新与卸载

- **更新或修复**：退出 Claude 和独立伴侣，运行最新安装器，选择「是」。从旧版手动配置迁移时会保留原程序文件。
- **卸载**：建议先点「恢复默认」，然后退出 Claude。再次运行安装器选择「否」并确认，或运行完整 ZIP 中的 `Uninstall.cmd`。卸载只移除指向安装目录的匹配条目，不会用旧备份覆盖后续的其他设置。存在多份配置或程序版本不同时会保留程序文件。手动配置的便携版请自行移除相应条目。
- 若要回退配置，先退出 Claude，对照备份恢复需要的项目，注意保留安装后新增的其他设置。

## 从源码构建

在有交互式桌面的 Windows x64 环境中，使用 Windows PowerShell 或 PowerShell 7 执行：

```powershell
.\build.ps1
.\package.ps1
```

构建使用系统 .NET Framework 4.x 的 C# 编译器，输出 `bin\ClaudeWallpaper.exe`。自测使用示例库和模拟窗口，结果写入 `bin\checks.txt`。安装器的测试在独立临时目录中进行。打包脚本会重新构建并在 `dist` 下输出单文件安装器、完整 ZIP 和各自的 SHA-256 校验文件。可用 `Get-FileHash -Algorithm SHA256 .\dist\*.zip` 核对哈希。

## English

An independent Windows x64 companion that displays Wallpaper Engine projects behind Claude Desktop. These binaries are unsigned. A SmartScreen reputation warning alone does not indicate malware. Verify the matching SHA-256 checksum before running. If the hash differs or antivirus software detects a specific threat, do not run the file.

Quit Claude Desktop and any running companion, then run the [standalone installer](https://github.com/Youzi0821/Claude-Wallpaper/releases/latest/download/ClaudeWallpaper-Setup.exe) or extract the full release ZIP and run `Install.cmd`. No administrator privileges are required. Start Wallpaper Engine and Claude after installation. Run the installer again to update or uninstall. Keep local configuration backups private. Click to choose a wallpaper or switch to the **画面调节** tab for real-time GPU filters (blur, brightness, contrast, saturation), framing (cover/contain/center/stretch, horizontal flip, position, zoom), opacity/darken scrim, and 0.25x–2.00x video playback speed. Drag to move, scroll to resize, or right-click to toggle idle animation. Hover over her hair to see a blush and floating hearts. Stroke left or right to repeat. This also works with idle gestures turned off. Optional text protection captures window pixels in local memory. Only use trusted web wallpapers.

## 许可 / License

源码、脚本和程序图标使用 [MIT](LICENSE) 许可。橙发人物图及其预览和内嵌副本不适用 MIT，详见 [图片说明](NOTICE.md)。
