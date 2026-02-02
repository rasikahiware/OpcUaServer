//------------------working code--------------------------
using Opc.Ua;
using Opc.Ua.Server;
using System;
using System.Collections.Generic;

public class DemoNodeManager : CustomNodeManager2
{
    private BaseDataVariableState _temperatureNode;
    private BaseDataVariableState _rpmNode;
    private BaseDataVariableState _pressureNode;
    private BaseDataVariableState _vibrationNode;
    private BaseDataVariableState _forceNode;
    private Random _random = new Random();

    public DemoNodeManager(IServerInternal server, ApplicationConfiguration configuration)
        : base(server, configuration, "http://yourorganisation.org/Demo/")
    {
        SystemContext.NodeIdFactory = this;
    }

    public override void CreateAddressSpace(
        IDictionary<NodeId, IList<IReference>> externalReferences)
    {
        // 🔹 REQUIRED: link into Objects folder
        if (!externalReferences.TryGetValue(ObjectIds.ObjectsFolder, out var references))
        {
            references = new List<IReference>();
            externalReferences[ObjectIds.ObjectsFolder] = references;
        }

        // 🔹 Create Demo folder
        var demoFolder = new FolderState(null)
        {
            NodeId = new NodeId("DemoFolder", NamespaceIndex),
            BrowseName = new QualifiedName("DemoFolder", NamespaceIndex),
            DisplayName = "Demo Folder",
            TypeDefinitionId = ObjectTypeIds.FolderType
        };

        // 🔹 Attach DemoFolder → Objects
        demoFolder.AddReference(
            ReferenceTypeIds.Organizes,
            true,
            ObjectIds.ObjectsFolder);

        references.Add(new NodeStateReference(
            ReferenceTypeIds.Organizes,
            false,
            demoFolder.NodeId));

        AddPredefinedNode(SystemContext, demoFolder);

        // 🔹 Temperature variable
        _temperatureNode = new BaseDataVariableState(demoFolder)
        {
            NodeId = new NodeId("Temperature", NamespaceIndex),
            BrowseName = new QualifiedName("Temperature", NamespaceIndex),
            DisplayName = "Temperature",
            DataType = DataTypeIds.Double,
            ValueRank = ValueRanks.Scalar,
            AccessLevel = AccessLevels.CurrentReadOrWrite,
            UserAccessLevel = AccessLevels.CurrentReadOrWrite,
            Value = 25.0
        };

        demoFolder.AddChild(_temperatureNode);
        AddPredefinedNode(SystemContext, _temperatureNode);

        //---RPM node-- -
        _rpmNode = new BaseDataVariableState(demoFolder)
        {
            NodeId = new NodeId("RPM", NamespaceIndex),
            BrowseName = new QualifiedName("RPM", NamespaceIndex),
            DisplayName = "RPM",
            TypeDefinitionId = VariableTypeIds.BaseDataVariableType,
            DataType = DataTypeIds.Double,
            ValueRank = ValueRanks.Scalar,
            AccessLevel = AccessLevels.CurrentReadOrWrite,
            UserAccessLevel = AccessLevels.CurrentReadOrWrite,
            Value = 1000.0
        };
        demoFolder.AddChild(_rpmNode);
        AddPredefinedNode(SystemContext, _rpmNode);

        // --- Pressure node ---
        _pressureNode = new BaseDataVariableState(demoFolder)
        {
            NodeId = new NodeId("Pressure", NamespaceIndex),
            BrowseName = new QualifiedName("Pressure", NamespaceIndex),
            DisplayName = "Pressure",
            TypeDefinitionId = VariableTypeIds.BaseDataVariableType,
            DataType = DataTypeIds.Double,
            ValueRank = ValueRanks.Scalar,
            AccessLevel = AccessLevels.CurrentReadOrWrite,
            UserAccessLevel = AccessLevels.CurrentReadOrWrite,
            Value = 1.0
        };
        demoFolder.AddChild(_pressureNode);
        AddPredefinedNode(SystemContext, _pressureNode);

        // --- Vibration node ---
        _vibrationNode = new BaseDataVariableState(demoFolder)
        {
            NodeId = new NodeId("Vibration", NamespaceIndex),
            BrowseName = new QualifiedName("Vibration", NamespaceIndex),
            DisplayName = "Vibration",
            TypeDefinitionId = VariableTypeIds.BaseDataVariableType,
            DataType = DataTypeIds.Double,
            ValueRank = ValueRanks.Scalar,
            AccessLevel = AccessLevels.CurrentReadOrWrite,
            UserAccessLevel = AccessLevels.CurrentReadOrWrite,
            Value = 0.5
        };
        demoFolder.AddChild(_vibrationNode);
        AddPredefinedNode(SystemContext, _vibrationNode);

        // --- Force node ---
        _forceNode = new BaseDataVariableState(demoFolder)
        {
            NodeId = new NodeId("Force", NamespaceIndex),
            BrowseName = new QualifiedName("Force", NamespaceIndex),
            DisplayName = "Force",
            TypeDefinitionId = VariableTypeIds.BaseDataVariableType,
            DataType = DataTypeIds.Double,
            ValueRank = ValueRanks.Scalar,
            AccessLevel = AccessLevels.CurrentReadOrWrite,
            UserAccessLevel = AccessLevels.CurrentReadOrWrite,
            Value = 10.0
        };
        demoFolder.AddChild(_forceNode);
        AddPredefinedNode(SystemContext, _forceNode);

        Console.WriteLine("✅ Address space created successfully");
    }

    public void Update()
    {
        // --- Temperature ---
        if (_temperatureNode != null)
        {
            double newTemp = 20 + _random.NextDouble() * 10; // 20-30°C
            _temperatureNode.Value = newTemp;
            _temperatureNode.Timestamp = DateTime.UtcNow;
            _temperatureNode.ClearChangeMasks(SystemContext, true);
        }

        // --- RPM ---
        if (_rpmNode != null)
        {
            double newRpm = 1000 + _random.NextDouble() * 500; // 1000-1500 RPMx
            _rpmNode.Value = newRpm;
            _rpmNode.Timestamp = DateTime.UtcNow;
            _rpmNode.ClearChangeMasks(SystemContext, true);
        }

        // --- Pressure ---
        if (_pressureNode != null)
        {
            double newPressure = 1 + _random.NextDouble() * 4; // 1-5 bar
            _pressureNode.Value = newPressure;
            _pressureNode.Timestamp = DateTime.UtcNow;
            _pressureNode.ClearChangeMasks(SystemContext, true);
        }

        // --- Vibration ---
        if (_vibrationNode != null)
        {
            double newVibration = _random.NextDouble() * 5; // 0-5 mm/s
            _vibrationNode.Value = newVibration;
            _vibrationNode.Timestamp = DateTime.UtcNow;
            _vibrationNode.ClearChangeMasks(SystemContext, true);
        }

        // --- Force ---
        if (_forceNode != null)
        {
            double newForce = 50 + _random.NextDouble() * 50; // 50-100 N
            _forceNode.Value = newForce;
            _forceNode.Timestamp = DateTime.UtcNow;
            _forceNode.ClearChangeMasks(SystemContext, true);
        }
    }

}
