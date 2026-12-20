<img src="docs/launcher.png" align="right" width="128" alt="橙发壁纸入口">

# Claude Wallpaper

把 Wallpaper Engine 里的动态壁纸放到 Windows 版 Claude 桌面窗口下方。点击橙发小挂件，就能搜索、预览缩略图和更换壁纸。

**[下载 Windows x64 便携版](https://github.com/Youzi0821/Claude-Wallpaper/releases/latest)** · [安装挂件](#安装挂件) · [排查问题](#排查问题) · [English](#english)

独立社区项目，与 Anthropic、Valve 及 Wallpaper Engine 团队无隶属关系。需要自行安装 Claude 桌面客户端和 Steam 版 Wallpaper Engine。压缩包不含壁纸。

## 先试用

1. 在 Windows x64 上启动 Claude 桌面端和 Wallpaper Engine，确认壁纸已经下载完成。
2. 解压 Release 中的 `Claude-Wallpaper-*-win-x64.zip`，双击 `ClaudeWallpaper.exe`。程序使用 .NET Framework 4.8 和 WPF，发布文件未做代码签名。
3. 在创意工坊、本地制作和内置分类中挑选场景、视频或网页壁纸。可以按名称或工坊 ID 搜索。只运行你信任的网页壁纸，网页脚本由 Wallpaper Engine 执行。
4. 调整强度，点击 **应用到 Claude**。独立模式运行时，双击系统托盘图标可再次打开面板。要随 Claude 启动并显示人物挂件，请先从托盘退出独立模式，再按下面的步骤配置。

## 安装挂件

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

| 操作 | 效果 |
| --- | --- |
| 单击人物 | 打开壁纸设置 |
| 按住左键拖动 | 移动挂件，保存相对位置 |
| 悬停并滚动滚轮 | 每格调整 8 个逻辑像素，范围 48–192 |
| 右键 | 选择尺寸或开关眨眼、呼吸动画，默认大小为 104 |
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

更新时，先退出 Claude 和独立伴侣，再替换原位置的程序。卸载时，先恢复默认并退出，从配置中移除 `claude-wallpaper` 项，保留其他服务器。随后可删除解压目录和上述两个插件设置目录。

## 从源码构建

在有交互式桌面的 Windows x64 环境中，使用 Windows PowerShell 或 PowerShell 7 执行：

```powershell
.\build.ps1
.\package.ps1
```

构建使用系统 .NET Framework 4.x 的 C# 编译器，输出 `bin\ClaudeWallpaper.exe`。自测使用示例库和模拟窗口，结果写入 `bin\checks.txt`。打包脚本会重新构建并在 `dist` 下输出 ZIP 和 SHA-256 校验文件。可用 `Get-FileHash -Algorithm SHA256 .\dist\*.zip` 核对哈希。

## English

An independent Windows x64 companion that displays Wallpaper Engine projects behind Claude Desktop. Start both apps, extract the [portable release](https://github.com/Youzi0821/Claude-Wallpaper/releases/latest), then run `ClaudeWallpaper.exe` for the standalone tray mode. The interface is in Chinese.

For the animated launcher, quit the tray companion and Claude, merge the entry printed by `.\show-config.ps1` into Claude Desktop’s local MCP configuration, then restart Claude. Click to choose a wallpaper, drag to move, scroll to resize, or right-click to toggle idle animation. Optional text protection captures window pixels in local memory. Only use trusted web wallpapers.

## 许可 / License

源码、脚本和程序图标使用 [MIT](LICENSE) 许可。橙发人物图及其预览和内嵌副本不适用 MIT，详见 [图片说明](NOTICE.md)。
