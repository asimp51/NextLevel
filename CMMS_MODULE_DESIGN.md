# CMMS Module Design - Updated After Limble & Fiix Comparison

## Competitive Analysis

### Feature Gap Analysis: Our CMMS vs Limble vs Fiix

| Feature | Limble | Fiix | Our Original Plan | Updated Plan |
|---|---|---|---|---|
| **QR Code for Assets** | Yes + scanning | Yes + auto-generated | Missing | **Added** |
| **QR Work Request Portal** | Yes (no login) | Yes (guest user) | Missing | **Added** |
| **Offline Mobile** | Yes | Yes | Missing | **Added** |
| **Nested PMs** | No | Yes (unique) | No | **Added** |
| **Meter-Based PM** | Yes | Yes | Only time-based | **Added** |
| **Multi-Asset Work Orders** | No | Yes | No | **Added** |
| **Purchasing/RFQ** | Basic | Full workflow | Missing | **Added** |
| **Work Request Portal** | Yes | Yes | Missing | **Added** |
| **AI Prescriptive WOs** | Coming 2026 | Yes (GenAI) | Basic AI fill | **Enhanced** |
| **AI Asset Snap (Photo)** | Yes | No | Missing | **Added** |
| **AI Parts Forecaster** | No | Yes | Basic reorder | **Enhanced** |
| **Vendor Management** | Basic | Full | Missing | **Added** |
| **Downtime Tracking** | Yes | Yes | Partial | **Added** |
| **User Certification** | No | Yes | Missing | **Added** |
| **Asset Health/IoT** | Monnit | PLC/SCADA | Rule-based | **Enhanced** |
| **Barcode Support** | Yes | 8 types | Missing | **Added** |
| **Request Portal** | QR-based | Guest account | Missing | **Added** |
| **MTBF/MTTR KPIs** | Yes | Yes | Yes | Yes |
| **Calendar View** | Yes | Yes | Yes | Yes |
| **Kanban Board** | No | No | Yes | **Advantage** |
| **AI Chat Assistant** | No | No | Yes | **Advantage** |
| **Audit Integration** | No | No | Yes | **Advantage** (GRC) |

### Key Comparison Summary

| Category | Limble CMMS | Fiix CMMS |
|---|---|---|
| **Target Market** | SMB to mid-market; ease-of-use focused | Mid-market to enterprise; industrial/manufacturing focused |
| **AI Maturity** | Newer AI features (2025/2026 rollout) | More mature AI (Foresight engine, GenAI prescriptive WOs) |
| **Free Tier** | Full basic CMMS, unlimited everything | 25 PMs limit, unlimited WOs |
| **Paid Entry** | $28/user/month | $45/user/month |
| **IoT Depth** | Monnit partnership + open API | Deep industrial IoT (PLC, SCADA, DCS, MES, HMI) |
| **Purchasing/RFQ** | Basic vendor management | Full purchasing workflow with RFPs/RFQs |
| **Nested PMs** | Not available | Yes (unique feature) |
| **Prescriptive AI WOs** | Not available | Yes (GenAI-powered) |
| **Mobile Redesign** | New technician-first app (2025) | Improved sync engine (2025) |
| **Enterprise Backing** | Independent (VC-funded) | Rockwell Automation subsidiary |
| **Ease of Use** | #1 rated across review sites | Good but steeper learning curve |
| **Support** | 24/7 US-based (all plans) | Business hours email/phone |

---

## Updated 12-Page CMMS Design (With QR Code Support)

### 1. CMMS Dashboard (Enhanced)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ CMMS Dashboard                                       [PDF] [Date Range]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐ ┌────────────┐│
│ │ Assets │ │Open WO │ │Overdue │ │PM Due  │ │ MTTR   │ │ AI Alerts  ││
│ │  245   │ │  18    │ │  3     │ │ 7 this │ │ 3.2hrs │ │   5        ││
│ │        │ │        │ │        │ │ week   │ │ -0.5   │ │            ││
│ └────────┘ └────────┘ └────────┘ └────────┘ └────────┘ └────────────┘│
│                                                                         │
│ ┌──────────────────────────────┐ ┌────────────────────────────────────┐│
│ │ WO by Status [ApexChart]     │ │ AI Predictive Alerts              ││
│ │                              │ │                                    ││
│ │    ┌────┐                    │ │ Compressor #12 - 87% failure      ││
│ │    │    │ ┌──┐               │ │    [Create WO] [View Asset] [QR]  ││
│ │    │    │ │  │ ┌──┐          │ │                                    ││
│ │    │    │ │  │ │  │ ┌──┐     │ │ HVAC #3 - Vibration anomaly      ││
│ │    │Open│ │IP│ │OH│ │OD│     │ │    [Create WO] [View Asset] [QR]  ││
│ │    └────┘ └──┘ └──┘ └──┘     │ │                                    ││
│ └──────────────────────────────┘ │ Generator #1 - Service in 7d      ││
│                                  │    [View PM] [View Asset] [QR]     ││
│ ┌──────────────────────────────┐ └────────────────────────────────────┘│
│ │ Monthly Trend [ApexChart]    │ ┌────────────────────────────────────┐│
│ │ Created -- Completed --     │ │ Upcoming PM Calendar               ││
│ │                              │ │ ┌───┬───┬───┬───┬───┬───┬───┐    ││
│ │                              │ │ │Mon│Tue│Wed│Thu│Fri│Sat│Sun│    ││
│ │                              │ │ │ 2 │   │ 1 │   │ 3 │   │   │    ││
│ └──────────────────────────────┘ │ └───┴───┴───┴───┴───┴───┴───┘    ││
│                                  └────────────────────────────────────┘│
│ ┌─────────────────────────────────────────────────────────────────────┐│
│ │ Recent Work Requests (Public Portal)                    [View All] ││
│ │ ┌────────┬─────────────────────┬──────────┬─────────┬───────────┐ ││
│ │ │ REQ-45 │ AC not working Fl.3 │ 10 min   │ New     │ [Approve] │ ││
│ │ │ REQ-44 │ Light flickering    │ 2 hrs    │ New     │ [Approve] │ ││
│ │ │ REQ-43 │ Door lock broken    │ 5 hrs    │Approved │ [View WO] │ ││
│ │ └────────┴─────────────────────┴──────────┴─────────┴───────────┘ ││
│ └─────────────────────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────────────┘
```

**New vs Original:** Added PM Calendar, Work Requests section, QR links on alerts, MTTR KPI card

---

### 2. Asset Management (Enhanced with QR + Location Tree - Fiix Style)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Asset Management                                                        │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [+ Add Asset] [AI Asset Snap] [Import Excel] [Print QR Codes]         │
│                                                                         │
│ ┌──────────────┐ ┌────────────────────────────────────────────────────┐│
│ │ Asset Tree    │ │ Search: [___________] [Category v] [Status v] [Loc v]│
│ │               │ │                                                    ││
│ │ v Building A  │ │┌────┬───────────┬────────┬────────┬──────┬──────┐││
│ │   v Floor 1   │ ││ QR │Asset Name │Category│ Status │Health│Action│││
│ │     Pump #1   │ │├────┼───────────┼────────┼────────┼──────┼──────┤││
│ │     Pump #2   │ ││[QR]│Compressor │ HVAC   │ Run    │ 78%  │      │││
│ │     HVAC #1   │ ││ 12 │           │        │        │      │      │││
│ │   v Floor 2   │ │├────┼───────────┼────────┼────────┼──────┼──────┤││
│ │     Gen #1    │ ││[QR]│Generator  │ Power  │ Run    │ 92%  │      │││
│ │ v Building B  │ ││ 01 │           │        │        │      │      │││
│ │   v Floor 1   │ │├────┼───────────┼────────┼────────┼──────┼──────┤││
│ │     Boiler #1 │ ││[QR]│Pump Unit  │Plumbing│ Warn   │ 45%  │      │││
│ │               │ ││ 03 │           │        │        │      │      │││
│ │ [+ Location]  │ │└────┴───────────┴────────┴────────┴──────┴──────┘││
│ └──────────────┘ └────────────────────────────────────────────────────┘│
└─────────────────────────────────────────────────────────────────────────┘
```

**Fiix-Style Location Tree:** Left panel shows hierarchical location tree (Site > Building > Floor > Area). Clicking a location filters the right-side asset table. Assets are linked to locations and show under their parent in the tree. Supports drag-and-drop to move assets between locations.

**AI Asset Snap Modal (Camera/Upload):**
```
┌─────────────────────────────────────────────────────────────────────┐
│ AI Asset Snap - Create Asset from Photo                             │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│         Take Photo or Upload Image                                  │
│         [Camera]         [Upload File]                              │
│                                                                     │
│   ┌─────────────────────────────────────┐                          │
│   │    (Uploaded nameplate photo)        │                          │
│   │    CARRIER                          │                          │
│   │    Model: 30XA-200                  │                          │
│   │    S/N: SN2024001                   │                          │
│   │    Year: 2022                       │                          │
│   └─────────────────────────────────────┘                          │
│                                                                     │
│              [Extract Information]                                   │
│                                                                     │
│  -- AI Extracted Data (editable) --                                 │
│  Manufacturer: [Carrier            ] <-- AI detected                │
│  Model:        [30XA-200           ] <-- AI detected                │
│  Serial No:    [SN2024001          ] <-- AI detected                │
│  Year:         [2022               ] <-- AI detected                │
│  Category:     [HVAC           v]    <-- AI suggested               │
│  Asset Name:   [Carrier 30XA-200 Compressor] <-- AI generated      │
│                                                                     │
│  Confidence: ============.. 85%                                     │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                              [Cancel]  [Create Asset]               │
└─────────────────────────────────────────────────────────────────────┘
```

**Asset Detail (Enhanced with QR + Meters + Downtime):**
```
┌─────────────────────────────────────────────────────────────────────┐
│ Compressor #12                              [Print QR] [Log]       │
├─────────────────────────────────────────────────────────────────────┤
│ [General] [Specs] [Meters] [History] [Documents] [Downtime] [AI]   │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│ ┌──────────────────────────┐  ┌──────────────────────────────────┐ │
│ │       ┌─────────┐        │  │ Asset Name: [Compressor #12    ] │ │
│ │       │  QR     │        │  │ Code:       [CMP-012           ] │ │
│ │       │  CODE   │        │  │ Category:   [HVAC          v]   │ │
│ │       └─────────┘        │  │ Location:   [Bldg A-F1     v]   │ │
│ │    Asset QR Code         │  │ Parent:     [HVAC System #1 v]  │ │
│ │    Scan to view/request  │  │ Criticality:[High          v]   │ │
│ │    [Download] [Print]    │  │ Status:     [Running       v]   │ │
│ └──────────────────────────┘  │ Install:    [15/03/2022       ]  │ │
│                                │ Warranty:   [15/03/2025       ]  │ │
│                                │ Manufacturer:[Carrier          ] │ │
│                                │ Model:      [30XA-200          ] │ │
│                                │ Serial:     [SN2024001         ] │ │
│                                └──────────────────────────────────┘ │
│                                                                     │
│ -- Meters / Readings --                                             │
│ ┌────────────────┬───────────┬────────────┬────────────────────┐  │
│ │ Meter Name     │ Current   │ Unit       │ Last Updated       │  │
│ ├────────────────┼───────────┼────────────┼────────────────────┤  │
│ │ Run Hours      │ 12,450    │ Hours      │ 08/03/2026         │  │
│ │ Cycle Count    │ 34,200    │ Cycles     │ 08/03/2026         │  │
│ │ Temperature    │ 72 C      │ C          │ 08/03/2026         │  │
│ └────────────────┴───────────┴────────────┴────────────────────┘  │
│ [+ Add Reading]                                                    │
│                                                                     │
│ -- AI Health Score --                                               │
│ Overall: [============....] 78%                                     │
│ Electrical: 92%   Mechanical: 71%                                  │
│ Efficiency: 68%   Safety: 95%                                      │
│ AI: "Bearing wear detected. Schedule replacement within 2wks"      │
│                                                                     │
│ -- Downtime Log --                                                  │
│ ┌────────────┬────────────┬──────────┬────────────┬────────────┐  │
│ │ Start      │ End        │ Duration │ Reason     │ WO         │  │
│ ├────────────┼────────────┼──────────┼────────────┼────────────┤  │
│ │ 01/03 9:00 │ 01/03 14:00│ 5 hrs    │ Seal leak  │ WO-2019    │  │
│ │ 15/02 8:00 │ 15/02 10:30│ 2.5 hrs  │ Belt snap  │ WO-2005    │  │
│ └────────────┴────────────┴──────────┴────────────┴────────────┘  │
│ Total Downtime (YTD): 18.5 hrs  |  MTBF: 45 days  |  MTTR: 3.2h │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                          [Cancel]  [Save]           │
└─────────────────────────────────────────────────────────────────────┘
```

**New vs Original:** Added QR code display/print, Meters tab, Downtime tracking, MTBF/MTTR per asset, Location tree (Fiix-style)

---

### 3. Work Orders (Enhanced with Multi-Asset + Requests)

**List View:**
```
┌─────────────────────────────────────────────────────────────────────────┐
│ Work Orders                                       [Kanban|List|Calendar]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [+ New WO] [AI Create] [From Request (3)] [Export]                     │
│                                                                         │
│ Search: [__________] [Priority v] [Status v] [Assigned v] [Type v]     │
│                                                                         │
│ ┌────┬──────────────┬──────────┬────────┬────────┬────────┬──────────┐│
│ │ ID │ Title        │ Asset(s) │Priority│ Status │Assigned│ Due Date ││
│ ├────┼──────────────┼──────────┼────────┼────────┼────────┼──────────┤│
│ │2024│ Pump seal    │ Pump #3  │ High   │ Open   │ Ahmed  │ 10 Mar   ││
│ │    │ leak         │          │        │        │        │          ││
│ ├────┼──────────────┼──────────┼────────┼────────┼────────┼──────────┤│
│ │2023│ Annual HVAC  │ HVAC #1  │ Med    │In Prog │ Hassan │ 12 Mar   ││
│ │    │ service      │ HVAC #2  │        │        │        │          ││
│ │    │ (multi-asset)│ HVAC #3  │        │        │        │          ││
│ ├────┼──────────────┼──────────┼────────┼────────┼────────┼──────────┤│
│ │2022│ Fire panel   │ FP #1    │ High   │On Hold │ Ali    │ 08 Mar   ││
│ │    │ fault        │          │        │(parts) │        │ OVERDUE  ││
│ ├────┼──────────────┼──────────┼────────┼────────┼────────┼──────────┤│
│ │2021│ Light repair │ --       │ Low    │ Open   │ Unassn │ 15 Mar   ││
│ │    │ (from REQ-44)│          │        │        │        │          ││
│ └────┴──────────────┴──────────┴────────┴────────┴────────┴──────────┘│
└─────────────────────────────────────────────────────────────────────────┘
```

**Kanban View:**
```
┌─────────────────────────────────────────────────────────────────────────┐
│ Work Orders - Kanban View                          [Kanban|List|Calendar]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────────┐ ┌──────────────┐ ┌──────────────┐ ┌──────────────┐  │
│ │   OPEN (5)   │ │IN PROGRESS(3)│ │ ON HOLD (2)  │ │COMPLETED (8) │  │
│ ├──────────────┤ ├──────────────┤ ├──────────────┤ ├──────────────┤  │
│ │┌────────────┐│ │┌────────────┐│ │┌────────────┐│ │┌────────────┐│  │
│ ││ WO-2024    ││ ││ WO-2023    ││ ││ WO-2022    ││ ││ WO-2020    ││  │
│ ││ Pump seal  ││ ││ HVAC Svc   ││ ││ Fire panel ││ ││ Door fix   ││  │
│ ││ HIGH       ││ ││ MED        ││ ││ HIGH       ││ ││ LOW        ││  │
│ ││ Ahmed      ││ ││ Hassan     ││ ││ Ali        ││ ││ Ahmed      ││  │
│ ││ 10 Mar     ││ ││ 12 Mar     ││ ││ 08 Mar OVD ││ ││ Done 07 Mar││  │
│ │└────────────┘│ │└────────────┘│ │└────────────┘│ │└────────────┘│  │
│ │┌────────────┐│ │┌────────────┐│ │              │ │┌────────────┐│  │
│ ││ WO-2021    ││ ││ ...        ││ │              │ ││ ...        ││  │
│ ││ Light fix  ││ │└────────────┘│ │              │ │└────────────┘│  │
│ ││ LOW        ││ │              │ │              │ │              │  │
│ │└────────────┘│ │              │ │              │ │              │  │
│ └──────────────┘ └──────────────┘ └──────────────┘ └──────────────┘  │
│                                                                         │
│ Drag cards between columns to update status                            │
└─────────────────────────────────────────────────────────────────────────┘
```

**Work Order Create/Edit (Enhanced):**
```
┌─────────────────────────────────────────────────────────────────────┐
│ Create Work Order                                                   │
├─────────────────────────────────────────────────────────────────────┤
│ [Details] [Tasks] [Parts] [Labor] [Attachments] [AI]                │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  -- AI Quick Create --                                              │
│  [The pump on 2nd floor is making noise and leaking water ]        │
│                                    [AI Fill Form]                   │
│                                                                     │
│  Title:     [Pump #3 - Seal Leak & Bearing Noise     ]             │
│  Type:      [Corrective    v]   Priority: [High        v]         │
│  Category:  [Plumbing      v]   Due Date: [10/03/2026    ]        │
│                                                                     │
│  -- Assets (Multi-Select) --                                        │
│  [Scan QR]  [Search Asset v]                                       │
│  x Pump #3 (Bldg A, Floor 2)     Health: 45%                      │
│  [+ Add Another Asset]                                              │
│                                                                     │
│  Assigned To: [Ahmed Hassan      v]  Team: [Plumbing Team  v]     │
│  Est. Hours:  [4    ]                 Est. Cost: [150 BHD   ]      │
│                                                                     │
│  -- Tasks / Checklist --                                            │
│  [ ] 1. Isolate pump and lockout                                    │
│  [ ] 2. Drain remaining fluid                                       │
│  [ ] 3. Remove and inspect mechanical seal                          │
│  [ ] 4. Replace seal kit (MS-304)                                   │
│  [ ] 5. Inspect bearing condition                                   │
│  [ ] 6. Test run and check for leaks                                │
│  [+ Add Task]  [AI Generate Tasks]                                  │
│                                                                     │
│  -- Parts Required --                                               │
│  ┌───────────┬──────────────┬─────┬────────┬──────────────────┐    │
│  │ SKU       │ Part Name    │ Qty │ Stock  │ Status           │    │
│  ├───────────┼──────────────┼─────┼────────┼──────────────────┤    │
│  │ MS-304    │ Mech Seal Kit│  1  │  2     │ Available        │    │
│  │ BG-205    │ Bearing 6205 │  2  │  3     │ Available        │    │
│  └───────────┴──────────────┴─────┴────────┴──────────────────┘    │
│  [+ Add Part]  [AI Suggest Parts]                                   │
│                                                                     │
│  -- AI Insights --                                                  │
│  Similar: WO-1892 (same pump, seal, 3 hrs, 120 BHD)               │
│  Technician: Ahmed handled 12 similar jobs (avg 3.5 hrs)           │
│  Root cause pattern: 3rd seal failure in 6 months -                │
│    consider upgrading to ceramic seal (SKU: CS-304)                │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                     [Cancel]  [Save]  [Save & New]  │
└─────────────────────────────────────────────────────────────────────┘
```

**New vs Original:** Multi-asset WOs, QR scan to add asset, Task checklist tab, Parts tab with stock check, AI root cause detection

---

### 4. Preventive Maintenance (Enhanced with Nested PMs + Meters)

**List View:**
```
┌─────────────────────────────────────────────────────────────────────────┐
│ Preventive Maintenance                            [Calendar|List|Gantt] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [+ New PM] [AI Optimize All] [Export]                                  │
│                                                                         │
│ ┌──────┬────────────────┬──────────┬──────────┬───────┬───────┬──────┐│
│ │ ID   │ PM Name        │ Asset    │ Trigger  │Next   │Compli-│ AI   ││
│ │      │                │          │ Type     │Due    │ance   │      ││
│ ├──────┼────────────────┼──────────┼──────────┼───────┼───────┼──────┤│
│ │ PM-1 │ HVAC Filter    │ HVAC #2  │ Monthly  │ 10 Mar│ 92%   │ Adj  ││
│ │ PM-2 │ Gen Service    │ Gen #1   │ Quarter  │ 15 Mar│ 100%  │ OK   ││
│ │ PM-3 │ Pump Inspect   │ Pump #5  │ 500hrs   │ ~12Mar│ 88%   │ Adj  ││
│ │ PM-4 │┌Nested: Annual─┤──────────┼──────────┼───────┼───────┼──────┤│
│ │      ││ PM-4a Filter  │ HVAC #1  │ Monthly  │ 10 Mar│       │      ││
│ │      ││ PM-4b Coil    │ HVAC #1  │ Quarter  │ 10 Mar│ 95%   │ OK   ││
│ │      ││ PM-4c Full Svc│ HVAC #1  │ Annual   │ 10 Mar│       │      ││
│ │      │└───────────────┤          │          │       │       │      ││
│ │ PM-5 │ Elevator Svc   │ Elev #1  │ Monthly  │ 18 Mar│ 100%  │ OK   ││
│ │ PM-6 │ Pump Overhaul  │ Pump #3  │ 10000cy  │ ~20Mar│ 75%   │ Fix  ││
│ └──────┴────────────────┴──────────┴──────────┴───────┴───────┴──────┘│
│                                                                         │
│ Legend: Time-based  Meter-based  AI suggests adjustment                │
└─────────────────────────────────────────────────────────────────────────┘
```

**PM Create/Edit (with Nested + Meter-Based):**
```
┌─────────────────────────────────────────────────────────────────────┐
│ PM Schedule                                                         │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  PM Name:    [HVAC Complete Service       ]                        │
│  Asset:      [HVAC Unit #1          v]                             │
│  Assigned:   [HVAC Team             v]                             │
│                                                                     │
│  -- Trigger Type --                                                 │
│  ( ) Time-Based     ( ) Meter-Based     (*) Both (whichever first) │
│                                                                     │
│  Time: Every [1] [Month     v]  Start: [01/01/2026]               │
│  Meter: Every [500] [Run Hours v]  Current: 12,450 hrs             │
│                                                                     │
│  -- Nested PM Tasks (Fiix-style) --                                │
│  When this PM is due, include tasks based on their frequency:      │
│                                                                     │
│  [x] Monthly Tasks:                                                 │
│    [ ] Replace air filters                                          │
│    [ ] Check refrigerant levels                                     │
│    [ ] Clean drain pan                                              │
│                                                                     │
│  [x] Quarterly Tasks (every 3rd PM):                               │
│    [ ] Clean condenser coils                                        │
│    [ ] Inspect electrical connections                               │
│    [ ] Check belt tension and condition                             │
│                                                                     │
│  [x] Annual Tasks (every 12th PM):                                 │
│    [ ] Full compressor inspection                                   │
│    [ ] Refrigerant leak test                                        │
│    [ ] Motor bearing lubrication                                    │
│    [ ] Control system calibration                                   │
│                                                                     │
│  [+ Add Frequency Group]  [AI Generate Checklist]                  │
│                                                                     │
│  -- AI Optimization --                                              │
│  Current: Monthly (30 days)                                        │
│  AI Suggests: Every 21 days                                         │
│  Reason: "Clogging rate +15% in summer months"                     │
│                                            [Apply] [Ignore]        │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                                          [Cancel]  [Save]           │
└─────────────────────────────────────────────────────────────────────┘
```

**New vs Original:** Nested PMs (from Fiix), Meter-based triggers, "Both" trigger option, frequency groups

---

### 5. Work Request Portal (NEW - from Limble/Fiix)

**Public Portal (No Login Required):**
```
┌─────────────────────────────────────────────────────────────────────────┐
│ Work Request Portal (Public - No Login Required)                       │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│         ┌─────────┐                                                    │
│         │ QR CODE │   Submit a Maintenance Request                     │
│         └─────────┘                                                    │
│         Scan QR code on equipment or fill the form below               │
│                                                                         │
│  -- Scanned Asset (auto-filled from QR) --                             │
│  Asset: Compressor #12 (Building A, Floor 1)                           │
│                                                                         │
│  Your Name:    [__________________________]                            │
│  Department:   [__________________________]                            │
│  Phone/Email:  [__________________________]                            │
│                                                                         │
│  Problem:      [Equipment not working  v]                              │
│                 Options: Equipment not working                          │
│                          Strange noise/vibration                        │
│                          Leak detected                                  │
│                          Safety hazard                                  │
│                          General maintenance                            │
│                          Other                                          │
│                                                                         │
│  Description:  [________________________________]                      │
│                [________________________________]                      │
│                                                                         │
│  Urgency:  ( ) Low  ( ) Medium  (*) High  ( ) Emergency               │
│                                                                         │
│  Photo:    [Take Photo]  [Upload]                                      │
│                                                                         │
│                    [Submit Request]                                      │
│                                                                         │
│  -- Track Your Request --                                               │
│  Request #: [REQ-___] [Track Status]                                   │
└─────────────────────────────────────────────────────────────────────────┘
```

**Admin - Request Management View:**
```
┌─────────────────────────────────────────────────────────────────────────┐
│ Work Requests Management                                               │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [Status: All v]  [Date Range]  [Department v]  [Urgency v]            │
│                                                                         │
│ ┌──────┬───────────────┬──────────┬────────┬────────┬────────────────┐│
│ │ ID   │ Problem       │ Asset    │Urgency │ Status │ Actions        ││
│ ├──────┼───────────────┼──────────┼────────┼────────┼────────────────┤│
│ │REQ-45│ AC not working│Comp. #12 │ High   │ New    │[Approve][Reject││
│ │      │ Fl.3          │(from QR) │        │        │[-> Create WO]  ││
│ ├──────┼───────────────┼──────────┼────────┼────────┼────────────────┤│
│ │REQ-44│ Light flicker │ --       │ Med    │ New    │[Approve][Reject││
│ │      │ Room 205      │          │        │        │[-> Create WO]  ││
│ ├──────┼───────────────┼──────────┼────────┼────────┼────────────────┤│
│ │REQ-43│ Door lock     │ --       │ Low    │Approved│[View WO-2021] ││
│ │      │ broken        │          │        │-> WO   │               ││
│ └──────┴───────────────┴──────────┴────────┴────────┴────────────────┘│
│                                                                         │
│ AI Auto-Triage: 2 requests auto-classified. [Review]                   │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 6. Inventory / Spare Parts (Enhanced with Purchasing)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Spare Parts & Purchasing                                               │
├─────────────────────────────────────────────────────────────────────────┤
│ [Inventory] [Purchase Orders] [Vendors]                                │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [+ Add Part] [Scan Barcode] [AI Reorder] [Import] [Export]            │
│                                                                         │
│ ┌──────┬──────────────┬────────┬─────┬─────┬────────┬─────┬─────────┐│
│ │ SKU  │ Part Name    │Category│ Qty │ Min │ Cost   │ Bar │ AI      ││
│ │      │              │        │     │     │        │ code│ Alert   ││
│ ├──────┼──────────────┼────────┼─────┼─────┼────────┼─────┼─────────┤│
│ │MS-304│ Mech Seal Kit│ Pumps  │  2  │  5  │ 45 BHD │[|||]│ Order   ││
│ │FL-110│ HVAC Filter  │ HVAC   │ 25  │ 10  │  8 BHD │[|||]│ OK      ││
│ │BG-205│ Bearing 6205 │ General│  3  │  4  │ 12 BHD │[|||]│ Low     ││
│ │BT-050│ V-Belt A50   │ General│ 15  │  5  │  6 BHD │[|||]│ OK      ││
│ │CB-220│ Contactor    │ Elec   │  0  │  2  │ 35 BHD │[|||]│ Order   ││
│ └──────┴──────────────┴────────┴─────┴─────┴────────┴─────┴─────────┘│
│                                                                         │
│ -- AI Parts Forecaster (Fiix-style) --                                 │
│ Predicted needs for next 30 days:                                      │
│ Part           Need   Reason                         Est. Cost         │
│ MS-304 Seal     8     3 PMs + 2 predicted failures   360 BHD          │
│ CB-220 Contact  4     2 scheduled + safety stock      140 BHD          │
│ BG-205 Bearing  6     5 from PM schedule              72 BHD          │
│ FL-110 Filter  20     Monthly PM across 5 HVACs       160 BHD          │
│                                            Total:     732 BHD          │
│            [Create Purchase Order for All]  [Select Items]             │
└─────────────────────────────────────────────────────────────────────────┘
```

**Purchase Order (NEW - from Fiix):**
```
┌─────────────────────────────────────────────────────────────────────┐
│ Create Purchase Order                                               │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  PO Number:  [PO-2026-045 ] (auto-generated)                      │
│  Vendor:     [Bahrain Industrial Supply v]                         │
│  Date:       [08/03/2026]    Expected: [15/03/2026]                │
│  Requested By: [Ahmed Hassan]                                       │
│                                                                     │
│  -- Items --                                                        │
│  ┌──────┬──────────────┬─────┬──────────┬──────────┬───────────┐  │
│  │ SKU  │ Part Name    │ Qty │Unit Price│ Total    │ WO/PM Ref │  │
│  ├──────┼──────────────┼─────┼──────────┼──────────┼───────────┤  │
│  │MS-304│ Mech Seal Kit│  8  │  45 BHD  │ 360 BHD  │ PM-3,PM-6 │  │
│  │CB-220│ Contactor    │  4  │  35 BHD  │ 140 BHD  │ WO-2022   │  │
│  │BG-205│ Bearing 6205 │  6  │  12 BHD  │  72 BHD  │ PM-3      │  │
│  └──────┴──────────────┴─────┴──────────┴──────────┴───────────┘  │
│  [+ Add Item]                           Subtotal:    572 BHD      │
│                                         Tax (10%):    57.2 BHD    │
│                                         Total:       629.2 BHD    │
│                                                                     │
│  Notes: [________________________________]                         │
│  Status: [Draft v]  -> Pending Approval -> Approved -> Received    │
│                                                                     │
├─────────────────────────────────────────────────────────────────────┤
│                    [Cancel]  [Save Draft]  [Submit for Approval]    │
└─────────────────────────────────────────────────────────────────────┘
```

**Vendor Management (NEW):**
```
┌─────────────────────────────────────────────────────────────────────────┐
│ Vendors                                                                 │
├─────────────────────────────────────────────────────────────────────────┤
│ [+ Add Vendor]                                                         │
│                                                                         │
│ ┌──────┬───────────────────┬──────────────┬──────────┬───────┬───────┐│
│ │ ID   │ Vendor Name       │ Contact      │ Parts    │ Avg   │Rating ││
│ │      │                   │              │ Supplied │Delivery│       ││
│ ├──────┼───────────────────┼──────────────┼──────────┼───────┼───────┤│
│ │ V-01 │ Bahrain Ind.Supply│ +973 1234567 │ 45 parts │ 3 days│ **** ││
│ │ V-02 │ Gulf Electrical   │ +973 7654321 │ 22 parts │ 5 days│ ***  ││
│ │ V-03 │ Al Jazeera HVAC   │ +973 3456789 │ 18 parts │ 2 days│ *****││
│ └──────┴───────────────────┴──────────────┴──────────┴───────┴───────┘│
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 7. Reports & Analytics (Enhanced)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Maintenance Reports & Analytics                             [Export PDF]│
├─────────────────────────────────────────────────────────────────────────┤
│ [Overview] [WO Analysis] [PM Compliance] [Cost] [Downtime] [AI]       │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ Date Range: [01/01/2026] to [08/03/2026]   [Apply]                    │
│                                                                         │
│ ┌──────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ WO Completion Trend          │ │ PM Compliance Rate               │ │
│ │ [ApexChart - Area]           │ │ [ApexChart - Gauge]              │ │
│ │                              │ │                                  │ │
│ │  Created: ----               │ │       ┌───────┐                 │ │
│ │  Completed: ----             │ │       │  92%  │                 │ │
│ │  On Time: ----               │ │       └───────┘                 │ │
│ │                              │ │  Target: 95%                    │ │
│ └──────────────────────────────┘ └──────────────────────────────────┘ │
│                                                                         │
│ ┌──────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ MTBF by Asset Category       │ │ MTTR by Technician               │ │
│ │ [ApexChart - Bar]            │ │ [ApexChart - Horizontal Bar]     │ │
│ │                              │ │                                  │ │
│ │  HVAC:     45 days           │ │  Ahmed:  2.5 hrs                │ │
│ │  Pumps:    30 days           │ │  Hassan: 3.1 hrs                │ │
│ │  Electric: 60 days           │ │  Ali:    4.2 hrs                │ │
│ │  Plumbing: 25 days           │ │  Team:   3.2 hrs avg            │ │
│ └──────────────────────────────┘ └──────────────────────────────────┘ │
│                                                                         │
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ Cost Analysis                                                      │ │
│ │ ┌──────────────┬───────────┬───────────┬───────────┬────────────┐ │ │
│ │ │ Category     │ Parts     │ Labor     │ External  │ Total      │ │ │
│ │ ├──────────────┼───────────┼───────────┼───────────┼────────────┤ │ │
│ │ │ HVAC         │ 2,400 BHD │ 1,200 BHD │ 500 BHD   │ 4,100 BHD  │ │ │
│ │ │ Plumbing     │ 800 BHD   │ 600 BHD   │ 0         │ 1,400 BHD  │ │ │
│ │ │ Electrical   │ 1,100 BHD │ 900 BHD   │ 200 BHD   │ 2,200 BHD  │ │ │
│ │ └──────────────┴───────────┴───────────┴───────────┴────────────┘ │ │
│ └────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 8. AI Command Center

```
┌─────────────────────────────────────────────────────────────────────────┐
│ AI Maintenance Assistant                                                │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌─────────────────────────────────────────────────────────────────────┐│
│ │ Chat with AI Assistant                                              ││
│ │                                                                     ││
│ │ AI: Hello! I'm your maintenance assistant. I can help you:         ││
│ │     - Create work orders from descriptions                          ││
│ │     - Analyze asset health and predict failures                    ││
│ │     - Optimize PM schedules                                        ││
│ │     - Find parts and check inventory                               ││
│ │     - Generate reports                                              ││
│ │                                                                     ││
│ │ You: The chiller on the roof is making a grinding noise            ││
│ │                                                                     ││
│ │ AI: Based on your description, I suggest:                          ││
│ │     Asset: Chiller #2 (Roof, Building A)                           ││
│ │     Problem: Likely bearing failure or compressor issue             ││
│ │     Priority: HIGH (grinding = potential imminent failure)          ││
│ │     Similar WOs: WO-1856 (same chiller, bearing, 6 hrs)           ││
│ │     Parts needed: BG-310 Bearing Kit (3 in stock)                  ││
│ │                                                                     ││
│ │     [Create Work Order]  [View Asset]  [View Similar WO]           ││
│ │                                                                     ││
│ │ [Type a message...                              ] [Send]            ││
│ └─────────────────────────────────────────────────────────────────────┘│
│                                                                         │
│ ┌──────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ AI Predictions               │ │ AI Recommendations               │ │
│ │                              │ │                                  │ │
│ │ Next 30 days:               │ │ 1. Increase HVAC PM frequency   │ │
│ │ - 3 predicted failures      │ │    (summer approaching)          │ │
│ │ - 12 PMs due                │ │ 2. Order MS-304 seal kits (low) │ │
│ │ - Est. cost: 2,400 BHD     │ │ 3. Renew Ahmed's electrical     │ │
│ │                              │ │    certification (expires 30d)  │ │
│ └──────────────────────────────┘ └──────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 9. Technician Certifications (NEW - from Fiix)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Technician Certifications                                              │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [+ Add Certification]  [Export]                                        │
│                                                                         │
│ ┌──────────────┬────────────────┬────────────┬──────────┬────────────┐│
│ │ Technician   │ Certification  │ Issue Date │ Expiry   │ Status     ││
│ ├──────────────┼────────────────┼────────────┼──────────┼────────────┤│
│ │ Ahmed Hassan │ Electrical Lic.│ 01/01/2025 │ 01/01/26 │ Expiring   ││
│ │ Ahmed Hassan │ HVAC Certified │ 15/06/2024 │ 15/06/26 │ Valid      ││
│ │ Hassan Ali   │ Fire Systems   │ 01/03/2025 │ 01/03/27 │ Valid      ││
│ │ Ali Mohamed  │ Welding Cert   │ 10/10/2023 │ 10/10/25 │ Expired    ││
│ └──────────────┴────────────────┴────────────┴──────────┴────────────┘│
│                                                                         │
│ AI: "Ahmed's Electrical License expires in 30 days. 3 open WOs        │
│    require electrical certification. Schedule renewal."                 │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 10. QR Code Management (NEW)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ QR Code Management                                                      │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [Generate All Missing] [Print Batch] [Download All]                    │
│                                                                         │
│ -- QR Code Actions --                                                   │
│ ┌───────────────────┐ ┌───────────────────┐ ┌───────────────────────┐ │
│ │ Asset QR          │ │ Request Portal    │ │ Location QR           │ │
│ │                   │ │                   │ │                       │ │
│ │ Scan -> View asset│ │ Scan -> Submit    │ │ Scan -> View all      │ │
│ │ details, history, │ │ maintenance       │ │ assets at this        │ │
│ │ create WO         │ │ request (no login)│ │ location              │ │
│ └───────────────────┘ └───────────────────┘ └───────────────────────┘ │
│                                                                         │
│ -- Print Layout Preview --                                              │
│ ┌───────────┐ ┌───────────┐ ┌───────────┐ ┌───────────┐             │
│ │ ┌───────┐ │ │ ┌───────┐ │ │ ┌───────┐ │ │ ┌───────┐ │             │
│ │ │ QR    │ │ │ │ QR    │ │ │ │ QR    │ │ │ │ QR    │ │             │
│ │ │ CODE  │ │ │ │ CODE  │ │ │ │ CODE  │ │ │ │ CODE  │ │             │
│ │ └───────┘ │ │ └───────┘ │ │ └───────┘ │ │ └───────┘ │             │
│ │Comp. #12  │ │ Gen #1    │ │ Pump #3   │ │ HVAC #2   │             │
│ │CMP-012    │ │ GEN-001   │ │ PMP-003   │ │ HVC-002   │             │
│ │Bldg A-F1  │ │ Bldg A-F2 │ │ Bldg A-F2 │ │ Bldg B-F1 │             │
│ └───────────┘ └───────────┘ └───────────┘ └───────────┘             │
│                                                                         │
│ Print Size: ( ) Small (2x2cm)  (*) Medium (4x4cm)  ( ) Large (6x6cm) │
│ Per Row: [4]   Include: [x] Name  [x] Code  [x] Location             │
│                                                                         │
│                           [Print Selected]  [Print All]                │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 11. Asset Location Management (Fiix-Style)

Based on Fiix screenshots analysis, the asset-location system uses a **hierarchical tree structure**:

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Location Management                                                     │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ [+ Add Location] [Import] [Export] [Print QR for Locations]            │
│                                                                         │
│ ┌──────────────────────────────────────────────────────────────────────┐│
│ │ Location Hierarchy (Fiix-Style Tree View)                           ││
│ │                                                                      ││
│ │ [-] Houston, TX (HO) .................. Locations And Facilities     ││
│ │   [-] Gas Processing Plant (GPP) ...... Locations And Facilities     ││
│ │     [+] Separation (SGNP-200) ......... Locations And Facilities     ││
│ │     [-] Compressor Station (CSGN-300) . Locations And Facilities     ││
│ │       [+] Natural Gas Compressor (C-300) .... Demo Equipment        ││
│ │           Natural Gas Compressor Turbine (T-305) Demo Equipment     ││
│ │           Natural Gas Safety Valve (SV-302) .... Equipment          ││
│ │           Natural Gas Block Valve (V-301) ...... Equipment          ││
│ │           Gas Heat Exchanger (E-304) ........... Equipment          ││
│ │           Outlet Gas Filter (F-303) ............ Equipment          ││
│ │           Natural Gas Compressor Engine (CE-306) Equipment          ││
│ │   [+] Sour Gas Sweetening (SGS-100) .. Locations And Facilities     ││
│ │   [+] Storage (SGN-500) .............. Locations And Facilities     ││
│ │   [+] LGN Processing (LGNP-400) ..... Locations And Facilities     ││
│ │   [+] Distribution (DGN-600) ......... Locations And Facilities     ││
│ │ [+] Toronto, ON (TO) ................. Locations And Facilities     ││
│ │ [+] Atlantic City, NJ (AC) ........... Locations And Facilities     ││
│ │ [+] Chicago, IL (A47) ................ Locations And Facilities     ││
│ │ [+] Cleveland, OH (A78) .............. Locations And Facilities     ││
│ │ [+] Madrid, ES (A14) ................. Locations And Facilities     ││
│ │ [+] Milwaukee, WI (A140) ............. Locations And Facilities     ││
│ └──────────────────────────────────────────────────────────────────────┘│
│                                                                         │
│ Key Fiix Concepts:                                                      │
│ - Locations AND Assets in same tree (unified hierarchy)                │
│ - Locations = "Locations And Facilities" category                      │
│ - Equipment nested UNDER location nodes                                │
│ - Each node has: Name, Code, Category, Last Price, Currency, Site      │
│ - Expand/collapse with [+]/[-] buttons                                 │
│ - Filter by Category dropdown at top                                   │
│ - Assets inherit location from parent node                             │
│ - Drag-drop to move assets between locations                           │
└─────────────────────────────────────────────────────────────────────────┘
```

**Fiix Key Insight from Screenshots:**
- Fiix treats Locations and Assets in a **single unified tree** - not separate entities
- Locations have category "Locations And Facilities"
- Equipment/Assets are children of Location nodes
- Each item has a unique Code (HO, GPP, SGNP-200, C-300, etc.)
- Tree supports multi-level nesting: Site > Plant > Section > Station > Equipment
- Top-level sites include geographic info (Houston TX, Toronto ON, etc.)

---

### 12. Downtime Tracking

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Downtime Tracking                                           [Export PDF]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ Date Range: [01/01/2026] to [08/03/2026]   [Apply]                    │
│                                                                         │
│ ┌──────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Top 5 Assets by Downtime     │ │ Downtime by Category             │ │
│ │ [ApexChart - Horizontal Bar] │ │ [ApexChart - Pie]                │ │
│ │                              │ │                                  │ │
│ │ Pump #3:    42 hrs           │ │  HVAC: 35%                      │ │
│ │ HVAC #1:    28 hrs           │ │  Pumps: 30%                     │ │
│ │ Gen #2:     22 hrs           │ │  Electrical: 20%                │ │
│ │ Boiler #1:  18 hrs           │ │  Plumbing: 15%                  │ │
│ │ Elevator #1: 12 hrs          │ │                                  │ │
│ └──────────────────────────────┘ └──────────────────────────────────┘ │
│                                                                         │
│ ┌────────────────────────────────────────────────────────────────────┐ │
│ │ Downtime Log                                                       │ │
│ │ ┌───────┬───────────┬────────────┬────────────┬────────┬────────┐ │ │
│ │ │ Asset │ Start     │ End        │ Duration   │ Reason │ WO     │ │ │
│ │ ├───────┼───────────┼────────────┼────────────┼────────┼────────┤ │ │
│ │ │Pump #3│ 05/03 8:00│ 05/03 16:00│ 8 hrs      │Overhaul│WO-2020 │ │ │
│ │ │HVAC #1│ 04/03 9:00│ 04/03 14:00│ 5 hrs      │Coil    │WO-2018 │ │ │
│ │ │Gen #2 │ 03/03 7:00│ 03/03 11:00│ 4 hrs      │Fuel    │WO-2017 │ │ │
│ │ └───────┴───────────┴────────────┴────────────┴────────┴────────┘ │ │
│ │                                                                    │ │
│ │ Summary: Total: 182 hrs | Avg MTBF: 38 days | Avg MTTR: 3.8 hrs  │ │
│ └────────────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

## Implementation Phases

| Phase | Pages | Duration | Priority |
|---|---|---|---|
| **Phase 1 - Core** | Assets + QR Codes + Location Tree + Work Orders + Dashboard | 4-5 weeks | High |
| **Phase 2 - PM** | Preventive Maintenance (Nested + Meter) + Calendar | 2-3 weeks | High |
| **Phase 3 - Requests** | Work Request Portal (Public QR) + Request Management | 1-2 weeks | High |
| **Phase 4 - Inventory** | Spare Parts + Barcodes + Purchase Orders + Vendors | 2-3 weeks | Medium |
| **Phase 5 - AI** | AI Health Score + Predictions + Smart Suggestions + Chat | 2-3 weeks | Medium |
| **Phase 6 - Advanced** | Certifications + Reports + Downtime Tracking + Kanban | 2-3 weeks | Low |

## Competitive Advantages over Limble & Fiix

| Advantage | Detail |
|---|---|
| **GRC Integration** | Tie maintenance to compliance, audits, incidents - neither has this |
| **Kanban Board** | Neither Limble nor Fiix offers Kanban for WOs |
| **AI Chat Assistant** | Neither has conversational AI for maintenance |
| **Multi-tenant** | Built into ABP framework - enterprise ready |
| **Arabic/RTL** | Full RTL support - both competitors are English-first |
| **No per-user pricing** | Can offer unlimited users per tenant |
