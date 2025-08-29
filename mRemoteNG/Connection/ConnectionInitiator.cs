using mRemoteNG.App;
using mRemoteNG.Connection.Protocol;
using mRemoteNG.Container;
using mRemoteNG.Messages;
using mRemoteNG.Resources.Language;
using mRemoteNG.Tools;
using mRemoteNG.UI.Forms;
using mRemoteNG.UI.Panels;
using mRemoteNG.UI.Tabs;
using mRemoteNG.UI.Window;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.Versioning;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace mRemoteNG.Connection
{
    [SupportedOSPlatform("windows")]
    public class ConnectionInitiator : IConnectionInitiator
    {
        private readonly PanelAdder _panelAdder = new();
        private readonly List<string> _activeConnections = [];

        public IEnumerable<string> ActiveConnections => _activeConnections;

        public static bool IsLocalPortListening(int port)
        {
            IPGlobalProperties ipProperties = IPGlobalProperties.GetIPGlobalProperties();
            IPEndPoint[] listeners = ipProperties.GetActiveTcpListeners();
            foreach(var ep in listeners) {
                if(ep.Port == port)
                    return true;
            }
            return false;
        }

        public bool SwitchToOpenConnection(ConnectionInfo connectionInfo)
        {
            InterfaceControl interfaceControl = FindConnectionContainer(connectionInfo);
            if(interfaceControl == null) {
                return false;
            }

            var connT = (ConnectionTab?)interfaceControl.FindForm();
            connT?.Focus();
            var findForm = (ConnectionTab?)interfaceControl.FindForm();
            findForm?.Show(findForm.DockPanel);
            return true;
        }

        public void OpenConnection(
            ContainerInfo containerInfo,
            ConnectionInfo.Force force = ConnectionInfo.Force.None,
            ConnectionWindow? conForm = null)
        {
            if(containerInfo == null || containerInfo.Children.Count == 0) {
                return;
            }

            foreach(ConnectionInfo child in containerInfo.Children) {
                if(child is ContainerInfo childAsContainer) {
                    OpenConnection(childAsContainer, force, conForm);
                } else {
                    OpenConnection(child, force, conForm);
                }
            }
        }

        public void OpenConnection(
            ConnectionInfo connectionInfo,
            ConnectionInfo.Force force = ConnectionInfo.Force.None,
            ConnectionWindow? conForm = null)
        {
            Debug.WriteLine($"OpenConnection: {connectionInfo?.Name}");
            if(connectionInfo == null) {
                return;
            }

            try {
                if(string.IsNullOrEmpty(connectionInfo.Hostname)) {
                    connectionInfo.Hostname = "localhost";
                }

                // Switch to an existing window
                if(SwitchToOpenConnection(connectionInfo)) {
                    return;
                }

                // See if the port is listening if localhost is used
                if(connectionInfo.Hostname.Equals("localhost", StringComparison.OrdinalIgnoreCase) && connectionInfo.Port > 0) {
                    if(!IsLocalPortListening(connectionInfo.Port)) {
                        if(!MiscTools.ConnectDialog(connectionInfo)) {
                            return;
                        }
                        
                    }

                }

                var protocolFactory = new ProtocolFactory();
                var connectionPanel = SetConnectionPanel(connectionInfo, force);
                if(string.IsNullOrEmpty(connectionPanel)) {
                    return;
                }

                ConnectionWindow connectionForm = SetConnectionForm(conForm, connectionPanel);
                Control? connectionContainer = null;

                // Handle connection through SSH tunnel:
                // in case of connection through SSH tunnel, connectionInfo gets cloned, so that modification of its name, hostname and port do not modify the original connection info
                // connectionInfoOriginal points to the original connection info in either case, for where its needed later on.
                ConnectionInfo connectionInfoOriginal = connectionInfo;

                ProtocolBase newProtocol = protocolFactory.CreateProtocol(connectionInfo);
                SetConnectionFormEventHandlers(newProtocol, connectionForm);
                SetConnectionEventHandlers(newProtocol);
                // in case of connection through SSH tunnel the container is already defined and must be use, else it needs to be created here
                if(connectionContainer == null) {
                    connectionContainer = SetConnectionContainer(connectionInfo, connectionForm);
                }

                BuildConnectionInterfaceController(connectionInfo, newProtocol, connectionContainer);
                // in case of connection through SSH tunnel the connectionInfo was modified but connectionInfoOriginal in all cases retains the original info
                // and is stored in interface control for further use
                newProtocol.InterfaceControl.OriginalInfo = connectionInfoOriginal;

                newProtocol.Force = force;

                if(newProtocol.Initialize() == false) {
                    newProtocol.Close();
                    return;
                }

                if(newProtocol.Connect() == false) {
                    newProtocol.Close();
                    return;
                }

                connectionInfoOriginal.OpenConnections.Add(newProtocol);
                _activeConnections.Add(connectionInfo.ConstantID);
                FrmMain.Default.SelectedConnection = connectionInfo;
            } catch(Exception ex) {
                Runtime.MessageCollector.AddExceptionStackTrace(Language.ConnectionOpenFailed, ex);
            }
        }

        #region Private
        private static InterfaceControl FindConnectionContainer(ConnectionInfo connectionInfo)
        {
            if(connectionInfo.OpenConnections.Count <= 0) {
                return null;
            }

            for(var i = 0; i <= Runtime.WindowList.Count - 1; i++) {
                // the new structure is ConnectionWindow.Controls[0].ActiveDocument.Controls[0]
                //                                       DockPanel                  InterfaceControl
                if(!(Runtime.WindowList[i] is ConnectionWindow connectionWindow)) {
                    continue;
                }

                if(connectionWindow.Controls.Count < 1) {
                    continue;
                }

                if(!(connectionWindow.Controls[0] is DockPanel cwDp)) {
                    continue;
                }

                foreach(IDockContent dockContent in cwDp.Documents) {
                    var tab = (ConnectionTab)dockContent;
                    var ic = InterfaceControl.FindInterfaceControl(tab);
                    if(ic == null) {
                        continue;
                    }

                    if(ic.Info == connectionInfo || ic.OriginalInfo == connectionInfo) {
                        return ic;
                    }
                }
            }

            return null;
        }

        private static string? SetConnectionPanel(ConnectionInfo connectionInfo, ConnectionInfo.Force force)
        {
            if(connectionInfo.Panel != "" && !force.HasFlag(ConnectionInfo.Force.OverridePanel) && !Properties.OptionsTabsPanelsPage.Default.AlwaysShowPanelSelectionDlg) {
                return connectionInfo.Panel;
            }

            FrmChoosePanel frmPnl = new();
            return frmPnl.ShowDialog() == DialogResult.OK
                ? frmPnl.Panel
                : null;
        }

        private ConnectionWindow SetConnectionForm(ConnectionWindow conForm, string connectionPanel)
        {
            var connectionForm = conForm ?? Runtime.WindowList.FromString(connectionPanel) as ConnectionWindow;

            if(connectionForm == null) {
                connectionForm = _panelAdder.AddPanel(connectionPanel);
            } else {
                connectionForm.Show(FrmMain.Default.pnlDock);
            }

            connectionForm.Focus();
            return connectionForm;
        }

        private static Control SetConnectionContainer(ConnectionInfo connectionInfo, ConnectionWindow connectionForm)
        {
            Control connectionContainer = connectionForm.AddConnectionTab(connectionInfo);
            return connectionContainer;
        }

        private static void SetConnectionFormEventHandlers(ProtocolBase newProtocol, Form connectionForm)
        {
            newProtocol.Closed += ((ConnectionWindow)connectionForm).Prot_Event_Closed;
        }

        private void SetConnectionEventHandlers(ProtocolBase newProtocol)
        {
            newProtocol.Disconnected += Prot_Event_Disconnected;
            newProtocol.Connected += Prot_Event_Connected;
            newProtocol.Closed += Prot_Event_Closed;
            newProtocol.ErrorOccured += Prot_Event_ErrorOccured;
        }

        private static void BuildConnectionInterfaceController(ConnectionInfo connectionInfo,
                                                               ProtocolBase newProtocol,
                                                               Control connectionContainer)
        {
            newProtocol.InterfaceControl = new InterfaceControl(connectionContainer, newProtocol, connectionInfo);
        }

        #endregion

        #region Event handlers

        private static void Prot_Event_Disconnected(object sender, string disconnectedMessage, int? reasonCode)
        {
            try {
                var prot = (ProtocolBase)sender;
                MessageClass msgClass = MessageClass.InformationMsg;

                if(prot.InterfaceControl.Info.Protocol == Protocol.ProtocolType.RDP) {
                    if(reasonCode > 3) {
                        msgClass = MessageClass.WarningMsg;
                    }
                }

                var strHostname = prot.InterfaceControl.OriginalInfo.Hostname;
                Runtime.MessageCollector.AddMessage(msgClass,
                                                    string.Format(
                                                                  Language.ProtocolEventDisconnected,
                                                                  disconnectedMessage,
                                                                  strHostname,
                                                                  prot.InterfaceControl.Info.Protocol.ToString()));
            } catch(Exception ex) {
                Runtime.MessageCollector.AddExceptionStackTrace(Language.ProtocolEventDisconnectFailed, ex);
            }
        }

        private void Prot_Event_Closed(object sender)
        {
            try {
                var prot = (ProtocolBase)sender;
                Runtime.MessageCollector.AddMessage(MessageClass.InformationMsg, Language.ConnenctionCloseEvent, true);
                string connDetail;
                if(prot.InterfaceControl.OriginalInfo.Hostname != "") {
                    connDetail = prot.InterfaceControl.OriginalInfo.Hostname;
                } else {
                    connDetail = "UNKNOWN";
                }

                Runtime.MessageCollector.AddMessage(MessageClass.InformationMsg, string.Format(Language.ConnenctionClosedByUser, connDetail, prot.InterfaceControl.Info.Protocol, Environment.UserName));
                prot.InterfaceControl.OriginalInfo.OpenConnections.Remove(prot);
                if(_activeConnections.Contains(prot.InterfaceControl.Info.ConstantID)) {
                    _activeConnections.Remove(prot.InterfaceControl.Info.ConstantID);
                }
            } catch(Exception ex) {
                Runtime.MessageCollector.AddExceptionStackTrace(Language.ConnenctionCloseEventFailed, ex);
            }
        }

        private static void Prot_Event_Connected(object sender)
        {
            var prot = (ProtocolBase)sender;
            Runtime.MessageCollector.AddMessage(MessageClass.InformationMsg, Language.ConnectionEventConnected,
                                                true);
            Runtime.MessageCollector.AddMessage(MessageClass.InformationMsg,
                                                string.Format(Language.ConnectionEventConnectedDetail,
                                                              prot.InterfaceControl.OriginalInfo.Hostname,
                                                              prot.InterfaceControl.Info.Protocol, Environment.UserName,
                                                              prot.InterfaceControl.Info.Description,
                                                              prot.InterfaceControl.Info.UserField));
        }

        private static void Prot_Event_ErrorOccured(object sender, string errorMessage, int? errorCode)
        {
            try {
                var prot = (ProtocolBase)sender;

                var msg = string.Format(
                                        Language.ConnectionEventErrorOccured,
                                        errorMessage,
                                        prot.InterfaceControl.OriginalInfo.Hostname,
                                        errorCode?.ToString() ?? "-");
                Runtime.MessageCollector.AddMessage(MessageClass.WarningMsg, msg);
            } catch(Exception ex) {
                Runtime.MessageCollector.AddExceptionStackTrace(Language.ConnectionFailed, ex);
            }
        }

        #endregion
    }
}