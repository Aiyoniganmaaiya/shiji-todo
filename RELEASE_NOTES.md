# Pinbit 1.2.0

**Pin your thoughts. Keep your flow.**

拾记 Todo 正式更名为 Pinbit。主窗口、Windows 图标、桌面便签和 Codex 插件换上统一的紫色图钉标识。

![Pinbit 看板](https://raw.githubusercontent.com/Aiyoniganmaaiya/pinbit/v1.2.0/preview.png)

- **Pinbit.exe** · Windows 单文件桌面看板，约 110 KiB。下载后直接运行。
- **pinbit-codex.zip** · 可选的 Pinbit for Codex 本地插件。使用 Windows 和 PowerShell 7.6+，在对话中管理任务、清单、状态和星标。
- **lists.schema.json** · 供本地工具校验数据格式。

升级前请退出旧版和便签。Pinbit 沿用原来的 %LOCALAPPDATA%\ShijiTodo 数据目录，已有 JSON、清单 ID、任务顺序和便签设置保持不变。旧 XML 仅在没有 JSON 时自动导入。
