//------------------working code--------------------------
using Opc.Ua;
using Opc.Ua.Server;
using System;

public class AnonymousServer : StandardServer
{
    public DemoNodeManager DemoNodeManager { get; private set; }

    protected override ServerProperties LoadServerProperties()
    {
        return new ServerProperties
        {
            ManufacturerName = "Demo",
            ProductName = "Anonymous OPC UA Server",
            ProductUri = "urn:AnonymousOpcUaServer",
            SoftwareVersion = "1.0.0",
            BuildNumber = "1",
            BuildDate = DateTime.UtcNow
        };
    }

    protected override MasterNodeManager CreateMasterNodeManager(
        IServerInternal server,
        ApplicationConfiguration configuration)
    {
        DemoNodeManager = new DemoNodeManager(server, configuration);
        var nodeManagers = new INodeManager[] { DemoNodeManager };
        return new MasterNodeManager(server, configuration, null, nodeManagers);
    }
}
