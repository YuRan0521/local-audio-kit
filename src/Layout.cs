using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;

namespace QQMusicDecrypt
{
    public partial class MainForm
    {
        void BuildUi()
        {
            int pad = 24, left = 104, rh = W - pad;

            Panel hdr = new Panel();
            hdr.BackColor = CHeader;
            hdr.Location = Pt(0, 0);
            hdr.Size = Z(W, 86);
            hdr.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Panel acc = new Panel();
            acc.BackColor = CAccent;
            acc.Location = Pt(16, 19);
            acc.Size = Z(4, 48);
            Label lt = new Label();
            lt.Text = "QQ 音乐解密器";
            lt.Font = new Font("Microsoft YaHei UI", 17f, FontStyle.Bold);
            lt.ForeColor = Color.White;
            lt.BackColor = CHeader;
            lt.AutoSize = true;
            lt.Location = Pt(32, 14);
            Label ls = new Label();
            ls.Text = "把加密的 .mflac / .mgg 还原成能直接播放的 .flac / .ogg";
            ls.Font = new Font("Microsoft YaHei UI", 9f);
            ls.ForeColor = CMuted;
            ls.BackColor = CHeader;
            ls.AutoSize = true;
            ls.Location = Pt(34, 52);
            hdr.Controls.Add(acc);
            hdr.Controls.Add(lt);
            hdr.Controls.Add(ls);
            Controls.Add(hdr);

            Label l1 = new Label();
            l1.Text = "输入位置";
            l1.ForeColor = CMuted;
            l1.AutoSize = true;
            l1.Location = Pt(pad, 108);
            Controls.Add(l1);
            txtIn = NewBox();
            txtIn.Location = Pt(left, 102);
            txtIn.Size = Z(606, 30);
            txtIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(txtIn);
            btnDir = NewBtn("选文件夹", false);
            btnDir.Location = Pt(rh - 84, 100);
            btnDir.Size = Z(84, 34);
            btnDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDir.Click += OnPickDir;
            Controls.Add(btnDir);
            btnFile = NewBtn("选文件", false);
            btnFile.Location = Pt(rh - 84 - 8 - 84, 100);
            btnFile.Size = Z(84, 34);
            btnFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFile.Click += OnPickFile;
            Controls.Add(btnFile);

            Label l2 = new Label();
            l2.Text = "输出到";
            l2.ForeColor = CMuted;
            l2.AutoSize = true;
            l2.Location = Pt(pad, 150);
            Controls.Add(l2);
            txtOut = NewBox();
            txtOut.Location = Pt(left, 144);
            txtOut.Size = Z(698, 30);
            txtOut.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(txtOut);
            btnOut = NewBtn("浏览…", false);
            btnOut.Location = Pt(rh - 84, 142);
            btnOut.Size = Z(84, 34);
            btnOut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOut.Click += OnPickOut;
            Controls.Add(btnOut);

            btnQQ = NewBtn("启动 QQ 音乐", false);
            btnQQ.Location = Pt(left, 184);
            btnQQ.Size = Z(140, 34);
            btnQQ.Click += delegate { StartQQ(); };
            Controls.Add(btnQQ);
            lblQQ = new Label();
            lblQQ.Text = "● 检测中…";
            lblQQ.AutoSize = true;
            lblQQ.ForeColor = CMuted;
            lblQQ.Location = Pt(258, 191);
            Controls.Add(lblQQ);
            Label lhint = new Label();
            lhint.Text = "解密前 QQ 音乐需已登录；也可以把文件夹或文件直接拖进窗口";
            lhint.ForeColor = CMuted;
            lhint.Font = new Font("Microsoft YaHei UI", 8.5f);
            lhint.AutoSize = false;
            lhint.TextAlign = ContentAlignment.MiddleRight;
            lhint.Size = Z(450, 24);
            lhint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lhint.Location = Pt(rh - 450, 190);
            Controls.Add(lhint);

            chkRecycle = new CheckBox();
            chkRecycle.Text = "解密完成后把原来的加密文件移到回收站（能从回收站找回）";
            chkRecycle.AutoSize = true;
            chkRecycle.ForeColor = CText;
            chkRecycle.BackColor = CBg;
            chkRecycle.Location = Pt(left, 230);
            Controls.Add(chkRecycle);
            chkOverwrite = new CheckBox();
            chkOverwrite.Text = "覆盖输出目录里已存在的同名文件";
            chkOverwrite.AutoSize = true;
            chkOverwrite.ForeColor = CText;
            chkOverwrite.BackColor = CBg;
            chkOverwrite.Location = Pt(left, 260);
            Controls.Add(chkOverwrite);

            btnStart = NewBtn("开始解密", true);
            btnStart.Location = Pt(left, 298);
            btnStart.Size = Z(156, 44);
            btnStart.Click += OnStart;
            Controls.Add(btnStart);
            btnStop = NewBtn("停止", false);
            btnStop.Location = Pt(272, 298);
            btnStop.Size = Z(92, 44);
            btnStop.Enabled = false;
            btnStop.Click += delegate { cancelFlag = true; lblStatus.Text = "正在停止…"; };
            Controls.Add(btnStop);

            lblStatus = new Label();
            lblStatus.Text = "等待开始";
            lblStatus.ForeColor = CMuted;
            lblStatus.AutoSize = false;
            lblStatus.Location = Pt(380, 300);
            lblStatus.Size = Z(516, 22);
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblStatus);

            barTrack = new Panel();
            barTrack.BackColor = Color.FromArgb(42, 42, 54);
            barTrack.Location = Pt(380, 328);
            barTrack.Size = Z(516, 16);
            barTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            barFill = new Panel();
            barFill.BackColor = CAccent;
            barFill.Location = new Point(0, 0);
            barFill.Size = new Size(0, barTrack.Height);
            barFill.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            barTrack.Controls.Add(barFill);
            barTrack.Resize += delegate
            {
                barFill.Height = barTrack.Height;
                barFill.Width = (int)Math.Round(barTrack.Width * barRatio);
            };
            Controls.Add(barTrack);

            Panel logOuter = new Panel();
            logOuter.BackColor = CBorder;
            logOuter.Padding = Pd(1, 1, 1, 1);
            logOuter.Location = Pt(pad, 358);
            logOuter.Size = Z(W - 2 * pad, H - 358 - pad);
            logOuter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Panel logInner = new Panel();
            logInner.BackColor = CSurf;
            logInner.Dock = DockStyle.Fill;
            logInner.Padding = Pd(10, 8, 4, 6);
            rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.BackColor = CSurf;
            rtb.ForeColor = Color.FromArgb(200, 200, 214);
            rtb.BorderStyle = BorderStyle.None;
            rtb.ReadOnly = true;
            rtb.Font = new Font("Microsoft YaHei UI", 9f);
            rtb.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtb.DetectUrls = false;
            logInner.Controls.Add(rtb);
            logOuter.Controls.Add(logInner);
            Controls.Add(logOuter);

            DragEnter += OnDragEnter;
            DragDrop += OnDragDrop;
        }

        void LoadDefaults()
        {
            string defIn = @"G:\多媒体\音乐\VipSongsDownload";
            string defOut = @"G:\多媒体\音乐";
            if (Directory.Exists(defIn)) txtIn.Text = defIn;
            if (Directory.Exists(defOut)) txtOut.Text = defOut;
            Log("用法：① 确认 QQ 音乐已启动并登录   ② 选好输入与输出位置   ③ 点「开始解密」", CMuted);
            Log("支持整个文件夹，也支持单个 .mflac / .mgg 文件；输出为同名的 .flac / .ogg。", CMuted);
        }

        void OnPickDir(object sender, EventArgs e)
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = "选择放有 .mflac / .mgg 的文件夹";
                if (Directory.Exists(txtIn.Text.Trim())) d.SelectedPath = txtIn.Text.Trim();
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    txtIn.Text = d.SelectedPath;
                    if (txtOut.Text.Trim().Length == 0)
                    {
                        string p = Path.GetDirectoryName(d.SelectedPath.TrimEnd('\\'));
                        if (p != null) txtOut.Text = p;
                    }
                }
            }
        }

        void OnPickFile(object sender, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Title = "选择要解密的 .mflac / .mgg 文件";
                d.Filter = "QQ 音乐加密文件 (*.mflac;*.mgg)|*.mflac;*.mgg|所有文件 (*.*)|*.*";
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    txtIn.Text = d.FileName;
                    if (txtOut.Text.Trim().Length == 0)
                    {
                        string p = Path.GetDirectoryName(d.FileName);
                        if (p != null) txtOut.Text = p;
                    }
                }
            }
        }

        void OnPickOut(object sender, EventArgs e)
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                d.Description = "选择解密后的文件放到哪里";
                if (Directory.Exists(txtOut.Text.Trim())) d.SelectedPath = txtOut.Text.Trim();
                if (d.ShowDialog(this) == DialogResult.OK) txtOut.Text = d.SelectedPath;
            }
        }

        void OnDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        void OnDragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files == null || files.Length == 0) return;
            string p = files[0];
            if (Directory.Exists(p)) { txtIn.Text = p; return; }
            string ext = Path.GetExtension(p).ToLower();
            if (ext == ".mflac" || ext == ".mgg") txtIn.Text = p;
            else Log("拖入的既不是文件夹，也不是 .mflac / .mgg 文件。", CWarn);
        }

        void RefreshQQ()
        {
            bool on = IsQQRunning();
            lblQQ.Text = on ? "● QQ 音乐已运行" : "● 未检测到 QQ 音乐";
            lblQQ.ForeColor = on ? COk : CErr;
        }

        bool IsQQRunning()
        {
            try { return Process.GetProcessesByName("QQMusic").Length > 0; }
            catch { return false; }
        }

        void StartQQ()
        {
            if (IsQQRunning())
            {
                Log("QQ 音乐已经在运行了。", CMuted);
                return;
            }
            StartQQProcess();
        }

        bool StartQQProcess()
        {
            string p = @"E:\Program Files\QQMusic\QQMusic.exe";
            if (!File.Exists(p))
            {
                Log("找不到 QQ 音乐：" + p, CErr);
                return false;
            }
            try
            {
                Process.Start(p);
                Log("已启动 QQ 音乐，请在弹出的窗口确认已登录。", CInfo);
                return true;
            }
            catch (Exception ex)
            {
                Log("启动 QQ 音乐失败：" + ex.Message, CErr);
                return false;
            }
        }
    }
}
