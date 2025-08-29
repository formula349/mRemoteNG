using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using mRemoteNG.Connection;
using mRemoteNG.Connection.Protocol;
using mRemoteNG.Connection.Protocol.RDP;
using mRemoteNG.Container;
using mRemoteNG.Security;
using mRemoteNG.Tree;
using mRemoteNG.Tree.Root;

namespace mRemoteNG.Config.Serializers.ConnectionSerializers.Csv
{
    [SupportedOSPlatform("windows")]
    public class CsvConnectionsDeserializerMremotengFormat : IDeserializer<string, ConnectionTreeModel>
    {
        public ConnectionTreeModel Deserialize(string serializedData)
        {
            var lines = serializedData.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            List<string> csvHeaders = new();
            // used to map a connectioninfo to it's parent's GUID
            Dictionary<ConnectionInfo, string> parentMapping = new();

            for(var lineNumber = 0; lineNumber < lines.Length; lineNumber++) {
                var line = lines[lineNumber].Split(';');
                if(lineNumber == 0) {
                    csvHeaders = line.ToList();
                } else {
                    ConnectionInfo connectionInfo = ParseConnectionInfo(csvHeaders, line);
                    parentMapping.Add(connectionInfo, line[csvHeaders.IndexOf("Parent")]);
                }
            }

            RootNodeInfo root = CreateTreeStructure(parentMapping);
            ConnectionTreeModel connectionTreeModel = new();
            connectionTreeModel.AddRootNode(root);
            return connectionTreeModel;
        }

        private RootNodeInfo CreateTreeStructure(Dictionary<ConnectionInfo, string> parentMapping)
        {
            var root = new RootNodeInfo();

            foreach(KeyValuePair<ConnectionInfo, string> node in parentMapping) {
                // no parent mapped, add to root
                if(string.IsNullOrEmpty(node.Value)) {
                    root.AddChild(node.Key);
                    continue;
                }

                // search for parent in the list by GUID
                ContainerInfo parent = parentMapping
                             .Keys
                             .OfType<ContainerInfo>()
                             .FirstOrDefault(info => info.ConstantID == node.Value);

                if(parent != null) {
                    parent.AddChild(node.Key);
                } else {
                    root.AddChild(node.Key);
                }
            }

            return root;
        }

        private ConnectionInfo ParseConnectionInfo(IList<string> headers, string[] connectionCsv)
        {
            TreeNodeType nodeType = headers.Contains("NodeType")
                ? Enum.Parse<TreeNodeType>(connectionCsv[headers.IndexOf("NodeType")], true)
                : TreeNodeType.Connection;

            var nodeId = headers.Contains("Id")
                ? connectionCsv[headers.IndexOf("Id")]
                : Guid.NewGuid().ToString();

            ConnectionInfo connectionRecord = nodeType == TreeNodeType.Connection
                ? new ConnectionInfo(nodeId)
                : new ContainerInfo(nodeId);

            connectionRecord.Name = headers.Contains("Name")
                ? connectionCsv[headers.IndexOf("Name")]
                : "";

            connectionRecord.Description = headers.Contains("Description")
                ? connectionCsv[headers.IndexOf("Description")]
                : "";

            connectionRecord.Icon = headers.Contains("Icon")
                ? connectionCsv[headers.IndexOf("Icon")]
                : "";

            connectionRecord.Panel = headers.Contains("Panel")
                ? connectionCsv[headers.IndexOf("Panel")]
                : "";

            connectionRecord.Username = headers.Contains("UserViaAPI")
                ? connectionCsv[headers.IndexOf("UserViaAPI")]
                : "";

            connectionRecord.Username = headers.Contains("Username")
                ? connectionCsv[headers.IndexOf("Username")]
                : "";

            connectionRecord.Password = headers.Contains("Password")
                // ? connectionCsv[headers.IndexOf("Password")].ConvertToSecureString()
                // : "".ConvertToSecureString();
                ? connectionCsv[headers.IndexOf("Password")]
                : "";

            connectionRecord.Domain = headers.Contains("Domain")
                ? connectionCsv[headers.IndexOf("Domain")]
                : "";

            connectionRecord.Hostname = headers.Contains("Hostname")
                ? connectionCsv[headers.IndexOf("Hostname")]
                : "";

            connectionRecord.LoadBalanceInfo = headers.Contains("LoadBalanceInfo")
                ? connectionCsv[headers.IndexOf("LoadBalanceInfo")]
                : "";

            connectionRecord.MacAddress =
                headers.Contains("MacAddress")
                ? connectionCsv[headers.IndexOf("MacAddress")]
                : "";

            connectionRecord.UserField =
                headers.Contains("UserField")
                ? connectionCsv[headers.IndexOf("UserField")]
                : "";

            connectionRecord.RDGatewayUsername = headers.Contains("RDGatewayUsername")
                ? connectionCsv[headers.IndexOf("RDGatewayUsername")]
                : "";

            connectionRecord.RDGatewayPassword = headers.Contains("RDGatewayPassword")
                ? connectionCsv[headers.IndexOf("RDGatewayPassword")]
                : "";

            connectionRecord.RDGatewayDomain = headers.Contains("RDGatewayDomain")
                ? connectionCsv[headers.IndexOf("RDGatewayDomain")]
                : "";

            connectionRecord.RDGatewayHostname = headers.Contains("RDGatewayHostname")
                ? connectionCsv[headers.IndexOf("RDGatewayHostname")]
                : "";

            if(headers.Contains("RDGatewayExternalCredentialProvider")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("RDGatewayExternalCredentialProvider")], out ExternalCredentialProvider value)) {
                    connectionRecord.RDGatewayExternalCredentialProvider = value;
                }
            }

            connectionRecord.RDGatewayUserViaAPI = headers.Contains("RDGatewayUserViaAPI")
                ? connectionCsv[headers.IndexOf("RDGatewayUserViaAPI")]
                : "";

            connectionRecord.RDPStartProgram = headers.Contains("RDPStartProgram")
                ? connectionCsv[headers.IndexOf("RDPStartProgram")]
                : "";

            connectionRecord.RDPStartProgramWorkDir = headers.Contains("RDPStartProgramWorkDir")
                ? connectionCsv[headers.IndexOf("RDPStartProgramWorkDir")]
                : "";

            if(headers.Contains("Protocol")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("Protocol")], out ProtocolType protocolType)) {
                    connectionRecord.Protocol = protocolType;
                }
            }

            if(headers.Contains("Port")) {
                if(int.TryParse(connectionCsv[headers.IndexOf("Port")], out var port)) {
                    connectionRecord.Port = port;
                }
            }

            if(headers.Contains("ConnectToConsole")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("ConnectToConsole")], out var useConsoleSession)) {
                    connectionRecord.UseConsoleSession = useConsoleSession;
                }
            }

            if(headers.Contains("UseCredSsp")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("UseCredSsp")], out var value)) {
                    connectionRecord.UseCredSsp = value;
                }
            }

            if(headers.Contains("UseRestrictedAdmin")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("UseRestrictedAdmin")], out var value)) {
                    connectionRecord.UseRestrictedAdmin = value;
                }
            }
            if(headers.Contains("UseRCG")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("UseRCG")], out var value)) {
                    connectionRecord.UseRCG = value;
                }
            }


            if(headers.Contains("UseEnhancedMode")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("UseEnhancedMode")], out var value)) {
                    connectionRecord.UseEnhancedMode = value;
                }
            }

            if(headers.Contains("RDPAuthenticationLevel")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("RDPAuthenticationLevel")], out AuthenticationLevel value)) {
                    connectionRecord.RDPAuthenticationLevel = value;
                }
            }

            if(headers.Contains("Colors")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("Colors")], out RDPColors value)) {
                    connectionRecord.Colors = value;
                }
            }

            if(headers.Contains("Resolution")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("Resolution")], out RDPResolutions value)) {
                    connectionRecord.Resolution = value;
                }
            }

            if(headers.Contains("AutomaticResize")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("AutomaticResize")], out var value)) {
                    connectionRecord.AutomaticResize = value;
                }
            }

            if(headers.Contains("DisplayWallpaper")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("DisplayWallpaper")], out var value)) {
                    connectionRecord.DisplayWallpaper = value;
                }
            }

            if(headers.Contains("DisplayThemes")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("DisplayThemes")], out var value)) {
                    connectionRecord.DisplayThemes = value;
                }
            }

            if(headers.Contains("EnableFontSmoothing")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("EnableFontSmoothing")], out var value)) {
                    connectionRecord.EnableFontSmoothing = value;
                }
            }

            if(headers.Contains("EnableDesktopComposition")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("EnableDesktopComposition")], out var value)) {
                    connectionRecord.EnableDesktopComposition = value;
                }
            }

            if(headers.Contains("DisableFullWindowDrag")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("DisableFullWindowDrag")], out var value)) {
                    connectionRecord.DisableFullWindowDrag = value;
                }
            }

            if(headers.Contains("DisableMenuAnimations")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("DisableMenuAnimations")], out var value)) {
                    connectionRecord.DisableMenuAnimations = value;
                }
            }

            if(headers.Contains("DisableCursorShadow")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("DisableCursorShadow")], out var value)) {
                    connectionRecord.DisableCursorShadow = value;
                }
            }

            if(headers.Contains("DisableCursorBlinking")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("DisableCursorBlinking")], out var value)) {
                    connectionRecord.DisableCursorBlinking = value;
                }
            }

            if(headers.Contains("CacheBitmaps")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("CacheBitmaps")], out var value)) {
                    connectionRecord.CacheBitmaps = value;
                }
            }

            if(headers.Contains("RDGatewayUsageMethod")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("RDGatewayUsageMethod")], out RDGatewayUsageMethod value)) {
                    connectionRecord.RDGatewayUsageMethod = value;
                }
            }

            if(headers.Contains("RDGatewayUseConnectionCredentials")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("RDGatewayUseConnectionCredentials")], out RDGatewayUseConnectionCredentials value)) {
                    connectionRecord.RDGatewayUseConnectionCredentials = value;
                }
            }

            if(headers.Contains("Favorite")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("Favorite")], out var value)) {
                    connectionRecord.Favorite = value;
                }
            }

            if(headers.Contains("RdpVersion")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("RdpVersion")], true, out RdpVersion version)) {
                    connectionRecord.RdpVersion = version;
                }
            }
            if(headers.Contains("ExternalCredentialProvider")) {
                if(Enum.TryParse(connectionCsv[headers.IndexOf("ExternalCredentialProvider")], out ExternalCredentialProvider value)) {
                    connectionRecord.ExternalCredentialProvider = value;
                }
            }

            #region Inheritance

            if(headers.Contains("InheritCacheBitmaps")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritCacheBitmaps")], out var value)) {
                    connectionRecord.Inheritance.CacheBitmaps = value;
                }
            }

            if(headers.Contains("InheritColors")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritColors")], out var value)) {
                    connectionRecord.Inheritance.Colors = value;
                }
            }

            if(headers.Contains("InheritDescription")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDescription")], out var value)) {
                    connectionRecord.Inheritance.Description = value;
                }
            }

            if(headers.Contains("InheritDisplayThemes")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDisplayThemes")], out var value)) {
                    connectionRecord.Inheritance.DisplayThemes = value;
                }
            }

            if(headers.Contains("InheritDisplayWallpaper")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDisplayWallpaper")], out var value)) {
                    connectionRecord.Inheritance.DisplayWallpaper = value;
                }
            }

            if(headers.Contains("InheritEnableFontSmoothing")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritEnableFontSmoothing")], out var value)) {
                    connectionRecord.Inheritance.EnableFontSmoothing = value;
                }
            }

            if(headers.Contains("InheritEnableDesktopComposition")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritEnableDesktopComposition")], out var value)) {
                    connectionRecord.Inheritance.EnableDesktopComposition = value;
                }
            }

            if(headers.Contains("InheritDisableFullWindowDrag")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDisableFullWindowDrag")], out var value)) {
                    connectionRecord.Inheritance.DisableFullWindowDrag = value;
                }
            }

            if(headers.Contains("InheritDisableMenuAnimations")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDisableMenuAnimations")], out var value)) {
                    connectionRecord.Inheritance.DisableMenuAnimations = value;
                }
            }

            if(headers.Contains("InheritDisableCursorShadow")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDisableCursorShadow")], out var value)) {
                    connectionRecord.Inheritance.DisableCursorShadow = value;
                }
            }

            if(headers.Contains("InheritDisableCursorBlinking")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDisableCursorBlinking")], out var value)) {
                    connectionRecord.Inheritance.DisableCursorBlinking = value;
                }
            }

            if(headers.Contains("InheritDomain")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritDomain")], out var value)) {
                    connectionRecord.Inheritance.Domain = value;
                }
            }

            if(headers.Contains("InheritIcon")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritIcon")], out var value)) {
                    connectionRecord.Inheritance.Icon = value;
                }
            }

            if(headers.Contains("InheritPanel")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritPanel")], out var value)) {
                    connectionRecord.Inheritance.Panel = value;
                }
            }

            if(headers.Contains("InheritPassword")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritPassword")], out var value)) {
                    connectionRecord.Inheritance.Password = value;
                }
            }

            if(headers.Contains("InheritPort")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritPort")], out var value)) {
                    connectionRecord.Inheritance.Port = value;
                }
            }

            if(headers.Contains("InheritProtocol")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritProtocol")], out var value)) {
                    connectionRecord.Inheritance.Protocol = value;
                }
            }

            if(headers.Contains("InheritOpeningCommand")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritOpeningCommand")], out var value)) {
                    connectionRecord.Inheritance.OpeningCommand = value;
                }
            }

            if(headers.Contains("InheritResolution")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritResolution")], out var value)) {
                    connectionRecord.Inheritance.Resolution = value;
                }
            }

            if(headers.Contains("InheritAutomaticResize")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritAutomaticResize")], out var value)) {
                    connectionRecord.Inheritance.AutomaticResize = value;
                }
            }

            if(headers.Contains("InheritUseConsoleSession")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUseConsoleSession")], out var value)) {
                    connectionRecord.Inheritance.UseConsoleSession = value;
                }
            }

            if(headers.Contains("InheritUseCredSsp")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUseCredSsp")], out var value)) {
                    connectionRecord.Inheritance.UseCredSsp = value;
                }
            }

            if(headers.Contains("InheritUseRestrictedAdmin")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUseRestrictedAdmin")], out var value)) {
                    connectionRecord.Inheritance.UseRestrictedAdmin = value;
                }
            }

            if(headers.Contains("InheritUseRCG")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUseRCG")], out var value)) {
                    connectionRecord.Inheritance.UseRCG = value;
                }
            }

            if(headers.Contains("InheritExternalCredentialProvider")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritExternalCredentialProvider")], out var value)) {
                    connectionRecord.Inheritance.ExternalCredentialProvider = value;
                }
            }
            if(headers.Contains("InheritUserViaAPI")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUserViaAPI")], out var value)) {
                    connectionRecord.Inheritance.UserViaAPI = value;
                }
            }

            if(headers.Contains("InheritUsername")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUsername")], out var value)) {
                    connectionRecord.Inheritance.Username = value;
                }
            }

            if(headers.Contains("InheritRDPAuthenticationLevel")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDPAuthenticationLevel")], out var value)) {
                    connectionRecord.Inheritance.RDPAuthenticationLevel = value;
                }
            }

            if(headers.Contains("InheritLoadBalanceInfo")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritLoadBalanceInfo")], out var value)) {
                    connectionRecord.Inheritance.LoadBalanceInfo = value;
                }
            }

            if(headers.Contains("InheritOpeningCommand")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritOpeningCommand")], out var value)) {
                    connectionRecord.Inheritance.OpeningCommand = value;
                }
            }

            if(headers.Contains("InheritPreExtApp")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritPreExtApp")], out var value)) {
                    connectionRecord.Inheritance.PreExtApp = value;
                }
            }

            if(headers.Contains("InheritPostExtApp")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritPostExtApp")], out var value)) {
                    connectionRecord.Inheritance.PostExtApp = value;
                }
            }

            if(headers.Contains("InheritMacAddress")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritMacAddress")], out var value)) {
                    connectionRecord.Inheritance.MacAddress = value;
                }
            }

            if(headers.Contains("InheritUserField")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritUserField")], out var value)) {
                    connectionRecord.Inheritance.UserField = value;
                }
            }

            if(headers.Contains("InheritFavorite")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritFavorite")], out var value)) {
                    connectionRecord.Inheritance.Favorite = value;
                }
            }

            if(headers.Contains("InheritRDGatewayUsageMethod")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayUsageMethod")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayUsageMethod = value;
                }
            }

            if(headers.Contains("InheritRDGatewayHostname")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayHostname")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayHostname = value;
                }
            }

            if(headers.Contains("InheritRDGatewayUseConnectionCredentials")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayUseConnectionCredentials")],
                                  out var value)) {
                    connectionRecord.Inheritance.RDGatewayUseConnectionCredentials = value;
                }
            }

            if(headers.Contains("InheritRDGatewayUsername")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayUsername")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayUsername = value;
                }
            }

            if(headers.Contains("InheritRDGatewayPassword")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayPassword")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayPassword = value;
                }
            }

            if(headers.Contains("InheritRDGatewayDomain")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayDomain")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayDomain = value;
                }
            }

            if(headers.Contains("InheritRDGatewayExternalCredentialProvider")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayExternalCredentialProvider")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayExternalCredentialProvider = value;
                }
            }
            if(headers.Contains("InheritRDGatewayUserViaAPI")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDGatewayUserViaAPI")], out var value)) {
                    connectionRecord.Inheritance.RDGatewayUserViaAPI = value;
                }
            }


            if(headers.Contains("InheritRDPAlertIdleTimeout")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDPAlertIdleTimeout")], out var value)) {
                    connectionRecord.Inheritance.RDPAlertIdleTimeout = value;
                }
            }

            if(headers.Contains("InheritRDPMinutesToIdleTimeout")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRDPMinutesToIdleTimeout")], out var value)) {
                    connectionRecord.Inheritance.RDPMinutesToIdleTimeout = value;
                }
            }

            if(headers.Contains("InheritRdpVersion")) {
                if(bool.TryParse(connectionCsv[headers.IndexOf("InheritRdpVersion")], out var value)) {
                    connectionRecord.Inheritance.RdpVersion = value;
                }
            }

            #endregion

            return connectionRecord;
        }
    }
}