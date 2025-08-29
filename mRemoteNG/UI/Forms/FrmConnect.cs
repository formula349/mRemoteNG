using System;
using System.Windows.Forms;
using mRemoteNG.Security;
using mRemoteNG.Themes;
using mRemoteNG.Resources.Language;
using System.Runtime.Versioning;
using mRemoteNG.Connection;
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;

namespace mRemoteNG.UI.Forms
{
    [SupportedOSPlatform("windows")]
    public partial class FrmConnect
    {
        private readonly ConnectionInfo _connectionInfo;
        private const string ThingWorxLogPath = @"%AppData%\Roaming\tw-ra-client\tw-ra-client.log";
        private const int MaxLogBytes = 1000000; // 1 MB

        public FrmConnect(ConnectionInfo connectionInfo)
        {
            InitializeComponent();
            _connectionInfo = connectionInfo;
        }


        private void FrmConnect_Load(object sender, EventArgs e)
        {
            ApplyTheme();

            // Set the initial values for the text boxes based on the connection info.
            txtHostname.Text = _connectionInfo.Hostname;
            txtPort.Text = _connectionInfo.Port.ToString();
            txtUsername.Text = _connectionInfo.Username ?? "";
            txtPassword.Text = _connectionInfo.Password ?? "";

            // If the clipboard has localhost:port, then prefill the hostname and port fields
            string clipboardText = Clipboard.GetText().Trim();
            if(!string.IsNullOrEmpty(clipboardText) && clipboardText.Contains("localhost:")) {
                string[] parts = clipboardText.Split(':');
                if(parts.Length == 2 && int.TryParse(parts[1], out int port)) {
                    txtHostname.Text = parts[0].Trim();
                    txtPort.Text = port.ToString();
                }
            } else {
                var lines = ReadThingWorxLogTail();
                var openPorts = GetOpenPortsFromLog(lines);

                // Just use the last open port if available
                if(openPorts.Count > 0) {
                    var lastPort = openPorts[openPorts.Count - 1];
                    txtHostname.Text = "localhost";
                    txtPort.Text = lastPort.Port.ToString();
                }
            }
        }

        public class OpenPortInfo
        {
            public DateTime StartTime { get; set; }
            public int Port { get; set; }
        }

        public string[] ReadThingWorxLogTail()
        {
            // Read the last 1MB from the log file
            if(!File.Exists(ThingWorxLogPath)) {
                return Array.Empty<string>();
            }

            try {
                using FileStream fs = new(ThingWorxLogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                if(fs.Length == 0) {
                    return Array.Empty<string>();
                }
                long startPosition = Math.Max(0, fs.Length - MaxLogBytes);
                fs.Seek(startPosition, SeekOrigin.Begin);
                using StreamReader reader = new(fs);
                string content = reader.ReadToEnd();
                return content.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            } catch(Exception ex) {
                return Array.Empty<string>();
            }
        }
        public List<OpenPortInfo> GetOpenPortsFromLog(string[] logLines)
        {
            // Extract open ports from the log lines
            var openPorts = new List<OpenPortInfo>();

            string sessionId = "";
            foreach(string line in logLines) {

                // Detect new sessions
                if(line.Contains("Start session: ")) {
                    // Get the last 7 characters for the session ID
                    sessionId = line.Substring(line.Length - 7).Trim();
                    continue;
                }

                // Detect closed sessions
                if(line.Contains($"Stopping session: *****{sessionId}")) {
                    sessionId = ""; // Reset session ID
                    continue;
                }

                // Detect the session port assigned
                if(sessionId != "" && line.Contains("Connect client to <localhost:")) {
                    // Extract the start time from the line
                    var startTimeStr = line.Substring(1, 23);

                    // Parse ISO 8601 date format
                    if(!DateTime.TryParseExact(startTimeStr, "yyyy-MM-ddTHH:mm:ss.fff", null, System.Globalization.DateTimeStyles.None, out DateTime startTime)) {
                        continue; // Skip if the date format is invalid
                    }

                    // Grab the last 6 characters from the line as the port number
                    string port = line.Substring(line.LastIndexOf(':') + 1).TrimEnd('>', ' ', '\r', '\n');
                    if(int.TryParse(port, out int portNumber) && portNumber > 0 && portNumber < 65536) {
                        openPorts.Add(new OpenPortInfo {
                            Port = portNumber,
                            StartTime = startTime,
                        });
                    }
                }

            }

            return openPorts;
        }

        /// <summary>
        /// Dispaly a dialog box with connection details
        /// </summary>
        public bool ShowConnect()
        {
            var dialog = ShowDialog();
            if(dialog == DialogResult.OK) {
                _connectionInfo.Hostname = txtHostname.Text.Trim();
                _connectionInfo.Port = int.TryParse(txtPort.Text.Trim(), out int port) ? port : 0;
                _connectionInfo.Username = txtUsername.Text.Trim();
                _connectionInfo.Password = txtPassword.Text.Trim();
            }
            return dialog == DialogResult.OK;
        }

        private void ConnectForm_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void TxtPort_TextChanged(object sender, EventArgs e)
        {
            // Prevent non-numeric input in the port field
            if(Regex.IsMatch(txtPort.Text, @"[^\d]")) {
                txtPort.Text = Regex.Replace(txtPort.Text, @"[^\d]", "");
            }
        }

        private void ApplyTheme()
        {
            if(!ThemeManager.getInstance().ActiveAndExtended) {
                return;
            }

            ThemeInfo activeTheme = ThemeManager.getInstance().ActiveTheme;

            BackColor = activeTheme.ExtendedPalette.getColor("Dialog_Background");
            ForeColor = activeTheme.ExtendedPalette.getColor("Dialog_Foreground");
        }
    }
}