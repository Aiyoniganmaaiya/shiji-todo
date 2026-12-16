# 拾记 · Todo

一个单文件（`Todo.cs`）实现的 Windows 桌面待办应用，界面用 WPF + XAML，数据以 XML 自动保存到本机，无需安装、无需联网。

## 功能

- **多清单**：左侧清单列表，可新建、改名、删除（删除后可撤销）
- **待办管理**：回车快速添加，勾选完成、星标置顶、一键删除
- **搜索与筛选**：按当前清单实时搜索（Ctrl+F 聚焦），可隐藏已完成事项
- **进度统计**：顶部显示待办数量与完成进度条
- **桌面便签**：独立小窗贴桌面，只显示未完成事项，可拖动、可始终置顶；关闭主窗口即最小化到便签，便签状态与位置下次启动自动恢复
- **本地存储**：数据保存在 `%LOCALAPPDATA%\ShijiTodo\lists.xml`，写入使用临时文件 + 替换，避免中断导致损坏
- **单实例**：重复启动会提示从任务栏打开已有窗口

## 快捷键

| 快捷键 | 作用 |
| --- | --- |
| `Enter` | 在输入框内添加事项 |
| `Ctrl + N` | 新建清单 |
| `Ctrl + F` | 搜索当前清单 |
| `Esc` | 清空搜索并回到输入框 |

## 运行

直接双击 `Todo.exe`（需要 .NET Framework 4.x，Windows 10/11 自带）。

自检模式（会跑一遍界面与数据流程，并输出 `work/` 目录）：

```powershell
.\Todo.exe --test
```

## 从源码构建

无需工程文件，用 .NET Framework 自带的 C# 编译器即可：

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:Todo.exe `
  /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll Todo.cs
```

## 目录结构

```
Todo.cs    全部源码（界面 XAML + 逻辑）
Todo.exe   编译产物
```
