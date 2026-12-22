using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.FileIO;

namespace QQMusicDecrypt
{
    static class Program
    {
        [DllImport("uxtheme.dll", EntryPoint = "#135")]
        private static extern int SetPreferredAppMode(int mode);

        [STAThread]
        static void Main()
        {
            try { SetPreferredAppMode(2); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public partial class MainForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        [DllImport("uxtheme.dll", EntryPoint = "#133")]
        private static extern bool AllowDarkModeForWindow(IntPtr hwnd, bool allow);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        static readonly Color CBg = Color.FromArgb(23, 23, 28);
        static readonly Color CHeader = Color.FromArgb(31, 31, 41);
        static readonly Color CSurf = Color.FromArgb(18, 18, 23);
        static readonly Color CBorder = Color.FromArgb(45, 45, 58);
        static readonly Color CText = Color.FromArgb(232, 232, 240);
        static readonly Color CMuted = Color.FromArgb(152, 152, 170);
        static readonly Color CAccent = Color.FromArgb(124, 92, 255);
        static readonly Color CAccentHi = Color.FromArgb(142, 114, 255);
        static readonly Color CField = Color.FromArgb(30, 30, 40);
        static readonly Color COk = Color.FromArgb(126, 231, 135);
        static readonly Color CWarn = Color.FromArgb(251, 191, 36);
        static readonly Color CErr = Color.FromArgb(255, 123, 114);
        static readonly Color CInfo = Color.FromArgb(167, 139, 250);

        TextBox txtIn, txtOut;
        RichTextBox rtb;
        Panel barTrack, barFill;
        Label lblQQ, lblStatus;
        Button btnStart, btnStop, btnQQ, btnFile, btnDir, btnOut;
        CheckBox chkRecycle, chkOverwrite;
        System.Windows.Forms.Timer timer;

        float S = 1f;
        int W = 920, H = 680;
        double barRatio = 0;

        public MainForm()
        {
            AutoScaleMode = AutoScaleMode.None;
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    S = g.DpiX / 96f;
                }
            }
            catch { S = 1f; }
            if (S < 1f) S = 1f;
            Text = "QQ 音乐解密器";
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = CBg;
            ForeColor = CText;
            ClientSize = Z(W, H);
            StartPosition = FormStartPosition.CenterScreen;
            AllowDrop = true;
            BuildUi();
            LoadDefaults();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1500;
            timer.Tick += delegate { RefreshQQ(); };
            timer.Start();
        }

        int P(int v) { return (int)Math.Round(v * S); }
        Point Pt(int x, int y) { return new Point(P(x), P(y)); }
        Size Z(int w, int h) { return new Size(P(w), P(h)); }
        Padding Pd(int l, int t, int r, int b) { return new Padding(P(l), P(t), P(r), P(b)); }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int v = 1;
                DwmSetWindowAttribute(Handle, 20, ref v, 4);
                DwmSetWindowAttribute(Handle, 19, ref v, 4);
            }
            catch { }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                AllowDarkModeForWindow(Handle, true);
                ApplyDark(Controls);
            }
            catch { }
        }

        void ApplyDark(Control.ControlCollection cs)
        {
            foreach (Control c in cs)
            {
                try
                {
                    AllowDarkModeForWindow(c.Handle, true);
                    SetWindowTheme(c.Handle, "DarkMode_Explorer", null);
                }
                catch { }
                if (c.HasChildren) ApplyDark(c.Controls);
            }
        }

        Button NewBtn(string text, bool primary)
        {
            Button b = new Button();
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = primary ? CAccent : Color.FromArgb(48, 48, 62);
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            if (primary) b.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            Color normal = b.BackColor;
            Color hover = primary ? CAccentHi : Color.FromArgb(66, 66, 86);
            b.MouseEnter += delegate { if (b.Enabled) b.BackColor = hover; };
            b.MouseLeave += delegate { b.BackColor = b.Enabled ? normal : Color.FromArgb(38, 38, 48); };
            b.EnabledChanged += delegate { b.BackColor = b.Enabled ? normal : Color.FromArgb(38, 38, 48); };
            return b;
        }

        TextBox NewBox()
        {
            TextBox t = new TextBox();
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = CField;
            t.ForeColor = CText;
            t.Font = new Font("Microsoft YaHei UI", 9.5f);
            return t;
        }

        void Log(string msg, Color c)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string, Color>(Log), msg, c); } catch { }
                return;
            }
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionColor = c;
            rtb.AppendText(msg + "\n");
            rtb.SelectionStart = rtb.TextLength;
            rtb.ScrollToCaret();
        }

        void Ui(Action a)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(a); } catch { }
                return;
            }
            a();
        }
    }
}
