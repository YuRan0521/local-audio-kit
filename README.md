# local-audio-kit

一个给自己用的 Windows 桌面小工具：深色界面，把本机下载的加密音频缓存，整理成普通播放器能直接播放的音频文件。

> 只在本机做文件格式整理，不联网、不抓取、不绕过任何限制；请只处理你自己合法拥有的音频文件。

## 它能做什么

- 深色界面，适配高分屏
- 输入支持整个文件夹、单个文件，也可以直接把文件或文件夹拖进窗口
- 输出目录自己选；遇到同名文件可选跳过或覆盖
- 处理完成后可选择把原始缓存文件移入回收站（随时能找回）
- 实时进度条、逐条日志、结束汇总（成功 / 跳过 / 失败）
- 配套的桌面音乐客户端没开时，可以自动帮忙启动并等它就绪

## 怎么用

1. 到 Releases 下载最新压缩包，解压到任意目录
2. 确认配套的桌面音乐客户端已安装并登录
3. 双击目录里的主程序，选好输入与输出位置，点主按钮开始处理
4. 更细的说明见 `使用说明.txt`

## 命令行

`tools/` 里附了两个 Python 脚本，效果和界面一样，适合批量处理：

```
python tools/run_decrypt.py "D:\某个目录"
python tools/run_batch_decrypt.py "D:\某个目录" "D:\输出目录"
```

## 目录结构

- `QQ音乐解密器.exe` —— 图形界面主程序
- `qqmusic_des.exe` —— 核心处理组件（第三方开源项目，权利归原作者所有），必须与主程序放在同一目录
- `src/` —— 界面源码（C# WinForms，.NET Framework 4.x；用系统自带的 csc.exe 就能编译）
- `tools/` —— 命令行脚本（Python 3）
- `使用说明.txt` —— 中文使用说明

## 自行编译

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe -target:winexe -out:app.exe ^
  -win32icon:src\app.ico -win32manifest:src\app.manifest ^
  -r:Microsoft.VisualBasic.dll -r:System.Windows.Forms.dll -r:System.Drawing.dll ^
  src\Program.cs src\Layout.cs src\Logic.cs
```

## 免责声明

本仓库仅供个人学习与本地文件整理使用，请勿用于传播受版权保护的内容。仓库内的第三方二进制组件版权归其原作者所有；如相关权利人认为不妥，请联系删除。
