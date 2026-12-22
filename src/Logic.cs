using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.VisualBasic.FileIO;

namespace QQMusicDecrypt
{
    public partial class MainForm
    {
        volatile bool running = false;
        volatile bool cancelFlag = false;
        Process proc;
        Thread worker;
        string lastSummary = "等待开始";

        string AppDir { get { return Application.StartupPath; } }
        string ToolPath { get { return Path.Combine(AppDir, "qqmusic_des.exe"); } }
        string WorkDir { get { return Path.Combine(AppDir, "work"); } }

        void OnStart(object sender, EventArgs e)
        {
            if (running) return;
            string inPath = txtIn.Text.Trim().Trim('"');
            string outDir = txtOut.Text.Trim().Trim('"');
            if (inPath.Length == 0 || (!Directory.Exists(inPath) && !File.Exists(inPath)))
            {
                MessageBox.Show(this, "请先选择输入位置（放有 .mflac / .mgg 的文件夹，或单个文件）。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (outDir.Length == 0)
            {
                MessageBox.Show(this, "请选择输出目录。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!File.Exists(ToolPath))
            {
                MessageBox.Show(this, "缺少解密组件 qqmusic_des.exe，它应该和本程序放在同一个文件夹里。", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool single = File.Exists(inPath);
            List<string> sources = new List<string>();
            if (single)
            {
                string ext0 = Path.GetExtension(inPath).ToLower();
                if (ext0 != ".mflac" && ext0 != ".mgg")
                {
                    MessageBox.Show(this, "这个文件不是 .mflac / .mgg。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                sources.Add(inPath);
            }
            else
            {
                foreach (string f in Directory.GetFiles(inPath))
                {
                    string ext = Path.GetExtension(f).ToLower();
                    if (ext == ".mflac" || ext == ".mgg") sources.Add(f);
                }
                if (sources.Count == 0)
                {
                    MessageBox.Show(this, "这个文件夹里没有找到 .mflac / .mgg 文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            try { Directory.CreateDirectory(outDir); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "无法创建输出目录：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            running = true;
            cancelFlag = false;
            btnStart.Enabled = false;
            btnStop.Enabled = true;
            btnDir.Enabled = false;
            btnFile.Enabled = false;
            btnOut.Enabled = false;
            btnQQ.Enabled = false;
            chkRecycle.Enabled = false;
            chkOverwrite.Enabled = false;
            rtb.Clear();
            barRatio = 0;
            barFill.Width = 0;
            lblStatus.ForeColor = CText;
            lblStatus.Text = "准备中…";

            bool recycle = chkRecycle.Checked;
            bool overwrite = chkOverwrite.Checked;
            worker = new Thread(delegate() { RunDecrypt(sources, inPath, outDir, single, recycle, overwrite); });
            worker.IsBackground = true;
            worker.Start();
        }

        void RunDecrypt(List<string> sources, string inPath, string outDir, bool single, bool recycle, bool overwrite)
        {
            try
            {
                Log("输入：" + inPath, CText);
                Log("输出：" + outDir, CText);
                Log("共 " + sources.Count + " 个加密文件待处理。", CMuted);

                if (!IsQQRunning())
                {
                    Log("未检测到 QQ 音乐，正在启动…", CWarn);
                    StartQQProcess();
                    for (int i = 0; i < 40 && !IsQQRunning(); i++) Thread.Sleep(500);
                    if (!IsQQRunning())
                    {
                        Log("QQ 音乐没有启动成功。请手动打开并登录 QQ 音乐后再点「开始解密」。", CErr);
                        Finish(false);
                        return;
                    }
                    Log("QQ 音乐已启动，等 8 秒让它初始化（如果弹出登录框，请先登录；没登录可能解不出来）…", CWarn);
                    for (int i = 0; i < 16; i++)
                    {
                        if (cancelFlag) break;
                        Thread.Sleep(500);
                    }
                }
                else
                {
                    Log("QQ 音乐正在运行。", COk);
                }
                if (cancelFlag) { Finish(false); return; }

                string work = WorkDir;
                try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch { }
                Directory.CreateDirectory(work);

                string toolDir = inPath;
                if (single)
                {
                    string inDir = Path.Combine(work, "in");
                    Directory.CreateDirectory(inDir);
                    string dup = Path.Combine(inDir, Path.GetFileName(sources[0]));
                    File.Copy(sources[0], dup, true);
                    toolDir = inDir;
                }

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = ToolPath;
                psi.WorkingDirectory = work;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardInput = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = new UTF8Encoding(false);
                psi.StandardErrorEncoding = new UTF8Encoding(false);

                int done = 0;
                proc = new Process();
                proc.StartInfo = psi;
                proc.OutputDataReceived += delegate(object s, DataReceivedEventArgs ev)
                {
                    if (ev.Data == null) return;
                    string line = ev.Data.Trim();
                    if (line.Length == 0) return;
                    if (line.IndexOf("完成") >= 0 && line.IndexOf("处理文件") >= 0)
                    {
                        done++;
                        UpdateProgress(done, sources.Count);
                        Log("  ✓ " + ShortName(line), COk);
                    }
                    else if (line.IndexOf("[*] QQ音乐目录") >= 0 || line.IndexOf("[*] Frida") >= 0 || line.IndexOf("[*] Device") >= 0)
                    {
                        Log(line, CMuted);
                    }
                    else
                    {
                        Log(line, CMuted);
                    }
                };
                proc.ErrorDataReceived += delegate(object s, DataReceivedEventArgs ev)
                {
                    if (ev.Data == null) return;
                    string line = ev.Data.Trim();
                    if (line.Length > 0) Log("!" + line, CWarn);
                };
                proc.Start();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
                try
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes("n\n" + toolDir + "\n");
                    proc.StandardInput.BaseStream.Write(bytes, 0, bytes.Length);
                    proc.StandardInput.BaseStream.Flush();
                }
                catch { }

                while (!proc.HasExited)
                {
                    if (cancelFlag)
                    {
                        try { proc.Kill(); } catch { }
                        break;
                    }
                    Thread.Sleep(150);
                }
                try { proc.WaitForExit(3000); } catch { }
                int code = -1;
                try { code = proc.ExitCode; } catch { }
                Log("解密进程结束（退出码 " + code + "）。", CMuted);
                if (cancelFlag)
                {
                    Log("已手动停止。", CWarn);
                    try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch { }
                    Finish(false);
                    return;
                }

                string oDir = Path.Combine(work, "output");
                int moved = 0, existed = 0;
                HashSet<string> produced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (Directory.Exists(oDir))
                {
                    foreach (string f in Directory.GetFiles(oDir))
                    {
                        string name = Path.GetFileName(f);
                        string dest = Path.Combine(outDir, name);
                        if (File.Exists(dest))
                        {
                            if (!overwrite)
                            {
                                existed++;
                                Log("  跳过（已存在）：" + name, CWarn);
                                continue;
                            }
                            try { FileSystem.DeleteFile(dest, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin); }
                            catch { try { File.Delete(dest); } catch { } }
                        }
                        try
                        {
                            File.Move(f, dest);
                            moved++;
                            produced.Add(name);
                        }
                        catch (Exception ex)
                        {
                            Log("  移动失败：" + name + " · " + ex.Message, CErr);
                        }
                    }
                }

                int fail = 0;
                List<string> failed = new List<string>();
                foreach (string src in sources)
                {
                    string outExt = Path.GetExtension(src).ToLower() == ".mflac" ? ".flac" : ".ogg";
                    string expected = Path.GetFileNameWithoutExtension(src) + outExt;
                    if (produced.Contains(expected)) continue;
                    if (File.Exists(Path.Combine(outDir, expected))) continue;
                    fail++;
                    failed.Add(Path.GetFileName(src));
                }

                int rec = 0;
                if (recycle)
                {
                    foreach (string src in sources)
                    {
                        string outExt = Path.GetExtension(src).ToLower() == ".mflac" ? ".flac" : ".ogg";
                        string expected = Path.GetFileNameWithoutExtension(src) + outExt;
                        if (File.Exists(Path.Combine(outDir, expected)))
                        {
                            try
                            {
                                FileSystem.DeleteFile(src, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                                rec++;
                            }
                            catch (Exception ex)
                            {
                                Log("  无法移到回收站：" + Path.GetFileName(src) + " · " + ex.Message, CErr);
                            }
                        }
                        else
                        {
                            Log("  保留原文件（未解出）：" + Path.GetFileName(src), CWarn);
                        }
                    }
                }

                try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch { }

                lastSummary = "完成：成功 " + moved + " 个，已存在跳过 " + existed + " 个，失败 " + fail + " 个"
                    + (recycle ? "，原文件移入回收站 " + rec + " 个" : "");
                Log("────────────────────────────────────────", CMuted);
                Log(lastSummary, fail > 0 ? CWarn : COk);
                if (fail > 0) Log("没解出来的：" + string.Join("、", failed.ToArray()), CWarn);
                if (moved == 0 && existed == 0)
                {
                    Log("这次没有任何产出。请确认 QQ 音乐已登录、文件确实是 QQ 音乐下载的加密格式。", CErr);
                }
                Finish(true);
            }
            catch (Exception ex)
            {
                Log("出错：" + ex.Message, CErr);
                Finish(false);
            }
        }

        string ShortName(string line)
        {
            int i = line.LastIndexOf('\\');
            if (i < 0) return line;
            string s = line.Substring(i + 1);
            if (s.EndsWith("完成")) s = s.Substring(0, s.Length - 2).Trim();
            return s;
        }

        void UpdateProgress(int done, int total)
        {
            Ui(delegate
            {
                barRatio = total > 0 ? Math.Min(1.0, (double)done / total) : 0;
                barFill.Width = (int)Math.Round(barTrack.Width * barRatio);
                lblStatus.Text = "解密中… " + done + " / " + total;
                lblStatus.ForeColor = CText;
            });
        }

        void Finish(bool okFlag)
        {
            Ui(delegate
            {
                running = false;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                btnDir.Enabled = true;
                btnFile.Enabled = true;
                btnOut.Enabled = true;
                btnQQ.Enabled = true;
                chkRecycle.Enabled = true;
                chkOverwrite.Enabled = true;
                lblStatus.Text = lastSummary;
                lblStatus.ForeColor = okFlag ? COk : CWarn;
            });
        }
    }
}
