using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using System.Runtime.InteropServices;

namespace VSchoolBrowser
{
    public class MainForm : Form
    {
        private WebView2 webView;
        private const string PLATFORM_URL = "https://github.io";

        [DllImport("user32.dll")]
        public static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

        public MainForm()
        {
            this.Text = "أكاديمية فيرتشوال سكول | V-School Browser";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            SetWindowDisplayAffinity(this.Handle, 0x00000011);

            webView = new WebView2 { Dock = DockStyle.Fill };
            this.Controls.Add(webView);
            InitBrowser();
        }

        private async void InitBrowser()
        {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.Settings.UserAgent += " VSchoolBrowser/1.0";
            webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
            webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            webView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
            webView.CoreWebView2.Navigate(PLATFORM_URL);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}
