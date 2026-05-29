using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MultiTool
{
    public partial class MultiTool : Form
    {
        public MultiTool()
        {
            InitializeComponent();
            Console.WriteLine(this.Width);
            Console.WriteLine(this.Height);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start("regedit.exe");

            } catch (Exception)
            {
                MessageBox.Show("Unable to launch the registry editor due to lack of elevated privileges. Please restart the application with elevated privileges");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProcessStartInfo proc = new ProcessStartInfo();
            proc.FileName = "C:\\windows\\system32\\cmd.exe";
            proc.UseShellExecute = true;
            proc.Verb = "runas";
            try
            {
                Process.Start(proc);
            } catch (Exception)
            {
                DialogResult result = MessageBox.Show("Failed to start cmd.exe with evelated privileges. Would you like to run cmd.exe as a standard user?", "", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    proc.Verb = null;
                    Process.Start(proc);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            WindowsVersion wv = new WindowsVersion();
            Version v = WindowsVersion.GetRealVersion();
            bool supportedAction = false;

            if (v.Major >= 10)
            {
                supportedAction = true;
                Console.WriteLine("Action restarting into bios is supported");
            }

            if (supportedAction)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to boot into the BIOS? Your system will shutdown and boot into the BIOS the next time you turn on your computer", "Confirmation", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    StartShutDown("/s /fw /f /t 1", true);
                }
            }
            else
            {
                MessageBox.Show("Restarting directly into the BIOS is not supported on windows 8.1 and below. You must manually restart into the BIOS", "Unsupported action");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string hostName = Dns.GetHostName();
            string ipAddress = Dns.GetHostEntry(hostName)
                                  .AddressList
                                  .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                                  ?.ToString();
            MessageBox.Show("Your ipv4 adress is " + ipAddress);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            WindowsVersion wv = new WindowsVersion();
            Version v = WindowsVersion.GetRealVersion();
            bool supportedAction = false;

            if (v.Major == 6 && v.Minor >= 2)
            {
                supportedAction = true;
            }
            else if (v.Major >= 10)
            {
                supportedAction = true;
            }

            if (supportedAction)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to boot into the windows recovery menu? Your system will force restart",
                    "Confirmation",
                    MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    StartShutDown("/r /o /f /t 1", false);
                }
                else
                {
                    
                }
            }
            else
            {
                MessageBox.Show("Windows 7 and below does not support booting into the recovery menu. You must manually get a bootable usb or disc to access the recovery menu",
                        "Unsupported action");
            }
        }




        private static void StartShutDown(string param, bool requiresAdmin)
        {
            try
            {
                ProcessStartInfo proc = new ProcessStartInfo();
                proc.FileName = "cmd.exe";
                proc.WindowStyle = ProcessWindowStyle.Hidden;
                proc.Arguments = "/C shutdown " + param;
                if (requiresAdmin)
                {
                    proc.Verb = "runas";
                }
                Process.Start(proc);
            } catch (Exception)
            {

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ProcessStartInfo proc = new ProcessStartInfo();
            proc.FileName = "compmgmt.msc";
            proc.UseShellExecute = true;
            proc.Verb = "runas";
            try
            {
                Process.Start(proc);
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to launch computer management due to lack of elevated privileges. Please restart the application with elevated privileges");
            }
        }

        private void MultiTool_Load(object sender, EventArgs e)
        {
        }
    }
}
