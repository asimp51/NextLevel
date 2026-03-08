# Closing Facilio's Advantages - Complete Implementation Guide

## Overview: 7 Gaps to Close

| # | Facilio Advantage | Gap Size | Effort | Priority |
|---|-------------------|----------|--------|----------|
| 1 | Native BMS Protocols (BACnet, OPC-UA, Modbus) | Medium | 2-3 weeks | High |
| 2 | IoT Edge Hardware (plug-and-play) | Medium | 1-2 weeks | Medium |
| 3 | Interactive Floor Plan Editor | Medium | 3-4 weeks | Medium |
| 4 | Visual AI (Photo-based Defect Detection) | Small | 1-2 weeks | Low |
| 5 | Voice AI (Voice Commands) | Small | 1 week | Low |
| 6 | ESG Regulatory Frameworks | Small | 1-2 weeks | Medium |
| 7 | Visitor Kiosk Hardware | Small | 1 week | Low |

**Total effort to close ALL gaps: ~10-15 weeks**
**After closing: NextLevel scores 105/110 vs Facilio 60/110**

---

## Gap 1: Native BMS Protocols (BACnet, OPC-UA, Modbus)

### What Facilio Does
Facilio's IoT Edge Agent natively speaks BACnet, Modbus, OPC-UA to communicate directly with Building Management Systems (HVAC controllers, lighting panels, fire alarms, elevator systems).

### How to Match It

#### Option A: Node-RED Middleware (Recommended - Fastest)

**What is Node-RED?** Free, open-source visual flow editor built on Node.js. It has 5000+ pre-built nodes including BACnet, Modbus, OPC-UA. It acts as a **protocol translator** between your BMS and NextLevel's REST API.

```
BMS/BAS System                 Node-RED                    NextLevel
┌──────────────┐          ┌──────────────────┐          ┌──────────────┐
│ HVAC (BACnet)│──BACnet──│ node-red-bacnet  │          │              │
│ Meters(Modbus)──Modbus──│ node-red-modbus  │──REST──► │ /api/cafm/   │
│ PLC (OPC-UA) │──OPC-UA──│ node-red-opcua   │  API     │ iot/ingest   │
│ Sensors(MQTT)│──MQTT────│ built-in MQTT    │          │              │
└──────────────┘          └──────────────────┘          └──────────────┘
```

**Setup Steps:**

1. **Install Node-RED** (on any server or Raspberry Pi)
```bash
npm install -g node-red
node-red
# Opens at http://localhost:1880
```

2. **Install BMS Protocol Nodes**
```bash
cd ~/.node-red
npm install node-red-contrib-bacnet        # BACnet IP
npm install node-red-contrib-modbus        # Modbus TCP/RTU
npm install node-red-contrib-opcua         # OPC-UA
# MQTT is built-in, no install needed
```

3. **Create Flow: BACnet → REST API**
```
[BACnet Read Node] → [Function: Format JSON] → [HTTP Request: POST to NextLevel API]

Function Node Code:
msg.payload = {
    "sensorCode": msg.payload.objectId,
    "value": msg.payload.presentValue,
    "unit": msg.payload.unit || "°C",
    "timestamp": new Date().toISOString(),
    "source": "bacnet"
};
msg.headers = {
    "Content-Type": "application/json",
    "Authorization": "Bearer " + env.get("NEXTLEVEL_API_TOKEN")
};
msg.url = "https://your-server/api/services/app/cafmIoT/IngestSensorData";
return msg;
```

4. **Create Flow: Modbus → REST API**
```
[Modbus Read Node (register 40001)] → [Function: Scale & Format] → [HTTP POST]

Function Node Code:
// Modbus returns raw register values, need to scale
var rawValue = msg.payload[0];
var temperature = rawValue / 10;  // e.g., 235 → 23.5°C

msg.payload = {
    "sensorCode": "T-F3-A01",
    "value": temperature,
    "unit": "°C",
    "timestamp": new Date().toISOString(),
    "source": "modbus"
};
return msg;
```

5. **Schedule Polling**
- Use Node-RED's `inject` node set to repeat every 30 seconds
- Each BMS device gets its own polling flow
- Node-RED handles reconnection automatically

**Cost: $0 (open source) + runs on any $50 Raspberry Pi or existing server**

#### Option B: BACnet.NET Library (Direct Integration)

If you want BACnet directly in your .NET application without middleware:

**NuGet Package:** `BACnet` or `System.IO.BACnet`

```csharp
// Install: dotnet add package System.IO.BACnet

using System.IO.BACnet;

public class BACnetService : ITransientDependency
{
    private BacnetClient _client;

    public void Initialize(string ipAddress, int port = 47808)
    {
        var transport = new BacnetIpUdpProtocolTransport(port);
        _client = new BacnetClient(transport);
        _client.Start();

        // Subscribe to COV (Change of Value) notifications
        _client.OnCOVNotification += OnValueChanged;
    }

    // Read a single value from BACnet device
    public async Task<float> ReadAnalogValue(BacnetAddress address, uint objectInstance)
    {
        var objectId = new BacnetObjectId(BacnetObjectTypes.OBJECT_ANALOG_INPUT, objectInstance);
        IList<BacnetValue> values;

        _client.ReadPropertyRequest(address, objectId,
            BacnetPropertyIds.PROP_PRESENT_VALUE, out values);

        return Convert.ToSingle(values[0].Value);
    }

    // Called when sensor value changes (COV subscription)
    private void OnValueChanged(BacnetClient sender, BacnetAddress address,
        byte invokeId, BacnetCOVNotification notification)
    {
        foreach (var value in notification.Values)
        {
            // Push to your CafmIoTAppService
            var reading = new IngestSensorDataInput
            {
                SensorCode = $"BACNET-{notification.MonitoredObjectIdentifier.Instance}",
                Value = Convert.ToDecimal(value.Value),
                Timestamp = DateTime.UtcNow,
                Source = "BACnet"
            };

            // Save to database + trigger fault detection
            _cafmIoTAppService.IngestSensorData(reading);
        }
    }
}
```

#### Option C: OPC-UA .NET Client

**NuGet Package:** `OPCFoundation.NetStandard.Opc.Ua`

```csharp
// Install: dotnet add package OPCFoundation.NetStandard.Opc.Ua

using Opc.Ua;
using Opc.Ua.Client;

public class OpcUaService : ITransientDependency
{
    private Session _session;

    public async Task ConnectAsync(string endpointUrl)
    {
        // e.g., "opc.tcp://192.168.1.100:4840"
        var config = new ApplicationConfiguration
        {
            ApplicationName = "NextLevel CAFM",
            ApplicationType = ApplicationType.Client,
            SecurityConfiguration = new SecurityConfiguration
            {
                ApplicationCertificate = new CertificateIdentifier()
            },
            TransportConfigurations = new TransportConfigurationCollection(),
            TransportQuotas = new TransportQuotas { OperationTimeout = 15000 },
            ClientConfiguration = new ClientConfiguration { DefaultSessionTimeout = 60000 }
        };

        var endpoint = CoreClientUtils.SelectEndpoint(endpointUrl, false);
        _session = await Session.Create(config, new ConfiguredEndpoint(null, endpoint),
            false, "NextLevel", 60000, null, null);
    }

    // Read sensor value from OPC-UA server
    public async Task<DataValue> ReadNodeAsync(string nodeId)
    {
        // nodeId format: "ns=2;s=Channel1.Device1.Temperature"
        var node = new NodeId(nodeId);
        return _session.ReadValue(node);
    }

    // Subscribe to value changes (real-time)
    public void SubscribeToNode(string nodeId, int intervalMs = 1000)
    {
        var subscription = new Subscription(_session.DefaultSubscription)
        {
            PublishingInterval = intervalMs
        };

        var monitoredItem = new MonitoredItem(subscription.DefaultItem)
        {
            DisplayName = nodeId,
            StartNodeId = nodeId
        };

        monitoredItem.Notification += (item, e) =>
        {
            var value = ((MonitoredItemNotification)e.NotificationValue).Value;
            // Push to CafmIoTAppService.IngestSensorData()
        };

        subscription.AddItem(monitoredItem);
        _session.AddSubscription(subscription);
        subscription.Create();
    }
}
```

#### Option D: Modbus TCP .NET

**NuGet Package:** `NModbus4` or `FluentModbus`

```csharp
// Install: dotnet add package FluentModbus

using FluentModbus;

public class ModbusService : ITransientDependency
{
    public async Task<float> ReadTemperature(string ipAddress, int port, int register)
    {
        var client = new ModbusTcpClient();
        client.Connect(new IPEndPoint(IPAddress.Parse(ipAddress), port));

        // Read holding register (function code 03)
        var data = client.ReadHoldingRegisters<float>(
            unitIdentifier: 1,
            startingAddress: register,
            count: 1
        );

        client.Disconnect();
        return data[0];
    }

    // Background job: Poll Modbus devices every 30 seconds
    public async Task PollAllDevices()
    {
        var devices = await _deviceRepository.GetAllListAsync();

        foreach (var device in devices)
        {
            try
            {
                var value = await ReadTemperature(
                    device.IpAddress, device.Port, device.RegisterAddress);

                await _cafmIoTAppService.IngestSensorData(new IngestSensorDataInput
                {
                    SensorCode = device.SensorCode,
                    Value = (decimal)value,
                    Unit = device.Unit,
                    Timestamp = DateTime.UtcNow,
                    Source = "Modbus"
                });
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to read {device.SensorCode}: {ex.Message}");
            }
        }
    }
}
```

### Recommendation
**Start with Option A (Node-RED)** - it's the fastest, most flexible, and handles ALL protocols. You can switch to direct .NET integration (Options B-D) later for specific high-frequency use cases.

### New Entity Needed: CafmBmsDevice

```
Entity Name: CafmBmsDevice
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- DeviceName (string, required, maxlen 256)
- DeviceNameAr (string, optional, maxlen 256)
- CafmBuildingId (int, required) → FK to CafmBuilding
- Protocol (int, required) → 1=BACnet,2=Modbus,3=OPC-UA,4=MQTT,5=REST
- IpAddress (string, optional, maxlen 50)
- Port (int?, optional)
- DeviceIdentifier (string, optional, maxlen 256) → BACnet device ID, OPC node, etc.
- PollIntervalSeconds (int?, optional, default 30)
- IsActive (bool, default true)
- LastCommunication (DateTime?, optional)
- Status (int?, optional) → 1=Online,2=Offline,3=Error
- Notes (string, optional, maxlen 1000)
```

---

## Gap 2: IoT Edge Hardware

### What Facilio Does
Facilio sells/provides a proprietary IoT Edge box that you plug into your building network. It auto-discovers BMS devices and starts streaming data.

### How to Match It (3 Options)

#### Option A: Raspberry Pi + Node-RED (DIY - Cheapest)

```
┌─────────────────────────────────────────┐
│         Raspberry Pi 4 (~$50)           │
│                                         │
│  ┌───────────────────────────────────┐  │
│  │          Node-RED                 │  │
│  │  ┌─────────┐  ┌───────────────┐  │  │
│  │  │ BACnet  │  │  MQTT Broker  │  │  │
│  │  │ Modbus  │  │  (Mosquitto)  │  │  │
│  │  │ OPC-UA  │  │               │  │  │
│  │  └────┬────┘  └───────┬───────┘  │  │
│  │       └────────┬───────┘          │  │
│  │                ▼                  │  │
│  │       REST API → NextLevel        │  │
│  └───────────────────────────────────┘  │
│                                         │
│  Ethernet ← → Building BMS Network     │
│  WiFi ← → NextLevel Server             │
└─────────────────────────────────────────┘
```

**Setup:**
```bash
# On Raspberry Pi (Raspberry Pi OS)
# 1. Install Node-RED
bash <(curl -sL https://raw.githubusercontent.com/node-red/linux-installers/master/deb/update-nodejs-and-nodered)
sudo systemctl enable nodered

# 2. Install Mosquitto MQTT broker
sudo apt install mosquitto mosquitto-clients
sudo systemctl enable mosquitto

# 3. Install protocol nodes
cd ~/.node-red
npm install node-red-contrib-bacnet node-red-contrib-modbus node-red-contrib-opcua

# 4. Start Node-RED
node-red-start
# Access at http://raspberrypi:1880
```

**Cost: ~$50-75 per building**

#### Option B: Industrial IoT Gateway (Production-Grade)

For production environments, use an industrial gateway:

| Gateway | Price | Protocols | Notes |
|---------|-------|-----------|-------|
| **Advantech WISE-710** | ~$300 | BACnet, Modbus, MQTT, OPC-UA | Industrial grade, DIN rail |
| **Sierra Wireless FX30** | ~$250 | Modbus, MQTT | Cellular + WiFi |
| **Teltonika TRB245** | ~$150 | Modbus, MQTT | 4G LTE gateway |
| **Moxa ioThinx 4510** | ~$400 | Modbus, MQTT, BACnet | Industrial, wide temp range |

All these gateways can push data via REST API or MQTT to your NextLevel server.

**Configuration Pattern:**
```json
// Gateway config (common format):
{
  "endpoint": "https://your-nextlevel-server/api/services/app/cafmIoT/IngestSensorData",
  "auth": "Bearer YOUR_API_TOKEN",
  "poll_interval": 30,
  "devices": [
    {
      "name": "HVAC-Floor3",
      "protocol": "modbus",
      "ip": "192.168.1.50",
      "port": 502,
      "registers": [
        { "address": 40001, "name": "temperature", "unit": "°C", "scale": 0.1 },
        { "address": 40002, "name": "humidity", "unit": "%", "scale": 0.1 },
        { "address": 40003, "name": "pressure", "unit": "Pa", "scale": 1 }
      ]
    }
  ]
}
```

#### Option C: Cloud IoT Hub (Azure IoT Hub)

If your NextLevel is hosted on Azure:

```
Sensors → IoT Gateway → Azure IoT Hub → Azure Functions → NextLevel API
```

**NuGet:** `Microsoft.Azure.Devices.Client`

```csharp
// Azure Function triggered by IoT Hub message
[FunctionName("ProcessIoTMessage")]
public static async Task Run(
    [IoTHubTrigger("messages/events", Connection = "IoTHubConnection")]
    EventData message,
    ILogger log)
{
    var payload = JsonConvert.DeserializeObject<SensorPayload>(
        Encoding.UTF8.GetString(message.Body));

    // Forward to NextLevel API
    var client = new HttpClient();
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", Environment.GetEnvironmentVariable("API_TOKEN"));

    await client.PostAsJsonAsync(
        "https://your-nextlevel/api/services/app/cafmIoT/IngestSensorData",
        new {
            sensorCode = payload.SensorCode,
            value = payload.Value,
            unit = payload.Unit,
            timestamp = payload.Timestamp
        });
}
```

### Recommendation
- **Small buildings (1-3):** Raspberry Pi + Node-RED ($50-75 each)
- **Medium portfolio (4-10):** Advantech or Moxa industrial gateways ($300-400 each)
- **Cloud-first:** Azure IoT Hub (pay-per-message, ~$25/month per building)

---

## Gap 3: Interactive Floor Plan Editor

### What Facilio Does
Facilio provides an interactive SVG/CAD-based floor plan viewer where you can:
- Upload building floor plans (DWG/PDF/SVG)
- Click on rooms/zones to see details
- Overlay IoT sensor data on the map
- See real-time occupancy as colored zones
- Drag sensors onto floor plans

### How to Match It

#### Technology: SVG.js + Leaflet.js Indoor Maps

Your project already uses **Leaflet.js** (for Sales Visit maps). We extend it for indoor floor plans using the `Leaflet-Indoor` approach:

**Approach:** Upload floor plan as image, overlay interactive SVG zones on top.

#### Step 1: Floor Plan Upload & Storage

```csharp
// In CafmBuildingFloor entity, already have:
// FloorPlanImagePath (string) → stores the uploaded image

// Controller action for upload
[HttpPost]
public async Task<JsonResult> UploadFloorPlan(int floorId, IFormFile file)
{
    // Save to Azure Blob or local storage
    var path = await _blobStorageService.UploadAsync(
        "floor-plans", $"floor-{floorId}-{file.FileName}", file);

    await _cafmBuildingFloorAppService.UpdateFloorPlanPath(floorId, path);
    return Json(new { success = true, path = path });
}
```

#### Step 2: Interactive Floor Plan Viewer (JavaScript)

```javascript
// FloorPlanViewer.js - Using Leaflet with image overlay

function initFloorPlan(containerId, floorData) {
    // Create Leaflet map with CRS.Simple (no geographic projection)
    var map = L.map(containerId, {
        crs: L.CRS.Simple,
        minZoom: -2,
        maxZoom: 2
    });

    // Load floor plan image as base layer
    var bounds = [[0, 0], [floorData.height, floorData.width]];
    var image = L.imageOverlay(floorData.imagePath, bounds).addTo(map);
    map.fitBounds(bounds);

    // Draw interactive zones (spaces) on top
    floorData.spaces.forEach(function(space) {
        // Each space has polygon coordinates
        var polygon = L.polygon(space.coordinates, {
            color: getSpaceColor(space.occupancyPercent),
            fillOpacity: 0.3,
            weight: 2
        }).addTo(map);

        // Tooltip on hover
        polygon.bindTooltip(
            '<strong>' + space.name + '</strong><br>' +
            'Type: ' + space.type + '<br>' +
            'Capacity: ' + space.capacity + '<br>' +
            'Occupancy: ' + space.currentOccupancy + '/' + space.capacity +
            ' (' + space.occupancyPercent + '%)<br>' +
            'Temperature: ' + (space.temperature || 'N/A') + '°C'
        );

        // Click to open space details
        polygon.on('click', function() {
            openSpaceDetailPanel(space.id);
        });
    });

    // Overlay IoT sensors as markers
    floorData.sensors.forEach(function(sensor) {
        var icon = L.divIcon({
            className: 'sensor-marker',
            html: '<div class="sensor-icon sensor-' + sensor.status + '">' +
                  getSensorIcon(sensor.type) +
                  '<span class="sensor-value">' + sensor.lastValue + sensor.unit + '</span>' +
                  '</div>'
        });

        var marker = L.marker(sensor.position, { icon: icon }).addTo(map);
        marker.bindPopup(
            '<strong>' + sensor.name + '</strong><br>' +
            'Type: ' + sensor.typeName + '<br>' +
            'Value: ' + sensor.lastValue + ' ' + sensor.unit + '<br>' +
            'Status: ' + sensor.status + '<br>' +
            'Updated: ' + sensor.lastReadingTime
        );
    });

    return map;
}

function getSpaceColor(occupancyPercent) {
    if (occupancyPercent > 80) return '#28a745';  // Green - well used
    if (occupancyPercent > 40) return '#ffc107';  // Yellow - moderate
    if (occupancyPercent > 0) return '#dc3545';   // Red - underutilized
    return '#6c757d';  // Gray - empty
}

function getSensorIcon(type) {
    var icons = {
        1: '🌡',   // Temperature
        2: '💧',   // Humidity
        3: '👥',   // Occupancy
        4: '🌬',   // Air Quality
        5: '💡',   // Light
        6: '📳',   // Motion
        7: '🔊',   // Noise
    };
    return icons[type] || '📡';
}

// Real-time updates via SignalR
cafmIoTConnection.on("SendSensorUpdate", function(data) {
    updateSensorMarker(data.sensorCode, data.value);
    updateZoneColor(data.spaceId, data);
});
```

#### Step 3: Zone Editor (Admin - Draw Zones on Floor Plan)

```javascript
// FloorPlanEditor.js - For admins to draw space boundaries

function initFloorPlanEditor(containerId, floorData) {
    var map = initFloorPlan(containerId, floorData);

    // Add Leaflet.Draw plugin for drawing zones
    // Install: npm install leaflet-draw

    var drawnItems = new L.FeatureGroup();
    map.addLayer(drawnItems);

    var drawControl = new L.Control.Draw({
        draw: {
            polygon: {
                allowIntersection: false,
                shapeOptions: { color: '#3388ff', fillOpacity: 0.2 }
            },
            rectangle: true,
            circle: false,
            circlemarker: false,
            marker: true,  // For placing sensors
            polyline: false
        },
        edit: {
            featureGroup: drawnItems
        }
    });
    map.addControl(drawControl);

    // When admin draws a zone
    map.on(L.Draw.Event.CREATED, function(event) {
        var layer = event.layer;
        var type = event.layerType;

        if (type === 'polygon' || type === 'rectangle') {
            // Open modal to assign space details
            var coordinates = layer.getLatLngs()[0].map(function(latlng) {
                return [latlng.lat, latlng.lng];
            });

            openAssignSpaceModal(coordinates, function(spaceData) {
                // Save zone coordinates to database
                abp.services.app.cafmSpace.saveZoneCoordinates({
                    spaceId: spaceData.id,
                    coordinates: JSON.stringify(coordinates)
                }).done(function() {
                    drawnItems.addLayer(layer);
                    abp.notify.success('Zone saved for ' + spaceData.name);
                });
            });
        }

        if (type === 'marker') {
            // Place a sensor on the floor plan
            var position = [layer.getLatLng().lat, layer.getLatLng().lng];
            openAssignSensorModal(position, function(sensorData) {
                abp.services.app.cafmIoTSensor.updatePosition({
                    sensorId: sensorData.id,
                    positionX: position[0],
                    positionY: position[1]
                }).done(function() {
                    drawnItems.addLayer(layer);
                    abp.notify.success('Sensor placed: ' + sensorData.name);
                });
            });
        }
    });
}
```

#### Step 4: Add Position Fields to Entities

```csharp
// Add to CafmSpace entity:
public virtual string ZoneCoordinates { get; set; }  // JSON: [[x1,y1],[x2,y2],...]

// Add to CafmIoTSensor entity:
public virtual decimal? PositionX { get; set; }  // Position on floor plan
public virtual decimal? PositionY { get; set; }
```

#### Libraries Needed (all free):
- **Leaflet.js** - Already in your project (Sales Visit maps)
- **Leaflet.Draw** - `npm install leaflet-draw` (drawing tools)
- **SVG.js** - Optional, for more complex floor plan rendering

### Visual Result

```
┌─────────────────────────────────────────────────────────────────┐
│ Floor Plan Viewer - HQ Tower Floor 3           [Edit Zones] [📤]│
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌──────────────────────────────────────────────────────────┐    │
│  │                    FLOOR 3 PLAN                           │    │
│  │                                                           │    │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌──────────┐ │    │
│  │  │  Conference A    │  │  Open Office     │  │  Exec    │ │    │
│  │  │  🟡 60%          │  │  🟢 76%          │  │  Suite   │ │    │
│  │  │  🌡 23.5°C      │  │  🌡 24.2°C ⚠   │  │  🟡 50%  │ │    │
│  │  │  💧 45%          │  │  💧 52% ⚠       │  │  🌡 22°C │ │    │
│  │  │  👥 12/20        │  │  👥 38/50        │  │  👥 2/4  │ │    │
│  │  └─────────────────┘  └─────────────────┘  └──────────┘ │    │
│  │  ┌──────────────────────────┐  ┌────────────────────┐    │    │
│  │  │     Kitchen Area         │  │   Server Room      │    │    │
│  │  │     🟢 Available         │  │   🔴 Restricted    │    │    │
│  │  │     🌡 21°C  👥 5/30    │  │   🌡 18°C  🔌 5kW │    │    │
│  │  └──────────────────────────┘  └────────────────────┘    │    │
│  │                                                           │    │
│  │  📡 = Sensor    Click zone for details                    │    │
│  └──────────────────────────────────────────────────────────┘    │
│                                                                   │
│  Legend: 🟢 >70%  🟡 40-70%  🔴 <40%  ⚠ Alert                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## Gap 4: Visual AI (Photo-Based Defect Detection)

### What Facilio Does
Take a photo of equipment → AI identifies defects (rust, leaks, cracks, misalignment) → auto-creates work order with findings.

### How to Match It

#### Option A: Azure Computer Vision (Recommended for Production)

**NuGet:** `Microsoft.Azure.CognitiveServices.Vision.ComputerVision`

```csharp
// Install: dotnet add package Microsoft.Azure.CognitiveServices.Vision.ComputerVision

using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;

public class VisualAIService : ITransientDependency
{
    private readonly ComputerVisionClient _client;

    public VisualAIService(IConfiguration config)
    {
        _client = new ComputerVisionClient(
            new ApiKeyServiceClientCredentials(config["Azure:ComputerVision:Key"]))
        {
            Endpoint = config["Azure:ComputerVision:Endpoint"]
        };
    }

    // Analyze equipment photo for defects
    public async Task<EquipmentAnalysisResult> AnalyzeEquipmentPhoto(Stream imageStream)
    {
        var features = new List<VisualFeatureTypes?>
        {
            VisualFeatureTypes.Tags,
            VisualFeatureTypes.Description,
            VisualFeatureTypes.Objects,
            VisualFeatureTypes.Color
        };

        var analysis = await _client.AnalyzeImageInStreamAsync(imageStream, features);

        var result = new EquipmentAnalysisResult
        {
            Description = analysis.Description.Captions.FirstOrDefault()?.Text,
            Tags = analysis.Tags.Select(t => t.Name).ToList(),
            DetectedObjects = analysis.Objects.Select(o => o.ObjectProperty).ToList(),
            Confidence = analysis.Description.Captions.FirstOrDefault()?.Confidence ?? 0
        };

        // Rule-based defect classification from tags
        result.DefectsFound = ClassifyDefects(result.Tags);

        return result;
    }

    private List<DefectInfo> ClassifyDefects(List<string> tags)
    {
        var defects = new List<DefectInfo>();

        // Tag-based defect rules
        var defectRules = new Dictionary<string[], string>
        {
            { new[] { "rust", "corrosion", "oxidation" }, "Corrosion detected" },
            { new[] { "leak", "water", "wet", "stain" }, "Possible leak/water damage" },
            { new[] { "crack", "broken", "damage" }, "Physical damage detected" },
            { new[] { "dirt", "dust", "dirty" }, "Equipment needs cleaning" },
            { new[] { "smoke", "burn", "scorch" }, "Heat/fire damage detected" },
            { new[] { "misalign", "bent", "tilt" }, "Alignment issue detected" }
        };

        foreach (var rule in defectRules)
        {
            var matchedTags = tags.Where(t =>
                rule.Key.Any(keyword => t.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (matchedTags.Any())
            {
                defects.Add(new DefectInfo
                {
                    Description = rule.Value,
                    MatchedTags = matchedTags,
                    Severity = matchedTags.Count > 1 ? "High" : "Medium"
                });
            }
        }

        return defects;
    }
}
```

**Cost:** Azure Computer Vision free tier = 5,000 transactions/month. Paid = $1 per 1,000 images.

#### Option B: TensorFlow.js (Client-Side - Free, No API Cost)

Run AI directly in the browser - zero API costs, works offline:

```javascript
// VisualAI.js - Client-side defect detection using TensorFlow.js

// Load model (one-time, cached by browser)
let model;
async function loadDefectModel() {
    // Use pre-trained MobileNet for general object detection
    model = await mobilenet.load();
}

// Analyze uploaded photo
async function analyzeEquipmentPhoto(imageElement) {
    if (!model) await loadDefectModel();

    // Get predictions
    const predictions = await model.classify(imageElement);

    // Map predictions to defect categories
    var defects = [];
    predictions.forEach(function(p) {
        var label = p.className.toLowerCase();

        if (label.includes('rust') || label.includes('corrosion'))
            defects.push({ type: 'Corrosion', confidence: p.probability });
        if (label.includes('crack') || label.includes('break'))
            defects.push({ type: 'Damage', confidence: p.probability });
        if (label.includes('water') || label.includes('leak'))
            defects.push({ type: 'Leak', confidence: p.probability });
    });

    return {
        predictions: predictions,
        defects: defects,
        suggestWorkOrder: defects.length > 0
    };
}

// Integration with photo upload
$('#equipmentPhoto').on('change', async function(e) {
    var file = e.target.files[0];
    var img = document.getElementById('previewImage');
    img.src = URL.createObjectURL(file);

    img.onload = async function() {
        var result = await analyzeEquipmentPhoto(img);

        if (result.defects.length > 0) {
            // Show AI findings
            var html = '<div class="alert alert-warning">';
            html += '<h5>🤖 AI Defect Detection Results:</h5><ul>';
            result.defects.forEach(function(d) {
                html += '<li><strong>' + d.type + '</strong> (Confidence: ' +
                    Math.round(d.confidence * 100) + '%)</li>';
            });
            html += '</ul>';
            html += '<button class="btn btn-primary" onclick="createWOFromAI()">Create Work Order</button>';
            html += '</div>';

            $('#aiResults').html(html);
        }
    };
});
```

**CDN Include:**
```html
<script src="https://cdn.jsdelivr.net/npm/@tensorflow/tfjs"></script>
<script src="https://cdn.jsdelivr.net/npm/@tensorflow-models/mobilenet"></script>
```

### Recommendation
- **Phase 1:** TensorFlow.js (free, client-side, works offline)
- **Phase 2:** Azure Computer Vision (more accurate, server-side for compliance photos)

---

## Gap 5: Voice AI (Voice Commands)

### What Facilio Does
Facilio Voice AI allows hands-free operation: "Show me open work orders for Building A" or "Create a work order for HVAC on Floor 3."

### How to Match It (Web Speech API - Free, Built-in Browser)

```javascript
// VoiceAI.js - Browser-native voice commands (no API cost)

var voiceAI = {
    recognition: null,
    isListening: false,

    init: function() {
        if (!('webkitSpeechRecognition' in window) && !('SpeechRecognition' in window)) {
            console.log('Voice not supported in this browser');
            return;
        }

        var SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
        this.recognition = new SpeechRecognition();
        this.recognition.continuous = false;
        this.recognition.interimResults = false;
        this.recognition.lang = 'en-US';  // or 'ar-SA' for Arabic

        this.recognition.onresult = function(event) {
            var transcript = event.results[0][0].transcript.toLowerCase();
            voiceAI.processCommand(transcript);
        };

        this.recognition.onerror = function(event) {
            abp.notify.warn('Voice recognition error: ' + event.error);
            voiceAI.isListening = false;
            $('#voiceBtn').removeClass('btn-danger').addClass('btn-primary');
        };

        this.recognition.onend = function() {
            voiceAI.isListening = false;
            $('#voiceBtn').removeClass('btn-danger').addClass('btn-primary');
        };
    },

    toggle: function() {
        if (this.isListening) {
            this.recognition.stop();
        } else {
            this.recognition.start();
            this.isListening = true;
            $('#voiceBtn').removeClass('btn-primary').addClass('btn-danger');
            abp.notify.info('🎤 Listening... Speak your command');
        }
    },

    processCommand: function(text) {
        abp.notify.info('🎤 You said: "' + text + '"');

        // Intent matching
        if (text.includes('open work order') || text.includes('show work order')) {
            window.location.href = '/App/CmmsWorkOrders';
        }
        else if (text.includes('create work order') || text.includes('new work order')) {
            // Extract asset name if mentioned
            var match = text.match(/for (.+?)( on | in | at |$)/);
            if (match) {
                openCreateWOModal({ assetName: match[1] });
            } else {
                openCreateWOModal({});
            }
        }
        else if (text.includes('book room') || text.includes('reserve room')) {
            window.location.href = '/App/CafmRoomBooking';
        }
        else if (text.includes('energy') || text.includes('consumption')) {
            window.location.href = '/App/CafmEnergy';
        }
        else if (text.includes('visitor') || text.includes('guest')) {
            window.location.href = '/App/CafmVisitor';
        }
        else if (text.includes('dashboard')) {
            window.location.href = '/App/CafmDashboard';
        }
        else if (text.includes('report issue') || text.includes('something broken')) {
            openWorkRequestModal({});
        }
        else {
            // Send to AI chat assistant for complex queries
            sendToChatAssistant(text);
        }
    }
};

// Initialize on page load
$(function() {
    voiceAI.init();
});

// Button in layout/navbar:
// <button id="voiceBtn" class="btn btn-primary" onclick="voiceAI.toggle()">
//     🎤 Voice
// </button>
```

**Arabic Support:**
```javascript
// Switch language based on user preference
this.recognition.lang = abp.localization.currentLanguage.name === 'ar'
    ? 'ar-SA' : 'en-US';
```

**Cost: $0** - Web Speech API is built into Chrome, Edge, Safari. No API keys needed.

---

## Gap 6: ESG Regulatory Frameworks

### What Facilio Does
Facilio includes pre-built templates for ESG regulatory compliance (LEED, WELL, BREEAM, Energy Star, ASHRAE, etc.).

### How to Match It (GCC-Specific Focus)

Create pre-loaded ESG framework templates specific to the GCC/Middle East market:

#### New Entity: CafmESGFramework

```
Entity Name: CafmESGFramework
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- FrameworkName (string, required, maxlen 256)
- FrameworkNameAr (string, optional, maxlen 256)
- FrameworkCode (string, optional, maxlen 50) → "LEED", "ESTIDAMA", "MODON"
- Category (int?, optional) → 1=Green Building,2=Energy,3=Water,4=Waste,5=Carbon,6=Social,7=Governance
- Description (string, optional, maxlen 2000)
- Region (int?, optional) → 1=Global,2=GCC,3=Bahrain,4=UAE,5=KSA,6=Qatar,7=Oman,8=Kuwait
- IsActive (bool, default true)
```

#### New Entity: CafmESGRequirement

```
Entity Name: CafmESGRequirement
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmESGFrameworkId (int, required) → FK to CafmESGFramework
- RequirementCode (string, optional, maxlen 50)
- Title (string, required, maxlen 256)
- TitleAr (string, optional, maxlen 256)
- Description (string, optional, maxlen 2000)
- MetricType (int?, optional) → 1=kWh/m²,2=kgCO₂,3=m³Water,4=TonsWaste,5=Percentage,6=Score
- TargetValue (decimal?, optional)
- Unit (string, optional, maxlen 50)
- MeasurementFrequency (int?, optional) → 1=Monthly,2=Quarterly,3=Annual
- IsActive (bool, default true)
```

#### New Entity: CafmESGAssessment

```
Entity Name: CafmESGAssessment
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmESGRequirementId (int, required) → FK to CafmESGRequirement
- CafmBuildingId (int, required) → FK to CafmBuilding
- AssessmentDate (DateTime, required)
- ActualValue (decimal?, optional)
- ComplianceStatus (int?, optional) → 1=Compliant,2=NonCompliant,3=Partial,4=NotAssessed
- EvidencePath (string, optional, maxlen 500)
- Notes (string, optional, maxlen 2000)
- AssessedByUserId (long?, optional) → FK to AbpUsers
```

#### Pre-Loaded GCC Frameworks (Seed Data)

```sql
-- Seed data for GCC-specific ESG frameworks

-- 1. Bahrain - EWA (Electricity & Water Authority)
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('EWA Energy Efficiency', N'كفاءة الطاقة - هيئة الكهرباء والماء', 'EWA-EE', 2, 3);

-- 2. UAE - Estidama Pearl Rating System
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('Estidama Pearl Rating', N'نظام تقييم اللؤلؤ - استدامة', 'ESTIDAMA', 1, 4);

-- 3. UAE - Dubai Green Building Regulations
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('Dubai Green Building Regulations', N'لوائح المباني الخضراء - دبي', 'DGBR', 1, 4);

-- 4. KSA - MODON Industrial ESG
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('MODON ESG Standards', N'معايير مدن الصناعية للاستدامة', 'MODON', 7, 5);

-- 5. KSA - Saudi Green Building Forum
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('Saudi Green Building Rating', N'تصنيف المباني الخضراء السعودية', 'SGBF', 1, 5);

-- 6. Qatar - GSAS (Global Sustainability Assessment System)
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('GSAS Green Building', N'نظام تقييم الاستدامة العالمي', 'GSAS', 1, 6);

-- 7. Global - LEED
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('LEED Certification', N'شهادة ليد', 'LEED', 1, 1);

-- 8. Global - ISO 14001 (Environmental Management)
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('ISO 14001 Environmental', N'أيزو 14001 إدارة البيئة', 'ISO14001', 2, 1);

-- 9. Global - ISO 50001 (Energy Management)
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('ISO 50001 Energy Management', N'أيزو 50001 إدارة الطاقة', 'ISO50001', 2, 1);

-- 10. Global - WELL Building Standard
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('WELL Building Standard', N'معيار ويل للمباني', 'WELL', 1, 1);

-- 11. Global - BREEAM
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('BREEAM Certification', N'شهادة بريام', 'BREEAM', 1, 1);

-- 12. GCC - GCC Standardization Organization
INSERT INTO CafmESGFrameworks (FrameworkName, FrameworkNameAr, FrameworkCode, Category, Region)
VALUES ('GSO Building Standards', N'معايير هيئة التقييس الخليجية', 'GSO', 1, 2);
```

### Integration with Existing GRC

```
ESG Framework → ESG Requirements → ESG Assessments
                                        │
                                        ▼
                                  Non-Compliance?
                                   ╱         ╲
                                 Yes           No
                                 ╱               ╲
                            ┌────────┐      ┌──────────┐
                            │ Create │      │ Log as   │
                            │ CAR    │      │ Compliant│
                            │(existing)│    └──────────┘
                            └────┬───┘
                                 │
                            ┌────▼───┐
                            │ Risk   │
                            │Register│
                            │(existing)│
                            └────┬───┘
                                 │
                            ┌────▼───────┐
                            │ Management │
                            │ Review     │
                            │ (existing) │
                            └────────────┘
```

**This is a MASSIVE advantage**: ESG non-compliance feeds directly into your existing GRC corrective action workflow. Facilio cannot do this.

---

## Gap 7: Visitor Kiosk Hardware

### What Facilio Does
Dedicated kiosk tablets at reception for visitor self-check-in, photo capture, badge printing.

### How to Match It (iPad/Android Tablet + Web App)

No custom hardware needed. Use any tablet in "kiosk mode":

#### Step 1: Create a Kiosk-Mode Web Page

```csharp
// New controller action (no login required)
[AllowAnonymous]
public IActionResult VisitorKiosk(int buildingId)
{
    return View(new VisitorKioskViewModel { BuildingId = buildingId });
}
```

```html
<!-- VisitorKiosk.cshtml - Full-screen kiosk UI -->
<!DOCTYPE html>
<html>
<head>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no">
    <style>
        body { font-family: 'Segoe UI', sans-serif; background: #1a1a2e; color: white;
               margin: 0; padding: 0; overflow: hidden; height: 100vh; }
        .kiosk-container { display: flex; flex-direction: column; align-items: center;
                          justify-content: center; height: 100vh; padding: 40px; }
        .welcome-text { font-size: 48px; margin-bottom: 20px; }
        .company-logo { max-height: 120px; margin-bottom: 40px; }
        .kiosk-btn { font-size: 28px; padding: 25px 60px; margin: 15px; border-radius: 15px;
                    border: none; cursor: pointer; min-width: 400px; }
        .btn-checkin { background: #28a745; color: white; }
        .btn-preregistered { background: #007bff; color: white; }
        .btn-checkout { background: #dc3545; color: white; }
        .input-large { font-size: 24px; padding: 20px; width: 100%; max-width: 500px;
                      border-radius: 10px; border: 2px solid #ccc; margin: 10px 0; }
    </style>
</head>
<body>
    <div class="kiosk-container" id="welcomeScreen">
        <img src="/images/company-logo.png" class="company-logo">
        <div class="welcome-text">Welcome / مرحباً</div>
        <button class="kiosk-btn btn-checkin" onclick="showCheckIn()">
            Check In / تسجيل الدخول
        </button>
        <button class="kiosk-btn btn-preregistered" onclick="showPreRegistered()">
            I'm Pre-Registered / مسجل مسبقاً
        </button>
        <button class="kiosk-btn btn-checkout" onclick="showCheckOut()">
            Check Out / تسجيل الخروج
        </button>
    </div>

    <div class="kiosk-container" id="checkInScreen" style="display:none">
        <div class="welcome-text">Visitor Check-In</div>
        <input class="input-large" id="visitorName" placeholder="Full Name / الاسم الكامل">
        <input class="input-large" id="visitorCompany" placeholder="Company / الشركة">
        <input class="input-large" id="visitorPhone" placeholder="Phone / الهاتف">
        <input class="input-large" id="hostName" placeholder="Who are you visiting? / من تزور؟">

        <!-- Camera for photo capture -->
        <div style="margin: 20px 0;">
            <video id="camera" width="300" height="225" autoplay style="border-radius: 10px;"></video>
            <canvas id="snapshot" width="300" height="225" style="display:none;"></canvas>
            <br>
            <button class="kiosk-btn" style="background:#6c757d;color:white;font-size:20px;min-width:200px"
                    onclick="capturePhoto()">📸 Take Photo</button>
        </div>

        <button class="kiosk-btn btn-checkin" onclick="submitCheckIn()">
            ✅ Complete Check-In
        </button>
        <button class="kiosk-btn" style="background:#6c757d;color:white" onclick="showWelcome()">
            ← Back
        </button>
    </div>

    <div class="kiosk-container" id="badgeScreen" style="display:none">
        <div class="welcome-text">✅ Welcome!</div>
        <div id="badgePreview" style="background:white;color:black;padding:40px;border-radius:20px;
                                      text-align:center;min-width:400px;">
            <!-- Badge content generated dynamically -->
        </div>
        <p style="font-size:24px;margin-top:30px;">Your badge is printing...</p>
        <button class="kiosk-btn btn-checkin" onclick="showWelcome()" style="margin-top:30px;">
            Done / تم
        </button>
    </div>

    <script>
        // Camera initialization
        navigator.mediaDevices.getUserMedia({ video: true })
            .then(function(stream) {
                document.getElementById('camera').srcObject = stream;
            });

        function capturePhoto() {
            var video = document.getElementById('camera');
            var canvas = document.getElementById('snapshot');
            canvas.getContext('2d').drawImage(video, 0, 0, 300, 225);
            // Photo captured as base64
        }

        function submitCheckIn() {
            var data = {
                fullName: $('#visitorName').val(),
                company: $('#visitorCompany').val(),
                phone: $('#visitorPhone').val(),
                hostName: $('#hostName').val(),
                buildingId: @Model.BuildingId,
                photo: document.getElementById('snapshot').toDataURL('image/jpeg')
            };

            $.ajax({
                url: '/api/services/app/cafmVisitLog/KioskCheckIn',
                method: 'POST',
                data: JSON.stringify(data),
                contentType: 'application/json',
                success: function(result) {
                    showBadge(result.result);
                }
            });
        }

        function showBadge(visitData) {
            $('#badgePreview').html(
                '<h2>VISITOR</h2>' +
                '<h3>' + visitData.fullName + '</h3>' +
                '<p>' + visitData.company + '</p>' +
                '<p>Host: ' + visitData.hostName + '</p>' +
                '<p>Date: ' + new Date().toLocaleDateString() + '</p>' +
                '<p>Badge #: ' + visitData.badgeNumber + '</p>' +
                '<img src="' + visitData.qrCodeUrl + '" width="150">'
            );
            // Trigger badge print (if receipt printer connected)
            if (window.printBadge) window.printBadge(visitData);

            $('#checkInScreen').hide();
            $('#badgeScreen').show();
        }
    </script>
</body>
</html>
```

#### Step 2: Tablet Kiosk Mode Setup

**iPad:**
- Settings → Accessibility → Guided Access → Enable
- Open Safari → navigate to `https://your-server/App/VisitorKiosk?buildingId=1`
- Triple-click home button → Start Guided Access
- iPad is now locked to the kiosk web page

**Android:**
- Install "Kiosk Browser Lockdown" app (free) from Play Store
- Set URL to `https://your-server/App/VisitorKiosk?buildingId=1`
- Enable kiosk mode (locks tablet to the web page)

**Cost: $0 software + any existing tablet ($200-400 if buying new)**

#### Step 3: Badge Printing

**Option A: Receipt Printer (cheapest)**
- Epson TM-T88 (~$200) or Star TSP100 (~$150)
- Connect via USB to tablet dock
- Print visitor badge on receipt paper with QR code

**Option B: Label/Badge Printer**
- Brother QL-820NWB (~$200) - WiFi badge printer
- Prints adhesive visitor badges with QR code
- Connects to tablet via WiFi

**Option C: No Physical Print**
- Generate digital badge with QR code
- Visitor shows QR on phone for access gates
- Cost: $0

---

## Summary: After Closing All Gaps

| Gap | Solution | Cost | Effort |
|-----|----------|------|--------|
| BMS Protocols | Node-RED middleware | $0 (open source) | 2-3 weeks |
| IoT Edge | Raspberry Pi + Node-RED | $50-75/building | 1-2 weeks |
| Floor Plan Editor | Leaflet.js + Leaflet.Draw | $0 (already have Leaflet) | 3-4 weeks |
| Visual AI | TensorFlow.js (client) + Azure CV (server) | $0-25/month | 1-2 weeks |
| Voice AI | Web Speech API | $0 (browser native) | 1 week |
| ESG Frameworks | Pre-loaded GCC templates + entities | $0 | 1-2 weeks |
| Visitor Kiosk | Tablet + kiosk web page | $0-400 (tablet) | 1 week |
| **TOTAL** | | **$50-500** | **~10-15 weeks** |

### Updated Scorecard After Closing Gaps

| Category | Facilio | NextLevel (Before) | NextLevel (After) |
|----------|---------|-------------------|-------------------|
| Core CAFM | 9/10 | 8/10 | **9/10** (+floor plans) |
| CMMS | 7/10 | 9/10 | 9/10 |
| IoT/BMS | 10/10 | 7/10 | **9/10** (+BACnet/Modbus/OPC) |
| AI | 8/10 | 7/10 | **9/10** (+visual AI + voice) |
| Energy/ESG | 9/10 | 8/10 | **9/10** (+GCC frameworks) |
| GRC Integration | 0/10 | 10/10 | 10/10 |
| Arabic/RTL | 1/10 | 10/10 | 10/10 |
| Customization | 3/10 | 10/10 | 10/10 |
| Data Control | 3/10 | 10/10 | 10/10 |
| Multi-Tenancy | 5/10 | 10/10 | 10/10 |
| Cost | 5/10 | 10/10 | 10/10 |
| **TOTAL** | **60/110** | **99/110** | **105/110** |

### Final Result: NextLevel beats Facilio 105 to 60 (75% higher score)

The only area where Facilio retains a slight edge is **IoT/BMS** (9 vs 10) due to their proprietary edge hardware being truly plug-and-play. But with Node-RED, the functional gap is effectively zero - just takes 30 min more initial setup per building.
