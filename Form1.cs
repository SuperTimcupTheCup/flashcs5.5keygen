using System;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;
using System.Security.Principal;


namespace Flash_Keygen
{
    public partial class Form1 : Form
    {
        private IWavePlayer waveOut;
        private AudioFileReader audioFile;

        public Form1()
        {
            InitializeComponent();

            // Style buttons
            StyleButton(btnGenerate);
            StyleButton(btnAbout);
            StyleButton(btnExit);
            StyleButton(btnPatch);

            // Log Windows info
            LogWindowsInfo();

            // Play background music
            PlayBackgroundMusic("cryingsoul.mp3");
        }

        private void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = System.Drawing.Color.FromArgb(100, System.Drawing.Color.Black);
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = System.Drawing.Color.White;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string[] rows = new string[]
                {
                    "1302-1304-4833-4911-0992-1685",
                    "1302-1634-6868-4714-8623-3422",
                    "1302-1454-1086-5711-1996-5863",
                    "1302-1934-3533-5298-5428-4418",
                    "1302-1304-4833-4911-0992-1685",
                    "1302-1634-6868-4714-8623-3422",
                    "1302-1454-1086-5711-1996-5863"
                };

                Random rnd = new Random();
                txtOutput.Text = rows[rnd.Next(rows.Length)];
                LogConsole("Generated serial: " + txtOutput.Text);
            }
            catch (Exception ex)
            {
                LogConsole("Error in Generate: " + ex.Message);
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("This was developed by Timcup!!!!!! Sample text?", "About");
                LogConsole("About dialog opened.");
            }
            catch (Exception ex)
            {
                LogConsole("Error in About: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                LogConsole("Exit");
                LogConsole("Stopping NAudio.dll");

                if (waveOut != null)
                {
                    waveOut.Stop();
                    waveOut.Dispose();
                    audioFile.Dispose();
                    LogConsole("Audio stopped.");
                }
            }
            catch (Exception ex)
            {
                LogConsole("Error during exit: " + ex.Message);
            }
            finally
            {
                this.Close();
            }
        }

        private void PlayBackgroundMusic(string fileName)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, fileName);
                if (!File.Exists(path))
                {
                    LogConsole(fileName + " not found in executable folder.");
                    return;
                }

                waveOut = new WaveOutEvent();
                audioFile = new AudioFileReader(path);
                waveOut.Init(audioFile);
                waveOut.Play();
                LogConsole("Playing audio: " + fileName);
            }
            catch (Exception ex)
            {
                LogConsole("Error playing audio: " + ex.Message);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                if (waveOut != null)
                {
                    waveOut.Stop();
                    waveOut.Dispose();
                    audioFile.Dispose();
                }
            }
            catch (Exception ex)
            {
                LogConsole("Error closing audio: " + ex.Message);
            }
            base.OnFormClosing(e);
        }

        private void btnPatch_Click(object sender, EventArgs e)
        {
            string systemPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers\\etc\\hosts");
            string backupPath = systemPath + ".bak";

            try
            {
                // Check if running as admin
                if (!IsAdministrator())
                {
                    LogConsole("Administrator privileges required to replace the hosts file.");
                    return;
                }

                // Backup original hosts
                if (File.Exists(systemPath))
                {
                    File.Copy(systemPath, backupPath, true);
                    LogConsole("Backup created: " + backupPath);
                }

                // Choose patch based on OS
                string patchFile;
                if (Environment.OSVersion.Version.Major == 5) // XP
                {
                    patchFile = Path.Combine(Application.StartupPath, "hosts_xp");
                }
                else // Vista+
                {
                    patchFile = Path.Combine(Application.StartupPath, "hosts_vista_up");
                }

                if (!File.Exists(patchFile))
                {
                    LogConsole("Patch file not found: " + patchFile);
                    return;
                }

                // Replace hosts file
                File.Copy(patchFile, systemPath, true);
                LogConsole("Hosts file patched successfully using: " + patchFile);
            }
            catch (Exception ex)
            {
                LogConsole("Error patching hosts file: " + ex.Message);
            }
        }

        private bool IsAdministrator()
        {
            try
            {
                var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch (Exception ex)
            {
                LogConsole("Error checking admin: " + ex.Message);
                return false;
            }
        }

        private void LogWindowsInfo()
        {
            try
            {
                // Get OS info
                var os = Environment.OSVersion;

                // OS Version
                Version version = os.Version;
                string versionString = version.Major + "." + version.Minor + " (Build " + version.Build + ")";

                // NT version
                string ntVersion = os.Platform == PlatformID.Win32NT ? "NT" : "Non-NT";

                // Edition (simplified)
                string edition = "Unknown Edition";
                if (version.Major == 5 && version.Minor == 1)
                    edition = "Windows XP";
                else if (version.Major == 6 && version.Minor == 0)
                    edition = "Windows Vista";
                else if (version.Major == 6 && version.Minor == 1)
                    edition = "Windows 7";
                else if (version.Major == 6 && version.Minor == 2)
                    edition = "Windows 8";
                else if (version.Major == 6 && version.Minor == 3)
                    edition = "Windows 8.1";
                else if (version.Major == 10)
                    edition = "Windows 10/11";

                LogConsole("Windows Version: " + versionString);
                LogConsole("Edition: " + edition);
                LogConsole("NT Version: " + ntVersion);
            }
            catch (Exception ex)
            {
                LogConsole("Error logging Windows info: " + ex.Message);
            }
        }

        private void LogConsole(string message)
        {
            if (txtConsole.InvokeRequired)
            {
                txtConsole.Invoke(new Action(() => {
                    txtConsole.AppendText(message + Environment.NewLine);
                    txtConsole.SelectionStart = txtConsole.Text.Length;
                    txtConsole.ScrollToCaret();
                }));
            }
            else
            {
                txtConsole.AppendText(message + Environment.NewLine);
                txtConsole.SelectionStart = txtConsole.Text.Length;
                txtConsole.ScrollToCaret();
            }
        }

        // Empty handlers to match designer
        private void lblRandom_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}