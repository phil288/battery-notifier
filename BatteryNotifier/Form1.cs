using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;

namespace BatteryNotifier
{
    public partial class Form1 : Form
    {
        private Timer timer = new Timer();
        private int minValue = 20;
        private IPowerStatusProvider powerStatusProvider;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public Form1() : this(new SystemPowerStatusProvider())
        {
        }

        public Form1(IPowerStatusProvider provider)
        {
            this.powerStatusProvider = provider;
            try
            {
                string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "min-battery.txt");
                if (File.Exists(file))
                {
                    if (int.TryParse(File.ReadAllText(file), out int val))
                    {
                        minValue = val;
                    }
                }
            }
            catch (Exception)
            {
                // Ignore errors reading config
            }

            InitializeComponent();
            this.Hide();
            this.ShowInTaskbar = false;
            timer.Interval = 60 * 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            // Initial check
            UpdateStatus();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            try
            {
                float chargePercent = powerStatusProvider.BatteryLifePercent * 100;
                bool isDischarging = (powerStatusProvider.BatteryChargeStatus & BatteryChargeStatus.Charging) == 0 &&
                                   (powerStatusProvider.BatteryChargeStatus & BatteryChargeStatus.NoSystemBattery) == 0;

                string displayPercent = chargePercent >= 100 ? "ok" : ((int)chargePercent).ToString();
                this.notifyIcon1.Text = chargePercent >= 100 ? "ok" : $"{(int)chargePercent}%";

                Color iconColor = isDischarging ? Color.Red : Color.Green;
                this.CreateTextIcon(displayPercent, iconColor);

                if (chargePercent <= this.minValue && isDischarging)
                {
                    if (this.WindowState == FormWindowState.Minimized || !this.Visible)
                    {
                        this.Show();
                        this.Activate();
                        this.BringToFront();
                        this.WindowState = FormWindowState.Normal;
                    }
                }
                else
                {
                    this.Hide();
                    this.WindowState = FormWindowState.Minimized;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating status: " + ex.Message);
            }
        }

        private IntPtr currentIconHandle = IntPtr.Zero;

        public void CreateTextIcon(string str, Color color)
        {
            using (Font fontToUse = new Font("Arial", 12, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush brushToUse = new SolidBrush(color))
            using (Bitmap bitmapText = new Bitmap(16, 16))
            {
                using (Graphics g = Graphics.FromImage(bitmapText))
                {
                    g.Clear(Color.Transparent);
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
                    g.DrawString(str, fontToUse, brushToUse, 0, 0);
                }

                IntPtr hIcon = bitmapText.GetHicon();
                Icon newIcon = Icon.FromHandle(hIcon);

                // Clean up old icon
                if (currentIconHandle != IntPtr.Zero)
                {
                    DestroyIcon(currentIconHandle);
                }

                this.notifyIcon1.Icon = newIcon;
                currentIconHandle = hIcon;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (currentIconHandle != IntPtr.Zero)
            {
                DestroyIcon(currentIconHandle);
            }
            base.OnFormClosing(e);
        }

        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            // Optional: Toggle visibility on double click if needed,
            // but the requirement seems to be forced visibility on low battery.
        }
    }
}
