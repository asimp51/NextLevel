# CAFM Module Design - Computer-Aided Facility Management

## Integration with CMMS Module for NextLevel GRC

---

## Part 1: CAFM vs CMMS - Understanding the Difference

### Scope Comparison

| Aspect | CMMS (Already Planned) | CAFM (New Module) |
|--------|----------------------|-------------------|
| **Primary Focus** | Maintenance operations | Facility lifecycle management |
| **Users** | Technicians, maintenance managers | Facility managers, property teams, executives |
| **Core Question** | "Is the equipment running?" | "Is the building utilized effectively?" |
| **Assets** | Equipment, machines, parts | Buildings, floors, spaces, rooms |
| **Time Horizon** | Short-term (work orders, PMs) | Long-term (leases, space planning, energy) |
| **Data Types** | Work orders, parts, downtime | Occupancy, energy, leases, costs |
| **KPIs** | MTBF, MTTR, PM compliance | Cost/sqft, utilization %, energy/sqft |

### How They Work Together

```
┌───────────────────────────────────────────────────────────────────┐
│                    INTEGRATED FACILITY PLATFORM                    │
├─────────────────────────────┬─────────────────────────────────────┤
│         CAFM Module         │           CMMS Module               │
│                             │                                     │
│  Space Management      ────►│──► Work Orders (for space issues)   │
│  Energy Management     ────►│──► PM Schedules (energy equipment)  │
│  Lease Management           │                                     │
│  Visitor Management         │    Asset Management ◄────           │
│  Move Management            │    Inventory ◄────                  │
│  Sustainability/ESG         │    Vendor Management ◄────          │
│  Occupancy Tracking         │    Technician Certifications        │
│  Contract Management        │    QR Code Management               │
│                             │                                     │
├─────────────────────────────┴─────────────────────────────────────┤
│                    SHARED ENTITY LAYER                             │
│  Locations │ Equipment │ Vendors │ AssetTypes │ OrganizationUnits  │
└───────────────────────────────────────────────────────────────────┘
```

---

## Part 2: Facilio-Inspired Feature Analysis

### Facilio Core Modules Mapped to Our Plan

| Facilio Feature | Our CAFM Module | Shared With |
|----------------|-----------------|-------------|
| Connected CMMS | ✅ Separate CMMS module | CMMS |
| Space Management | ✅ Space/Zone tracking | - |
| Property Management | ✅ Lease & Contract mgmt | - |
| Energy Management | ✅ Meter reading & analytics | - |
| Sustainability | ✅ ESG tracking & reporting | HSE Module |
| Visitor Management | ✅ Guest entry & badges | - |
| Vendor Management | ✅ Already in CMMS shared layer | CMMS, BCM |
| Asset Management | ✅ Shared with CMMS | CMMS, Calibration |
| IoT/BMS Integration | ✅ Sensor data & alerts | CMMS (predictive) |
| Fault Detection | ✅ Rule-based anomaly detection | CMMS |
| Portfolio Dashboard | ✅ Multi-building overview | - |
| Occupancy Analytics | ✅ Real-time & historical | - |
| Move Management | ✅ Team/dept relocations | - |
| Cleaning/Janitorial | ✅ Soft services scheduling | - |

### What Facilio Does That We Should Adopt

1. **Unified Building Hierarchy** - Site → Building → Floor → Zone → Space
2. **Real-time IoT Dashboard** - Sensor data, energy meters, occupancy sensors
3. **Automated Fault Detection** - Rules engine triggers work orders from anomalies
4. **Portfolio-Level Analytics** - Compare buildings, benchmark performance
5. **Tenant/Occupant Portal** - Self-service requests, bookings, visitor registration
6. **Sustainability Reporting** - Carbon footprint, energy benchmarks, ESG compliance

---

## Part 3: CAFM Module - 10 Visual Screen Designs

### 1. CAFM Portfolio Dashboard

```
┌─────────────────────────────────────────────────────────────────────────┐
│ CAFM Dashboard                                    [Portfolio ▼] [Export]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Buildings │ │Total Area│ │Occupancy │ │Energy    │ │Active Leases │  │
│ │   12     │ │ 85,000   │ │  72%     │ │ 1.2M kWh│ │    34        │  │
│ │          │ │  sq.m    │ │  ▲ 5%    │ │  ▼ 8%   │ │  3 expiring  │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Building Performance           │ │ Energy Consumption [ApexChart]   │ │
│ │ [ApexChart - Radar/Spider]     │ │                                  │ │
│ │                                │ │  kWh ▲                           │ │
│ │      Energy                    │ │      │  ╱╲    ╱╲                │ │
│ │       ╱╲                       │ │      │ ╱  ╲  ╱  ╲   Target     │ │
│ │  Safety──Maint                 │ │      │╱    ╲╱    ╲──── ───     │ │
│ │       ╲╱                       │ │      └──────────────────►Month  │ │
│ │    Space                       │ │  ☐ Building A  ☐ Building B     │ │
│ │                                │ │  ☐ Building C  ☐ Portfolio Avg  │ │
│ └────────────────────────────────┘ └──────────────────────────────────┘ │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Space Utilization Map          │ │ Alerts & Notifications           │ │
│ │                                │ │                                  │ │
│ │ ┌─────────────────────────┐   │ │ ⚡ High energy spike - Bldg A    │ │
│ │ │ HQ Building - Floor 3   │   │ │    10:30 AM  [View] [Create WO] │ │
│ │ │ ┌────┐┌────┐┌─────────┐│   │ │                                  │ │
│ │ │ │ R1 ││ R2 ││   R3    ││   │ │ 🔑 Lease expiring - Suite 401   │ │
│ │ │ │ 8/10││ 0  ││  12/20  ││   │ │    30 days  [View Lease]        │ │
│ │ │ │🟢  ││🔴  ││ 🟡     ││   │ │                                  │ │
│ │ │ └────┘└────┘└─────────┘│   │ │ 🌡 HVAC anomaly - Zone 2B       │ │
│ │ │ ┌──────────┐┌─────────┐│   │ │    Temp +5°C  [View] [Create WO]│ │
│ │ │ │   R4     ││   R5    ││   │ │                                  │ │
│ │ │ │  4/15    ││  BOOKED ││   │ │ 👤 Visitor arriving - 2:00 PM   │ │
│ │ │ │ 🟢      ││ 🔵     ││   │ │    Ahmed K.  [Approve] [Reject] │ │
│ │ │ └──────────┘└─────────┘│   │ │                                  │ │
│ │ └─────────────────────────┘   │ │ 📊 Monthly ESG report ready      │ │
│ │ 🟢 Available  🔴 Empty        │ │    [Download PDF]                │ │
│ │ 🟡 Partial    🔵 Booked       │ └──────────────────────────────────┘ │
│ └────────────────────────────────┘                                      │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Building Portfolio Overview                                       │   │
│ ├──────────┬──────────┬───────┬──────────┬────────┬────────┬───────┤   │
│ │ Building │ Area(m²) │Floors │Occupancy │Energy  │Open WOs│Status │   │
│ ├──────────┼──────────┼───────┼──────────┼────────┼────────┼───────┤   │
│ │ HQ Tower │ 15,000   │ 12    │ 85%      │ 245kWh │  3     │ 🟢   │   │
│ │ Plant A  │ 25,000   │  3    │ 92%      │ 580kWh │  7     │ 🟡   │   │
│ │ Warehouse│  8,000   │  1    │ 45%      │  89kWh │  1     │ 🟢   │   │
│ │ Branch-N │  3,500   │  5    │ 78%      │ 120kWh │  0     │ 🟢   │   │
│ └──────────┴──────────┴───────┴──────────┴────────┴────────┴───────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 2. Building & Space Management

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Space Management                          [+ Add Space] [Import Floor] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ Building: [HQ Tower ▼]    Floor: [Floor 3 ▼]    View: [Map|List|Tree]  │
│                                                                         │
│ ┌─────────────────────────────┐ ┌─────────────────────────────────────┐ │
│ │ Building Hierarchy (Tree)   │ │ Floor Plan / Space Details          │ │
│ │                             │ │                                     │ │
│ │ 📍 HQ Tower                │ │ ┌─────────────────────────────────┐ │ │
│ │  ├── 🏢 Floor 1            │ │ │     Floor 3 - Interactive Map   │ │ │
│ │  │   ├── 🚪 Reception      │ │ │                                 │ │ │
│ │  │   ├── 🚪 Lobby          │ │ │  ┌────────┐ ┌────────┐ ┌─────┐│ │ │
│ │  │   └── 🚪 Security       │ │ │  │Conf    │ │Open    │ │Exec ││ │ │
│ │  ├── 🏢 Floor 2            │ │ │  │Room A  │ │Office  │ │Suite││ │ │
│ │  │   ├── 🚪 Open Office    │ │ │  │Cap: 20 │ │Cap: 50 │ │Cap:4││ │ │
│ │  │   ├── 🚪 Meeting Rm 1   │ │ │  │Occ: 12 │ │Occ: 38 │ │Occ:2││ │ │
│ │  │   └── 🚪 Meeting Rm 2   │ │ │  │🟡 60%  │ │🟢 76%  │ │🟡50%││ │ │
│ │  ├── 🏢 Floor 3 ◄──────────│ │ │  └────────┘ └────────┘ └─────┘│ │ │
│ │  │   ├── 🚪 Conf Room A    │ │ │  ┌───────────────┐ ┌─────────┐│ │ │
│ │  │   ├── 🚪 Open Office    │ │ │  │   Kitchen     │ │ Server  ││ │ │
│ │  │   ├── 🚪 Exec Suite     │ │ │  │   Area        │ │ Room    ││ │ │
│ │  │   ├── 🚪 Kitchen        │ │ │  │   Cap: 30     │ │ Cap: 2  ││ │ │
│ │  │   └── 🚪 Server Room    │ │ │  │   🟢          │ │ 🔴 Restr││ │ │
│ │  └── 🏢 Floor 4            │ │ │  └───────────────┘ └─────────┘│ │ │
│ │      ├── 🚪 ...            │ │ └─────────────────────────────────┘ │ │
│ │      └── 🚪 ...            │ │                                     │ │
│ │                             │ │ ─── Space Details ──────────────── │ │
│ │ 📍 Plant A                 │ │ Name: Conference Room A             │ │
│ │  ├── 🏢 Ground Floor       │ │ Code: HQ-F3-CRA                    │ │
│ │  │   ├── ⚙ Production      │ │ Type: Meeting Room                 │ │
│ │  │   └── ⚙ Assembly        │ │ Area: 45 m²                        │ │
│ │  └── 🏢 Mezzanine          │ │ Capacity: 20 persons               │ │
│ │      └── 🚪 Supervisor     │ │ Current Occupancy: 12 (60%)        │ │
│ │                             │ │ Department: IT                      │ │
│ │ 📍 Warehouse               │ │ Amenities: Projector, Whiteboard   │ │
│ │  └── 🏢 Main Hall          │ │ Assets: 3 (AC unit, projector, TV) │ │
│ │      ├── ⚙ Zone A          │ │ Status: Active                     │ │
│ │      ├── ⚙ Zone B          │ │ Last Inspection: 2026-02-15        │ │
│ │      └── ⚙ Zone C          │ │                                     │ │
│ └─────────────────────────────┘ │ [Edit] [Book] [Create WO] [QR]    │ │
│                                 └─────────────────────────────────────┘ │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Space Utilization Summary                                 [Export]│   │
│ ├──────────────┬──────┬──────────┬───────────┬─────────┬───────────┤   │
│ │ Space        │ Type │ Area(m²) │ Capacity  │ Avg Occ │ Cost/m²   │   │
│ ├──────────────┼──────┼──────────┼───────────┼─────────┼───────────┤   │
│ │ Conf Room A  │ Meet │   45     │   20      │  60%    │  BHD 15   │   │
│ │ Open Office  │ Work │  200     │   50      │  76%    │  BHD 12   │   │
│ │ Exec Suite   │ Exec │   30     │    4      │  50%    │  BHD 25   │   │
│ │ Kitchen      │ Comm │   60     │   30      │  40%    │  BHD 8    │   │
│ │ Server Room  │ Tech │   25     │    2      │  N/A    │  BHD 35   │   │
│ └──────────────┴──────┴──────────┴───────────┴─────────┴───────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 3. Lease & Contract Management

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Lease Management                               [+ New Lease] [Export]  │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Active    │ │Expiring  │ │Monthly   │ │Annual    │ │Vacant Spaces │  │
│ │Leases    │ │< 90 days │ │Revenue   │ │Budget    │ │              │  │
│ │  34      │ │   3  ⚠   │ │BHD 45K  │ │BHD 540K │ │    8         │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ Tab: [Active Leases] [Expiring Soon] [Contracts] [Payment Schedule]    │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Search: [________________] Building: [All ▼] Status: [Active ▼]  │   │
│ ├──────────┬──────────┬───────────┬────────┬──────────┬────────────┤   │
│ │ Lease #  │ Tenant   │ Space     │ Start  │ End      │ Rent/Month │   │
│ ├──────────┼──────────┼───────────┼────────┼──────────┼────────────┤   │
│ │ L-001    │ ABC Corp │ HQ-Suite  │ Jan 25 │ Dec 27   │ BHD 3,500  │   │
│ │          │          │ 401-403   │        │          │            │   │
│ │ L-002    │ XYZ Ltd  │ HQ-Floor5 │ Mar 25 │ Feb 26 ⚠│ BHD 8,200  │   │
│ │          │          │           │        │ 30 days! │            │   │
│ │ L-003    │ MNO Inc  │ Plant-A   │ Jun 24 │ May 29   │ BHD 12,000 │   │
│ │          │          │ Zone B    │        │          │            │   │
│ │ L-004    │ PQR LLC  │ Branch-N  │ Sep 25 │ Aug 26 ⚠│ BHD 2,800  │   │
│ │          │          │ Floor 2   │        │ 60 days! │            │   │
│ └──────────┴──────────┴───────────┴────────┴──────────┴────────────┘   │
│                                                                         │
│ ─── Lease Detail (Click to Expand) ──────────────────────────────────  │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Lease L-001 Details            │ │ Payment History [ApexChart]      │ │
│ │                                │ │                                  │ │
│ │ Tenant: ABC Corporation        │ │  BHD ▲                          │ │
│ │ Contact: Mohammed Ali          │ │ 4000│ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■     │ │
│ │ Phone: +973 1234 5678          │ │ 3000│                            │ │
│ │ Email: m.ali@abc.com           │ │ 2000│                            │ │
│ │                                │ │ 1000│                            │ │
│ │ Space: Suite 401-403 (Floor 4) │ │     └──────────────────►Month   │ │
│ │ Area: 250 m²                   │ │  ☐ Paid  ☐ Pending              │ │
│ │ Rent: BHD 3,500/month          │ └──────────────────────────────────┘ │
│ │ Escalation: 3% annual          │                                      │
│ │ Deposit: BHD 10,500            │ ┌──────────────────────────────────┐ │
│ │ Start: Jan 1, 2025             │ │ Documents                        │ │
│ │ End: Dec 31, 2027              │ │ 📄 Signed Lease Agreement.pdf   │ │
│ │ Auto-Renew: Yes                │ │ 📄 Insurance Certificate.pdf    │ │
│ │ Notice Period: 90 days         │ │ 📄 Floor Plan - Suite 401.dwg   │ │
│ │                                │ │ [+ Upload Document]              │ │
│ │ [Edit] [Renew] [Terminate]     │ └──────────────────────────────────┘ │
│ └────────────────────────────────┘                                      │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 4. Energy Management & Sustainability

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Energy Management                      [Building: HQ ▼] [Date Range ▼]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Total kWh │ │Cost This │ │vs Target │ │Carbon    │ │Energy Rating │  │
│ │ 245,000  │ │Month     │ │          │ │Footprint │ │              │  │
│ │ ▼ 8%     │ │BHD 18.5K │ │ -12% ✅  │ │ 125 tCO₂│ │    A+ ⭐    │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ Tab: [Consumption] [Cost Analysis] [Meters] [Anomalies] [ESG Report]  │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Energy Consumption Trend       │ │ Consumption by Category          │ │
│ │ [ApexChart - Area]             │ │ [ApexChart - Donut]              │ │
│ │                                │ │                                  │ │
│ │ kWh ▲                          │ │      ┌──────────┐               │ │
│ │     │  ╱╲                      │ │   ╱──┤  HVAC    ├──╲            │ │
│ │     │ ╱  ╲  Actual             │ │  │   │  45%     │   │           │ │
│ │     │╱    ╲╱╲  ╱╲              │ │  │   └──────────┘   │           │ │
│ │     │        ╲╱  ╲             │ │  │ Lighting 22%     │           │ │
│ │     │ ──── Target ────         │ │  │ Equipment 18%    │           │ │
│ │     └──────────────────►       │ │  │ Other 15%        │           │ │
│ │  Jan Feb Mar Apr May Jun       │ │  ╲───────────────╱              │ │
│ └────────────────────────────────┘ └──────────────────────────────────┘ │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Meter Readings                                    [+ Add Reading]│   │
│ ├──────────┬──────────┬────────┬────────────┬────────┬─────────────┤   │
│ │ Meter ID │ Type     │ Zone   │ Last Read  │ Value  │ Trend       │   │
│ ├──────────┼──────────┼────────┼────────────┼────────┼─────────────┤   │
│ │ EM-001   │ Electric │ Main   │ Today 8am  │ 45,230 │ ▼ -3%      │   │
│ │ EM-002   │ Electric │ HVAC   │ Today 8am  │ 22,100 │ ▲ +5% ⚠   │   │
│ │ WM-001   │ Water    │ Main   │ Today 8am  │  3,450 │ ── 0%      │   │
│ │ GM-001   │ Gas      │ Boiler │ Today 8am  │  1,200 │ ▼ -2%      │   │
│ │ VM-001   │ Virtual  │ Floor3 │ Calculated │ 12,500 │ ▲ +1%      │   │
│ └──────────┴──────────┴────────┴────────────┴────────┴─────────────┘   │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Anomaly Detection & Alerts                                        │   │
│ ├──────────────────────────────────────────────────────────────────┤   │
│ │ ⚠ HVAC Zone 2B - 15% above baseline (3 consecutive days)        │   │
│ │   Probable cause: Faulty thermostat    [Create WO] [Dismiss]     │   │
│ │                                                                   │   │
│ │ ⚠ Lighting Floor 5 - Usage during non-office hours detected     │   │
│ │   After-hours: 23% of daytime usage   [Investigate] [Schedule]   │   │
│ └───────────────────────────────────────────────────────────────────┘   │
│                                                                         │
│ ─── ESG / Sustainability Summary ──────────────────────────────────    │
│ ┌──────────────┬──────────────┬──────────────┬──────────────────────┐   │
│ │ Carbon (tCO₂)│ Water (m³)   │ Waste (tons) │ Renewable %         │   │
│ │ 125 ▼ -10%   │ 3,450 ▼ -5%  │ 12 ▼ -15%    │ 35% ▲ +8%          │   │
│ │ Target: 130  │ Target: 3600 │ Target: 15   │ Target: 40%         │   │
│ └──────────────┴──────────────┴──────────────┴──────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 5. Visitor Management

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Visitor Management                     [+ Register Visitor] [Settings] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Today's   │ │Currently │ │Pre-      │ │Awaiting  │ │VIP Expected  │  │
│ │Visitors  │ │On-Site   │ │Registered│ │Approval  │ │              │  │
│ │   28     │ │   12     │ │   15     │ │    3     │ │    2         │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ Tab: [Today] [Pre-Registration] [Visitor Log] [Blacklist] [Analytics]  │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Today's Visitor Schedule                                          │   │
│ ├──────────┬───────────┬──────────┬─────────┬──────────┬───────────┤   │
│ │ Time     │ Visitor   │ Company  │ Host    │ Purpose  │ Status    │   │
│ ├──────────┼───────────┼──────────┼─────────┼──────────┼───────────┤   │
│ │ 09:00 AM │ Ahmed K.  │ ABC Ltd  │ Fatima  │ Meeting  │ ✅ In     │   │
│ │ 09:30 AM │ Sara M.   │ XYZ Corp │ Ali     │ Interview│ ✅ In     │   │
│ │ 10:00 AM │ John D.   │ MNO Inc  │ Hassan  │ Delivery │ ⏳ Expected│  │
│ │ 11:00 AM │ Maria L.  │ -        │ CEO     │ VIP Visit│ ⏳ Expected│  │
│ │ 02:00 PM │ Group (5) │ PQR LLC  │ Khalid  │ Tour     │ 📋 Pre-Reg│  │
│ │ 03:30 PM │ Blocked   │ DEF Co   │ -       │ -        │ 🚫 Denied │  │
│ └──────────┴───────────┴──────────┴─────────┴──────────┴───────────┘   │
│                                                                         │
│ ─── Visitor Check-In Form ──────────────────────────────────────────   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Visitor Information            │ │ Badge Preview                    │ │
│ │                                │ │                                  │ │
│ │ Name: [________________]      │ │  ┌──────────────────────┐       │ │
│ │ Company: [______________]     │ │  │  VISITOR BADGE        │       │ │
│ │ Email: [________________]     │ │  │                       │       │ │
│ │ Phone: [________________]     │ │  │  Ahmed Khalil         │       │ │
│ │ ID Type: [National ID ▼]     │ │  │  ABC Ltd              │       │ │
│ │ ID #: [_________________]     │ │  │  Host: Fatima A.      │       │ │
│ │ Photo: [📸 Capture]          │ │  │  Floor 3, Room 301    │       │ │
│ │                                │ │  │  Date: 2026-03-08     │       │ │
│ │ Host: [Fatima Al-Ahmad ▼]    │ │  │  Valid: 09:00-17:00   │       │ │
│ │ Building: [HQ Tower ▼]       │ │  │  [QR CODE]            │       │ │
│ │ Purpose: [Meeting ▼]          │ │  └──────────────────────┘       │ │
│ │ Expected Duration: [2 hrs ▼]  │ │                                  │ │
│ │ Parking: ☐ Required           │ │  [🖨 Print Badge]               │ │
│ │ NDA: ☐ Required               │ │                                  │ │
│ │                                │ │  Notifications:                  │ │
│ │ [Check In] [Pre-Register]     │ │  ☑ Email host on arrival        │ │
│ │                                │ │  ☑ SMS visitor with directions  │ │
│ └────────────────────────────────┘ └──────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 6. Move Management

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Move Management                            [+ New Move Request] [View] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Pending   │ │In-       │ │Completed │ │People    │ │Est. Cost     │  │
│ │Moves     │ │Progress  │ │This Month│ │Affected  │ │              │  │
│ │   5      │ │   2      │ │   8      │ │   47     │ │ BHD 3,200    │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ Tab: [Active Moves] [Completed] [Calendar] [Impact Analysis]           │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Active Move Requests                                              │   │
│ ├─────────┬────────────┬──────────────┬──────────────┬──────┬──────┤   │
│ │ Move #  │ Department │ From         │ To           │ Date │Status│   │
│ ├─────────┼────────────┼──────────────┼──────────────┼──────┼──────┤   │
│ │ MV-001  │ IT Dept    │ HQ Floor 3   │ HQ Floor 5   │ Mar15│ 🟡  │   │
│ │         │ (12 people)│ Open Office  │ Open Office  │      │Aprvd│   │
│ ├─────────┼────────────┼──────────────┼──────────────┼──────┼──────┤   │
│ │ MV-002  │ HR Dept    │ Branch-N Fl2 │ HQ Floor 2   │ Mar20│ 🔵  │   │
│ │         │ (8 people) │              │ Suite 201    │      │InPrg│   │
│ ├─────────┼────────────┼──────────────┼──────────────┼──────┼──────┤   │
│ │ MV-003  │ Finance    │ HQ Floor 4   │ HQ Floor 4   │ Mar25│ ⏳  │   │
│ │         │ (5 people) │ Room 401     │ Room 410     │      │Pndng│   │
│ └─────────┴────────────┴──────────────┴──────────────┴──────┴──────┘   │
│                                                                         │
│ ─── Move Detail: MV-001 ────────────────────────────────────────────   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Move Checklist                 │ │ Before / After Layout            │ │
│ │                                │ │                                  │ │
│ │ ☑ Space availability confirmed │ │  BEFORE (Floor 3)   AFTER (Fl5) │ │
│ │ ☑ IT infrastructure ready      │ │  ┌──────────┐     ┌──────────┐ │ │
│ │ ☑ Network ports configured     │ │  │ IT Dept  │ ──► │ IT Dept  │ │ │
│ │ ☐ Furniture moved              │ │  │ 12 desks │     │ 15 desks │ │ │
│ │ ☐ Equipment relocated          │ │  │ 2 mtg rm │     │ 3 mtg rm │ │ │
│ │ ☐ Phone lines transferred      │ │  └──────────┘     └──────────┘ │ │
│ │ ☐ Access cards updated         │ │                                  │ │
│ │ ☐ Signage updated              │ │  Capacity: 12 → 15 (+25%)      │ │
│ │ ☐ Post-move verification       │ │  Area: 200m² → 280m² (+40%)    │ │
│ │                                │ │  Cost: BHD 1,200 estimated      │ │
│ │ Progress: ████████░░ 40%       │ │                                  │ │
│ │                                │ │  Related Work Orders:            │ │
│ │ Assigned: Facilities Team      │ │  WO-234: Install network ports  │ │
│ │ Est. Duration: 2 days          │ │  WO-235: Move furniture          │ │
│ │                                │ │  WO-236: Update access system    │ │
│ │ [Update] [Create WO] [Cancel]  │ └──────────────────────────────────┘ │
│ └────────────────────────────────┘                                      │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 7. Soft Services Management (Cleaning, Security, Janitorial)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Soft Services                              [+ New Schedule] [Reports]  │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ Tab: [Cleaning] [Security] [Landscaping] [Pest Control] [All Services] │
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Scheduled │ │Completed │ │Overdue   │ │Vendors   │ │Satisfaction  │  │
│ │Today     │ │Today     │ │          │ │Active    │ │Score         │  │
│ │  24      │ │  18      │ │   2  ⚠   │ │   6      │ │  4.2/5 ⭐   │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Today's Schedule               │ │ Weekly Calendar View             │ │
│ │                                │ │                                  │ │
│ │ ┌─────────────────────────┐   │ │ Mon  Tue  Wed  Thu  Fri  Sat    │ │
│ │ │ 06:00 - Cleaning Team A │   │ │ ┌───┬───┬───┬───┬───┬───┐     │ │
│ │ │ HQ: Floors 1-4          │   │ │ │ C │ C │ C │ C │ C │ D │     │ │
│ │ │ Status: ✅ Done          │   │ │ │ S │ S │ S │ S │ S │ S │     │ │
│ │ └─────────────────────────┘   │ │ │   │ P │   │ P │   │ L │     │ │
│ │ ┌─────────────────────────┐   │ │ └───┴───┴───┴───┴───┴───┘     │ │
│ │ │ 08:00 - Security Patrol │   │ │ C=Cleaning S=Security          │ │
│ │ │ All Buildings            │   │ │ P=Pest     L=Landscaping       │ │
│ │ │ Status: 🔵 In Progress  │   │ │ D=Deep Clean                   │ │
│ │ └─────────────────────────┘   │ └──────────────────────────────────┘ │
│ │ ┌─────────────────────────┐   │                                      │
│ │ │ 10:00 - Pest Control    │   │ ┌──────────────────────────────────┐ │
│ │ │ Warehouse               │   │ │ Service Quality [ApexChart]      │ │
│ │ │ Status: ⏳ Pending       │   │ │                                  │ │
│ │ └─────────────────────────┘   │ │ Score ▲                          │ │
│ │ ┌─────────────────────────┐   │ │  5.0 │         ★               │ │
│ │ │ 14:00 - Landscaping     │   │ │  4.0 │ ★  ★  ★  ★             │ │
│ │ │ HQ Garden & Parking     │   │ │  3.0 │                          │ │
│ │ │ Status: ⏳ Pending       │   │ │      └─────────────────►Month  │ │
│ │ └─────────────────────────┘   │ │  ☐ Cleaning ☐ Security          │ │
│ │                                │ └──────────────────────────────────┘ │
│ └────────────────────────────────┘                                      │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Vendor Performance                                                │   │
│ ├──────────────┬──────────┬──────────┬─────────┬───────────────────┤   │
│ │ Vendor       │ Service  │ Contract │ Rating  │ SLA Compliance    │   │
│ ├──────────────┼──────────┼──────────┼─────────┼───────────────────┤   │
│ │ CleanCo      │ Cleaning │ C-001    │ ⭐ 4.5  │ 98% ✅            │   │
│ │ SecureGuard  │ Security │ C-002    │ ⭐ 4.2  │ 95% ✅            │   │
│ │ GreenScape   │ Landscape│ C-003    │ ⭐ 3.8  │ 88% 🟡            │   │
│ │ PestAway     │ Pest Ctrl│ C-004    │ ⭐ 4.0  │ 92% ✅            │   │
│ └──────────────┴──────────┴──────────┴─────────┴───────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 8. Room & Resource Booking

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Room Booking                               [+ Book Room] [My Bookings] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ Date: [March 8, 2026 📅]  Building: [HQ Tower ▼]  Floor: [All ▼]      │
│ Capacity: [Any ▼]  Amenities: ☐ Projector ☐ Video ☐ Whiteboard        │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Room Availability Timeline                                        │   │
│ │                                                                   │   │
│ │ Room            08  09  10  11  12  13  14  15  16  17            │   │
│ │ ────────────────────────────────────────────────────────          │   │
│ │ Board Room      ░░░ ███ ███ ░░░ ░░░ ░░░ ███ ███ ░░░ ░░░         │   │
│ │ (F4, Cap:20)        Marketing     ↑     Executive                │   │
│ │                     Meeting       │     Review                   │   │
│ │                                   │                               │   │
│ │ Conf Room A     ░░░ ░░░ ███ ███ ███ ░░░ ░░░ ░░░ ███ ░░░         │   │
│ │ (F3, Cap:12)            IT Sprint Planning       Training        │   │
│ │                                                                   │   │
│ │ Conf Room B     ███ ███ ░░░ ░░░ ░░░ ███ ███ ░░░ ░░░ ░░░         │   │
│ │ (F3, Cap:8)     HR Interviews         Client Demo                │   │
│ │                                                                   │   │
│ │ Huddle 1        ░░░ ░░░ ░░░ ███ ░░░ ░░░ ░░░ ███ ░░░ ░░░         │   │
│ │ (F2, Cap:4)                 Standup           1:1                │   │
│ │                                                                   │   │
│ │ Training Room   ███ ███ ███ ███ ███ ░░░ ░░░ ░░░ ░░░ ░░░         │   │
│ │ (F1, Cap:40)    Safety Training (Full Day AM)                     │   │
│ │                                                                   │   │
│ │ ███ = Booked    ░░░ = Available    Click empty slot to book      │   │
│ └───────────────────────────────────────────────────────────────────┘   │
│                                                                         │
│ ─── Quick Book ─────────────────────────────────────────────────────   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Booking Form                   │ │ Room Details: Conf Room A        │ │
│ │                                │ │                                  │ │
│ │ Room: [Conf Room A ▼]         │ │ 📍 HQ Tower, Floor 3            │ │
│ │ Date: [2026-03-08 📅]         │ │ 👥 Capacity: 12                 │ │
│ │ Start: [14:00 ▼]              │ │ 📐 Area: 45 m²                 │ │
│ │ End:   [15:00 ▼]              │ │                                  │ │
│ │ Title: [________________]      │ │ Amenities:                       │ │
│ │ Attendees: [Multi-select ▼]   │ │ ✅ Projector + Screen           │ │
│ │ Recurring: ☐ Weekly ☐ Monthly │ │ ✅ Video Conferencing           │ │
│ │ Catering: ☐ Required           │ │ ✅ Whiteboard                   │ │
│ │ Notes: [________________]      │ │ ✅ WiFi                         │ │
│ │                                │ │ ❌ Phone Conferencing           │ │
│ │ [Book Now] [Check Availability]│ │                                  │ │
│ └────────────────────────────────┘ └──────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 9. IoT / BMS Integration Dashboard

```
┌─────────────────────────────────────────────────────────────────────────┐
│ IoT & Building Management System              [Building: HQ ▼] [Live] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Sensors   │ │Active    │ │Anomalies │ │Auto WOs  │ │Data Points   │  │
│ │Online    │ │Alerts    │ │Detected  │ │Created   │ │Today         │  │
│ │ 156/160  │ │   4  ⚠   │ │   2      │ │   1      │ │ 45,230       │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ Tab: [Live Dashboard] [Sensors] [Rules Engine] [Data History] [Config] │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Real-Time Building Overview - HQ Tower                            │   │
│ │                                                                   │   │
│ │  Floor 4  🌡 23°C  💧 45%  🔌 12kW  👥 28   [Comfort ✅]       │   │
│ │  ├── Zone A: 🌡 22.5°C 💧 44% 🔌 5.2kW 👥 15                   │   │
│ │  └── Zone B: 🌡 23.5°C 💧 46% 🔌 6.8kW 👥 13                   │   │
│ │                                                                   │   │
│ │  Floor 3  🌡 24°C  💧 48%  🔌 15kW  👥 42   [Comfort 🟡]       │   │
│ │  ├── Zone A: 🌡 24.2°C 💧 50% 🔌 8.1kW 👥 25  ⚠ Humid         │   │
│ │  └── Zone B: 🌡 23.8°C 💧 46% 🔌 6.9kW 👥 17                   │   │
│ │                                                                   │   │
│ │  Floor 2  🌡 22°C  💧 42%  🔌 10kW  👥 35   [Comfort ✅]       │   │
│ │  Floor 1  🌡 25°C  💧 52%  🔌  8kW  👥 20   [Comfort 🟡]       │   │
│ └───────────────────────────────────────────────────────────────────┘   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Sensor Trend [ApexChart]       │ │ Fault Detection Rules            │ │
│ │                                │ │                                  │ │
│ │ °C ▲                           │ │ Rule 1: IF temp > 26°C for      │ │
│ │ 26 │     ╱╲                    │ │   > 30 min THEN Alert + WO      │ │
│ │ 24 │────╱──╲────── Target      │ │   Status: Active  Triggered: 2x │ │
│ │ 22 │  ╱    ╲                   │ │                                  │ │
│ │ 20 │╱      ╲╱                  │ │ Rule 2: IF humidity > 55%       │ │
│ │    └──────────────►Time        │ │   THEN Alert FM team            │ │
│ │ ☐ Zone A  ☐ Zone B  ☐ Target  │ │   Status: Active  Triggered: 1x │ │
│ │                                │ │                                  │ │
│ │ [Temperature ▼] [Last 24h ▼]  │ │ Rule 3: IF energy > 120% base  │ │
│ └────────────────────────────────┘ │   for > 2hrs THEN Alert + WO   │ │
│                                    │   Status: Active  Triggered: 0x │ │
│ ┌────────────────────────────────┐ │                                  │ │
│ │ Active Alerts                  │ │ [+ New Rule] [Edit Rules]        │ │
│ │                                │ └──────────────────────────────────┘ │
│ │ 🔴 Sensor T-F3-A01 offline    │                                      │
│ │    Floor 3, Zone A - 2hrs ago  │ ┌──────────────────────────────────┐ │
│ │    [Acknowledge] [Create WO]   │ │ Sensor Inventory                 │ │
│ │                                │ │ Temperature: 40 │ Humidity: 40   │ │
│ │ 🟡 Temp threshold F3-ZA       │ │ Energy: 20      │ Occupancy: 30  │ │
│ │    24.2°C > 24°C warning       │ │ Water: 10       │ Air Quality: 8 │ │
│ │    [View Trend] [Adjust]       │ │ Gas: 8          │ Light: 4       │ │
│ │                                │ │                                  │ │
│ │ 🟡 Humidity F1 above normal    │ │ Online: 156/160 (97.5%)         │ │
│ │    52% > 50% threshold         │ │ [Manage Sensors]                 │ │
│ │    [View] [Dismiss]            │ └──────────────────────────────────┘ │
│ └────────────────────────────────┘                                      │
└─────────────────────────────────────────────────────────────────────────┘
```

---

### 10. Facility Contracts & SLA Management

```
┌─────────────────────────────────────────────────────────────────────────┐
│ Facility Contracts                         [+ New Contract] [Reports]  │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Active    │ │Expiring  │ │Annual    │ │SLA       │ │Pending       │  │
│ │Contracts │ │< 60 days │ │Value     │ │Compliance│ │Renewals      │  │
│ │  22      │ │   4  ⚠   │ │BHD 180K │ │  94%     │ │    3         │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ Tab: [All Contracts] [Service Agreements] [SLA Monitor] [Renewals]     │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Contract Registry                                                 │   │
│ ├────────┬──────────────┬───────────┬─────────┬────────┬───────────┤   │
│ │ ID     │ Vendor       │ Service   │ Value/Yr│ Expiry │ SLA %     │   │
│ ├────────┼──────────────┼───────────┼─────────┼────────┼───────────┤   │
│ │ FC-001 │ CleanCo      │ Cleaning  │ BHD 36K │ Dec 26 │ 98% ✅   │   │
│ │ FC-002 │ SecureGuard  │ Security  │ BHD 60K │ Jun 26 │ 95% ✅   │   │
│ │ FC-003 │ CoolAir HVAC │ HVAC Maint│ BHD 24K │ Apr 26 │ 88% 🟡   │   │
│ │ FC-004 │ ElectroPower │ Electrical│ BHD 18K │ Mar 26⚠│ 92% ✅   │   │
│ │ FC-005 │ LiftCare     │ Elevator  │ BHD 15K │ Sep 26 │ 96% ✅   │   │
│ │ FC-006 │ GreenScape   │ Landscape │ BHD 12K │ Dec 26 │ 85% 🟡   │   │
│ │ FC-007 │ PestAway     │ Pest Ctrl │ BHD  8K │ Mar 26⚠│ 90% ✅   │   │
│ │ FC-008 │ WasteManage  │ Waste     │ BHD  7K │ Dec 26 │ 97% ✅   │   │
│ └────────┴──────────────┴───────────┴─────────┴────────┴───────────┘   │
│                                                                         │
│ ─── SLA Monitoring: FC-003 CoolAir HVAC ────────────────────────────   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ SLA Terms                      │ │ SLA Performance [ApexChart]      │ │
│ │                                │ │                                  │ │
│ │ Response Time: ≤ 2 hours       │ │  % ▲                            │ │
│ │   Actual Avg: 1.8h ✅         │ │ 100│ ──── Target (90%)          │ │
│ │                                │ │  95│    ★  ★  ★     ★  ★       │ │
│ │ Resolution Time: ≤ 8 hours     │ │  90│ ────────────────────       │ │
│ │   Actual Avg: 6.5h ✅         │ │  85│         ★  ★               │ │
│ │                                │ │  80│                             │ │
│ │ PM Completion: ≥ 95%           │ │    └──────────────────► Month   │ │
│ │   Actual: 88% ⚠ Below Target  │ │                                  │ │
│ │                                │ │  Current: 88%  Target: 90%      │ │
│ │ Emergency Response: ≤ 30 min   │ │  Trend: ▼ Declining             │ │
│ │   Actual Avg: 25 min ✅       │ └──────────────────────────────────┘ │
│ │                                │                                      │
│ │ Penalty Clause:                │ ┌──────────────────────────────────┐ │
│ │   < 90% SLA = 5% cost reduction│ │ Action Items                    │ │
│ │   < 85% SLA = 10% + review    │ │                                  │ │
│ │                                │ │ ☐ Schedule review with CoolAir  │ │
│ │ Monthly Cost: BHD 2,000        │ │ ☐ Request PM schedule update    │ │
│ │ Deductions: BHD 100 (Mar)      │ │ ☐ Verify technician certs      │ │
│ │                                │ │ ☐ Consider contract renewal     │ │
│ │ [Edit] [Renew] [Documents]     │ └──────────────────────────────────┘ │
│ └────────────────────────────────┘                                      │
└─────────────────────────────────────────────────────────────────────────┘
```

---

## Part 4: CAFM Entity Design (for Power Tools)

### Entity Relationship Overview

```
                              CAFM ENTITIES
                    ┌────────────────────────────┐
                    │                            │
    ┌───────────────┼──── SHARED WITH CMMS ──────┼──────────────┐
    │               │                            │              │
    ▼               ▼                            ▼              ▼
┌────────┐   ┌───────────┐                ┌──────────┐   ┌──────────┐
│Location│   │ Equipment │                │  Vendor  │   │AssetType │
│(Enhanced)│  │(Enhanced) │                │(Enhanced)│   │(Enhanced)│
└────┬───┘   └───────────┘                └──────┬───┘   └──────────┘
     │                                           │
     │           NEW CAFM ENTITIES               │
     │                                           │
     ├──► Building ◄─── BuildingFloor            │
     │         ├──► Space/Zone                   │
     │         ├──► Lease ◄─── LeasePayment      │
     │         ├──► EnergyMeter ◄── MeterReading │
     │         └──► IoTSensor ◄── SensorReading  │
     │                                           │
     ├──► Visitor ◄─── VisitLog                  │
     ├──► MoveRequest ◄─── MoveTask              │
     ├──► RoomBooking                            │
     ├──► SoftServiceSchedule ◄── ServiceLog     │
     └──► FacilityContract ◄─── ContractSLA ─────┘
```

### New CAFM Entities (16 entities)

#### Round 1: No Foreign Keys (create first)

**Entity 1: CafmBuilding**
```
Entity Name: CafmBuilding
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- BuildingName (string, required, maxlen 256)
- BuildingNameAr (string, optional, maxlen 256)
- BuildingCode (string, optional, maxlen 50)
- LocationId (int?, optional) → FK to Locations
- Address (string, optional, maxlen 500)
- City (string, optional, maxlen 100)
- Country (string, optional, maxlen 100)
- Latitude (string, optional, maxlen 50)
- Longitude (string, optional, maxlen 50)
- TotalArea (decimal?, optional) → square meters
- YearBuilt (int?, optional)
- BuildingType (int?, optional) → 1=Office,2=Industrial,3=Warehouse,4=Retail,5=Mixed
- NumberOfFloors (int?, optional)
- ParkingSpaces (int?, optional)
- ImagePath (string, optional, maxlen 500)
- Status (int?, optional) → 1=Active,2=UnderRenovation,3=Decommissioned
- IsActive (bool, default true)
```

**Entity 2: CafmVisitor**
```
Entity Name: CafmVisitor
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- FullName (string, required, maxlen 256)
- FullNameAr (string, optional, maxlen 256)
- Email (string, optional, maxlen 256)
- Phone (string, optional, maxlen 50)
- Company (string, optional, maxlen 256)
- IdType (int?, optional) → 1=NationalId,2=Passport,3=DriverLicense,4=EmployeeId
- IdNumber (string, optional, maxlen 100)
- PhotoPath (string, optional, maxlen 500)
- IsBlacklisted (bool, default false)
- BlacklistReason (string, optional, maxlen 500)
- Notes (string, optional, maxlen 1000)
- IsActive (bool, default true)
```

**Entity 3: CafmServiceCategory**
```
Entity Name: CafmServiceCategory
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CategoryName (string, required, maxlen 256)
- CategoryNameAr (string, optional, maxlen 256)
- CategoryType (int?, optional) → 1=Cleaning,2=Security,3=Landscaping,4=PestControl,5=Waste,6=Catering,7=Other
- Description (string, optional, maxlen 1000)
- Icon (string, optional, maxlen 100)
- IsActive (bool, default true)
```

---

#### Round 2: Depends on Round 1

**Entity 4: CafmBuildingFloor**
```
Entity Name: CafmBuildingFloor
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmBuildingId (int, required) → FK to CafmBuilding
- FloorName (string, required, maxlen 256)
- FloorNameAr (string, optional, maxlen 256)
- FloorNumber (int?, optional) → -2=B2,-1=B1,0=Ground,1=First...
- FloorArea (decimal?, optional) → square meters
- FloorPlanImagePath (string, optional, maxlen 500)
- IsActive (bool, default true)
```

**Entity 5: CafmLease**
```
Entity Name: CafmLease
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- LeaseNumber (string, required, maxlen 50)
- CafmBuildingId (int, required) → FK to CafmBuilding
- TenantName (string, required, maxlen 256)
- TenantNameAr (string, optional, maxlen 256)
- TenantContactName (string, optional, maxlen 256)
- TenantEmail (string, optional, maxlen 256)
- TenantPhone (string, optional, maxlen 50)
- SpaceDescription (string, optional, maxlen 500)
- AreaLeased (decimal?, optional) → square meters
- StartDate (DateTime, required)
- EndDate (DateTime, required)
- MonthlyRent (decimal?, optional)
- SecurityDeposit (decimal?, optional)
- EscalationPercent (decimal?, optional) → annual increase %
- AutoRenew (bool, default false)
- NoticePeriodDays (int?, optional)
- LeaseStatus (int?, optional) → 1=Active,2=Expiring,3=Expired,4=Terminated,5=Draft
- Notes (string, optional, maxlen 2000)
```

**Entity 6: CafmEnergyMeter**
```
Entity Name: CafmEnergyMeter
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- MeterCode (string, required, maxlen 50)
- MeterName (string, optional, maxlen 256)
- MeterNameAr (string, optional, maxlen 256)
- CafmBuildingId (int, required) → FK to CafmBuilding
- MeterType (int?, optional) → 1=Electricity,2=Water,3=Gas,4=Steam,5=Solar,6=Virtual
- Unit (string, optional, maxlen 50) → kWh, m³, BTU, etc.
- LocationDescription (string, optional, maxlen 256)
- IsVirtual (bool, default false) → calculated from sub-meters
- ParentMeterId (int?, optional) → self FK for sub-meters
- IsActive (bool, default true)
```

**Entity 7: CafmIoTSensor**
```
Entity Name: CafmIoTSensor
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- SensorCode (string, required, maxlen 50)
- SensorName (string, optional, maxlen 256)
- CafmBuildingId (int, required) → FK to CafmBuilding
- SensorType (int?, optional) → 1=Temperature,2=Humidity,3=Occupancy,4=AirQuality,5=Light,6=Motion,7=Smoke,8=Water,9=Vibration,10=Noise
- Unit (string, optional, maxlen 50)
- LocationDescription (string, optional, maxlen 256)
- MinThreshold (decimal?, optional)
- MaxThreshold (decimal?, optional)
- WarningThreshold (decimal?, optional)
- ReadingIntervalMinutes (int?, optional)
- LastReadingValue (decimal?, optional)
- LastReadingDate (DateTime?, optional)
- IsOnline (bool, default true)
- IsActive (bool, default true)
```

**Entity 8: CafmFacilityContract**
```
Entity Name: CafmFacilityContract
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- ContractNumber (string, required, maxlen 50)
- ContractTitle (string, required, maxlen 256)
- ContractTitleAr (string, optional, maxlen 256)
- VendorId (int?, optional) → FK to Vendors (existing)
- CafmBuildingId (int?, optional) → FK to CafmBuilding
- CafmServiceCategoryId (int?, optional) → FK to CafmServiceCategory
- StartDate (DateTime, required)
- EndDate (DateTime, required)
- AnnualValue (decimal?, optional)
- MonthlyValue (decimal?, optional)
- PaymentTerms (string, optional, maxlen 256)
- AutoRenew (bool, default false)
- NoticePeriodDays (int?, optional)
- ContractStatus (int?, optional) → 1=Draft,2=Active,3=Expiring,4=Expired,5=Terminated
- DocumentPath (string, optional, maxlen 500)
- Notes (string, optional, maxlen 2000)
```

---

#### Round 3: Depends on Round 2

**Entity 9: CafmSpace**
```
Entity Name: CafmSpace
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- SpaceName (string, required, maxlen 256)
- SpaceNameAr (string, optional, maxlen 256)
- SpaceCode (string, optional, maxlen 50)
- CafmBuildingFloorId (int, required) → FK to CafmBuildingFloor
- SpaceType (int?, optional) → 1=Office,2=MeetingRoom,3=Kitchen,4=ServerRoom,5=Storage,6=Restroom,7=Lobby,8=Production,9=Common,10=Parking,11=Other
- Area (decimal?, optional) → square meters
- Capacity (int?, optional) → max persons
- DepartmentId (long?, optional) → FK to AbpOrganizationUnits
- CostPerSqMeter (decimal?, optional)
- IsBookable (bool, default false)
- HasProjector (bool, default false)
- HasVideoConference (bool, default false)
- HasWhiteboard (bool, default false)
- HasPhoneConference (bool, default false)
- Status (int?, optional) → 1=Active,2=UnderMaintenance,3=Reserved,4=Decommissioned
- IsActive (bool, default true)
```

**Entity 10: CafmLeasePayment**
```
Entity Name: CafmLeasePayment
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmLeaseId (int, required) → FK to CafmLease
- PaymentDate (DateTime, required)
- DueDate (DateTime, required)
- Amount (decimal, required)
- PaymentMethod (int?, optional) → 1=BankTransfer,2=Check,3=Cash,4=Online
- ReferenceNumber (string, optional, maxlen 100)
- PaymentStatus (int?, optional) → 1=Pending,2=Paid,3=Overdue,4=Partial
- Notes (string, optional, maxlen 500)
```

**Entity 11: CafmMeterReading**
```
Entity Name: CafmMeterReading
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmEnergyMeterId (int, required) → FK to CafmEnergyMeter
- ReadingDate (DateTime, required)
- ReadingValue (decimal, required)
- ConsumptionSinceLastReading (decimal?, optional)
- CostEstimate (decimal?, optional)
- IsAutomatic (bool, default false) → true if from IoT/BMS
- Notes (string, optional, maxlen 500)
```

**Entity 12: CafmSensorReading**
```
Entity Name: CafmSensorReading
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmIoTSensorId (int, required) → FK to CafmIoTSensor
- ReadingDate (DateTime, required)
- Value (decimal, required)
- IsAnomaly (bool, default false)
- AnomalyType (int?, optional) → 1=AboveMax,2=BelowMin,3=SuddenSpike,4=SuddenDrop
- Notes (string, optional, maxlen 500)
```

**Entity 13: CafmContractSLA**
```
Entity Name: CafmContractSLA
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmFacilityContractId (int, required) → FK to CafmFacilityContract
- SLAName (string, required, maxlen 256)
- SLANameAr (string, optional, maxlen 256)
- MetricType (int?, optional) → 1=ResponseTime,2=ResolutionTime,3=PMCompletion,4=Satisfaction,5=Uptime
- TargetValue (decimal?, optional)
- Unit (string, optional, maxlen 50) → hours, %, score
- PenaltyPercent (decimal?, optional)
- CurrentValue (decimal?, optional)
- IsCompliant (bool, default true)
- MeasurementPeriod (int?, optional) → 1=Monthly,2=Quarterly,3=Annual
```

**Entity 14: CafmSoftServiceSchedule**
```
Entity Name: CafmSoftServiceSchedule
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- ScheduleName (string, required, maxlen 256)
- ScheduleNameAr (string, optional, maxlen 256)
- CafmServiceCategoryId (int, required) → FK to CafmServiceCategory
- CafmBuildingId (int, required) → FK to CafmBuilding
- CafmFacilityContractId (int?, optional) → FK to CafmFacilityContract
- VendorId (int?, optional) → FK to Vendors
- Frequency (int?, optional) → 1=Daily,2=Weekly,3=BiWeekly,4=Monthly,5=Quarterly,6=Annual
- ScheduledTime (string, optional, maxlen 50) → "06:00"
- DaysOfWeek (string, optional, maxlen 50) → "Mon,Wed,Fri"
- AssignedTeam (string, optional, maxlen 256)
- Status (int?, optional) → 1=Active,2=Paused,3=Cancelled
- IsActive (bool, default true)
```

---

#### Round 4: Depends on Rounds 2-3

**Entity 15: CafmVisitLog**
```
Entity Name: CafmVisitLog
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmVisitorId (int, required) → FK to CafmVisitor
- CafmBuildingId (int, required) → FK to CafmBuilding
- HostUserId (long?, optional) → FK to AbpUsers
- Purpose (int?, optional) → 1=Meeting,2=Delivery,3=Interview,4=Tour,5=Maintenance,6=VIP,7=Other
- PurposeDescription (string, optional, maxlen 500)
- ExpectedArrival (DateTime?, optional)
- CheckInTime (DateTime?, optional)
- CheckOutTime (DateTime?, optional)
- BadgeNumber (string, optional, maxlen 50)
- ParkingSpot (string, optional, maxlen 50)
- NDARequired (bool, default false)
- NDASigned (bool, default false)
- VisitStatus (int?, optional) → 1=PreRegistered,2=Approved,3=CheckedIn,4=CheckedOut,5=Cancelled,6=Denied
- Notes (string, optional, maxlen 1000)
```

**Entity 16: CafmMoveRequest**
```
Entity Name: CafmMoveRequest
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- MoveNumber (string, required, maxlen 50)
- RequestedByUserId (long?, optional) → FK to AbpUsers
- DepartmentId (long?, optional) → FK to AbpOrganizationUnits
- FromBuildingId (int?, optional) → FK to CafmBuilding
- FromSpaceId (int?, optional) → FK to CafmSpace
- ToBuildingId (int?, optional) → FK to CafmBuilding
- ToSpaceId (int?, optional) → FK to CafmSpace
- NumberOfPeople (int?, optional)
- RequestedDate (DateTime, required)
- ScheduledDate (DateTime?, optional)
- CompletedDate (DateTime?, optional)
- EstimatedCost (decimal?, optional)
- ActualCost (decimal?, optional)
- MoveStatus (int?, optional) → 1=Requested,2=Approved,3=Scheduled,4=InProgress,5=Completed,6=Cancelled
- Notes (string, optional, maxlen 2000)
```

**Entity 17: CafmRoomBooking**
```
Entity Name: CafmRoomBooking
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmSpaceId (int, required) → FK to CafmSpace
- BookedByUserId (long?, optional) → FK to AbpUsers
- BookingTitle (string, required, maxlen 256)
- BookingDate (DateTime, required)
- StartTime (DateTime, required)
- EndTime (DateTime, required)
- NumberOfAttendees (int?, optional)
- IsRecurring (bool, default false)
- RecurrencePattern (int?, optional) → 1=Daily,2=Weekly,3=Monthly
- RecurrenceEndDate (DateTime?, optional)
- CateringRequired (bool, default false)
- CateringNotes (string, optional, maxlen 500)
- BookingStatus (int?, optional) → 1=Confirmed,2=Cancelled,3=Completed,4=NoShow
- Notes (string, optional, maxlen 500)
```

**Entity 18: CafmServiceLog**
```
Entity Name: CafmServiceLog
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmSoftServiceScheduleId (int, required) → FK to CafmSoftServiceSchedule
- ServiceDate (DateTime, required)
- StartTime (DateTime?, optional)
- EndTime (DateTime?, optional)
- PerformedBy (string, optional, maxlen 256)
- QualityScore (int?, optional) → 1-5 rating
- CompletionStatus (int?, optional) → 1=Completed,2=Partial,3=Missed,4=Rescheduled
- IssuesFound (string, optional, maxlen 1000)
- PhotoPath (string, optional, maxlen 500)
- Notes (string, optional, maxlen 1000)
```

---

#### Round 5: Depends on Round 4

**Entity 19: CafmFaultDetectionRule**
```
Entity Name: CafmFaultDetectionRule
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- RuleName (string, required, maxlen 256)
- RuleNameAr (string, optional, maxlen 256)
- CafmIoTSensorId (int?, optional) → FK to CafmIoTSensor
- CafmEnergyMeterId (int?, optional) → FK to CafmEnergyMeter
- CafmBuildingId (int?, optional) → FK to CafmBuilding
- ConditionType (int?, optional) → 1=AboveThreshold,2=BelowThreshold,3=DurationExceeded,4=RateOfChange,5=Pattern
- ThresholdValue (decimal?, optional)
- DurationMinutes (int?, optional) → how long condition must persist
- ActionType (int?, optional) → 1=AlertOnly,2=CreateWO,3=AlertAndWO,4=EmailNotify
- Severity (int?, optional) → 1=Low,2=Medium,3=High,4=Critical
- IsActive (bool, default true)
- LastTriggeredDate (DateTime?, optional)
- TriggerCount (int?, default 0)
```

---

## Part 5: Entity Creation Order Summary

| Round | Entity | FK Dependencies |
|-------|--------|----------------|
| 1 | CafmBuilding | Location (existing) |
| 1 | CafmVisitor | None |
| 1 | CafmServiceCategory | None |
| 2 | CafmBuildingFloor | CafmBuilding |
| 2 | CafmLease | CafmBuilding |
| 2 | CafmEnergyMeter | CafmBuilding |
| 2 | CafmIoTSensor | CafmBuilding |
| 2 | CafmFacilityContract | CafmBuilding, CafmServiceCategory, Vendor |
| 3 | CafmSpace | CafmBuildingFloor |
| 3 | CafmLeasePayment | CafmLease |
| 3 | CafmMeterReading | CafmEnergyMeter |
| 3 | CafmSensorReading | CafmIoTSensor |
| 3 | CafmContractSLA | CafmFacilityContract |
| 3 | CafmSoftServiceSchedule | CafmServiceCategory, CafmBuilding, CafmFacilityContract |
| 4 | CafmVisitLog | CafmVisitor, CafmBuilding |
| 4 | CafmMoveRequest | CafmBuilding, CafmSpace |
| 4 | CafmRoomBooking | CafmSpace |
| 4 | CafmServiceLog | CafmSoftServiceSchedule |
| 5 | CafmFaultDetectionRule | CafmIoTSensor, CafmEnergyMeter, CafmBuilding |

---

## Part 6: CMMS ↔ CAFM Integration Points

### Shared Entity Layer (Already in CMMS Plan)

| Shared Entity | Used by CMMS | Used by CAFM |
|---------------|-------------|-------------|
| Location | Asset locations | Building addresses |
| Equipment | Asset management | Building systems (HVAC, elevators) |
| Vendor | Parts suppliers | Service vendors |
| AssetType | Equipment categories | Building system types |

### Cross-Module Workflows

```
CAFM → CMMS Triggers:
├── Energy anomaly detected → Auto-create Work Order
├── IoT sensor fault → Auto-create Work Order
├── Space maintenance needed → Create Work Order
├── Move request → Create Work Orders (IT, furniture, access)
├── Visitor security issue → Create Incident
└── SLA breach → Create Corrective Action

CMMS → CAFM Updates:
├── Work Order completed → Update space status
├── Equipment status change → Update building dashboard
├── PM completed → Update SLA compliance
├── Asset decommissioned → Update space capacity
└── Downtime recorded → Update energy baseline
```

### Feature Flag Strategy

```csharp
// AppFeatures.cs - Add these feature flags
public const string CafmModule = "App.CafmModule";
public const string CafmSpaceManagement = "App.CafmModule.SpaceManagement";
public const string CafmLeaseManagement = "App.CafmModule.LeaseManagement";
public const string CafmEnergyManagement = "App.CafmModule.EnergyManagement";
public const string CafmVisitorManagement = "App.CafmModule.VisitorManagement";
public const string CafmIoTIntegration = "App.CafmModule.IoTIntegration";
public const string CafmSoftServices = "App.CafmModule.SoftServices";
public const string CafmMoveManagement = "App.CafmModule.MoveManagement";
public const string CafmRoomBooking = "App.CafmModule.RoomBooking";
```

---

## Part 7: Implementation Roadmap

### Phase 1: Foundation (4 weeks)
- CafmBuilding, CafmBuildingFloor, CafmSpace entities
- Building hierarchy tree UI
- Space management CRUD
- Floor plan viewer (static image-based)
- Dashboard skeleton

### Phase 2: Lease & Contracts (3 weeks)
- CafmLease, CafmLeasePayment, CafmFacilityContract, CafmContractSLA
- Lease management CRUD with expiry alerts
- Contract registry with SLA monitoring
- Payment tracking and reporting

### Phase 3: Visitor & Booking (3 weeks)
- CafmVisitor, CafmVisitLog, CafmRoomBooking
- Visitor pre-registration and check-in flow
- Badge printing (QR-based)
- Room booking timeline view
- Host notification system

### Phase 4: Energy & IoT (4 weeks)
- CafmEnergyMeter, CafmMeterReading, CafmIoTSensor, CafmSensorReading
- CafmFaultDetectionRule
- Energy consumption tracking and charts
- IoT sensor dashboard (real-time via SignalR)
- Anomaly detection with auto-WO creation
- ESG/Sustainability reporting

### Phase 5: Soft Services & Moves (3 weeks)
- CafmServiceCategory, CafmSoftServiceSchedule, CafmServiceLog
- CafmMoveRequest
- Service scheduling and tracking
- Move management workflow
- Vendor performance tracking

### Phase 6: Integration & Analytics (3 weeks)
- CMMS ↔ CAFM bridge (auto work orders from CAFM events)
- Portfolio dashboard with building comparison
- Cost analytics (cost/sqft, energy/sqft)
- ESG compliance reporting
- Arabic/RTL support
- Mobile responsiveness

### Total Estimated: ~20 weeks (after CMMS Phase 2 complete)

---

## Part 8: Competitive Advantages

| Feature | Facilio | FM:Systems | Our CAFM+CMMS |
|---------|---------|-----------|---------------|
| CMMS Built-in | Yes | No (partner) | **Yes (native)** |
| GRC Integration | No | No | **Yes (unique)** |
| Inspection Integration | No | No | **Yes (native)** |
| Multi-tenant | Limited | Yes | **Yes (ABP)** |
| Arabic/RTL | No | No | **Yes (native)** |
| Audit Trail | Basic | Basic | **Full (ABP)** |
| Risk Management | No | No | **Yes (GRC)** |
| Incident Management | No | No | **Yes (GRC)** |
| Corrective Actions | No | No | **Yes (GRC)** |
| HSE Compliance | No | No | **Yes (GRC)** |
| Custom Workflows | Basic | Basic | **Advanced (Doc Mgmt)** |
| Self-hosted Option | No (SaaS only) | Yes | **Yes** |
| IoT/BMS | Native | Partner | **Rule-based + API** |
| AI Features | Basic | No | **Planned (Phase 6)** |
| Pricing | $3-5/user/month | Enterprise | **Included in GRC** |

### The GRC Advantage

Our platform uniquely combines CAFM + CMMS + GRC, enabling workflows like:
- **Facility Inspection** → **Non-Compliance** → **Corrective Action** → **Work Order** → **Completion** → **Audit Trail**
- **Energy Anomaly** → **Environmental Impact** → **HSE Report** → **ESG Compliance**
- **Visitor Incident** → **Safety Investigation** → **Risk Assessment** → **Control Implementation**
- **Lease Expiry** → **Risk Register** → **BCM Impact** → **Management Review**

No competitor offers this end-to-end facility governance chain.

---

## Part 9: AI Features - Comprehensive Design

### AI Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────┐
│                    AI ENGINE (Shared CMMS + CAFM)                       │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌────────────┐ │
│  │  Predictive   │  │  Prescriptive│  │  Generative  │  │  Computer  │ │
│  │  Analytics    │  │  Engine      │  │  AI (LLM)    │  │  Vision    │ │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘  └─────┬──────┘ │
│         │                 │                  │                │        │
│  ┌──────┴───────┐  ┌──────┴───────┐  ┌──────┴───────┐  ┌─────┴──────┐ │
│  │ Failure      │  │ Auto-WO      │  │ Chat         │  │ Asset      │ │
│  │ Prediction   │  │ Creation     │  │ Assistant    │  │ Recognition│ │
│  │              │  │              │  │              │  │            │ │
│  │ Energy       │  │ PM Schedule  │  │ Report       │  │ Defect     │ │
│  │ Forecasting  │  │ Optimization │  │ Generation   │  │ Detection  │ │
│  │              │  │              │  │              │  │            │ │
│  │ Occupancy    │  │ Space        │  │ Knowledge    │  │ QR/Barcode │ │
│  │ Prediction   │  │ Allocation   │  │ Base         │  │ Scanning   │ │
│  │              │  │              │  │              │  │            │ │
│  │ Lease Risk   │  │ Budget       │  │ Multilingual │  │ Floor Plan │ │
│  │ Scoring      │  │ Optimization │  │ Translation  │  │ Analysis   │ │
│  └──────────────┘  └──────────────┘  └──────────────┘  └────────────┘ │
│                                                                         │
├─────────────────────────────────────────────────────────────────────────┤
│  DATA SOURCES:                                                          │
│  IoT Sensors │ Energy Meters │ Work Orders │ Occupancy │ Leases │ WOs  │
└─────────────────────────────────────────────────────────────────────────┘
```

### AI Feature 1: Predictive Maintenance (CMMS + CAFM)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ AI Predictive Maintenance                          [Settings] [Retrain]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────────┐  │
│ │Monitored │ │Predictions│ │Prevented │ │Accuracy  │ │Cost Saved    │  │
│ │Assets    │ │Active     │ │Failures  │ │          │ │(This Month)  │  │
│ │  85      │ │  12       │ │  4 ✅    │ │  89%     │ │ BHD 12,500   │  │
│ └──────────┘ └──────────┘ └──────────┘ └──────────┘ └──────────────┘  │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Active Predictions (Sorted by Failure Probability)                │   │
│ ├──────────────┬────────────┬─────────┬──────────┬─────────────────┤   │
│ │ Asset        │ Prediction │ Prob %  │ ETA      │ Action          │   │
│ ├──────────────┼────────────┼─────────┼──────────┼─────────────────┤   │
│ │ HVAC-F3-01   │ Compressor │  92%    │ ~5 days  │ [Create WO] 🔴 │   │
│ │              │ bearing    │         │          │ [Schedule PM]   │   │
│ │              │ failure    │         │          │                 │   │
│ ├──────────────┼────────────┼─────────┼──────────┼─────────────────┤   │
│ │ ELEV-02      │ Motor      │  78%    │ ~12 days │ [Create WO] 🟡 │   │
│ │              │ degradation│         │          │ [View Trend]    │   │
│ ├──────────────┼────────────┼─────────┼──────────┼─────────────────┤   │
│ │ PUMP-WS-01   │ Seal leak  │  65%    │ ~20 days │ [Monitor] 🟡   │   │
│ │              │ developing │         │          │ [View History]  │   │
│ ├──────────────┼────────────┼─────────┼──────────┼─────────────────┤   │
│ │ GEN-01       │ Belt wear  │  45%    │ ~30 days │ [Monitor] 🟢   │   │
│ │              │ pattern    │         │          │ [Adjust PM]     │   │
│ └──────────────┴────────────┴─────────┴──────────┴─────────────────┘   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ HVAC-F3-01 Health Trend        │ │ How AI Predicts                  │ │
│ │ [ApexChart - Multi-Axis]       │ │                                  │ │
│ │                                │ │ Data Sources Used:               │ │
│ │ Health ▲                       │ │ ☑ Vibration sensor (8 months)   │ │
│ │  100% │╲                       │ │ ☑ Temperature sensor (8 months) │ │
│ │   80% │ ╲         Predicted    │ │ ☑ Work order history (3 years)  │ │
│ │   60% │  ╲────── ╌╌╌╌ ✖       │ │ ☑ PM completion log             │ │
│ │   40% │   ╲         Failure    │ │ ☑ Manufacturer MTBF data        │ │
│ │   20% │    ╲         Zone      │ │ ☑ Similar asset fleet data      │ │
│ │       └──────────────────►     │ │                                  │ │
│ │   -30d  -20d  -10d  Now  +5d  │ │ Confidence: 92% (High)          │ │
│ │                                │ │ Model: Random Forest + LSTM      │ │
│ │ ── Health  ╌╌ Predicted  ░ Risk│ │ Last Retrained: 2026-03-01      │ │
│ └────────────────────────────────┘ └──────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────────┘
```

**Implementation Approach:**
```
Rule-Based Engine (Phase 1 - No ML needed):
├── Weighted scoring from sensor data
│   ├── Vibration > threshold for X days → +30 points
│   ├── Temperature rising trend → +20 points
│   ├── Days since last PM > expected interval × 1.2 → +15 points
│   ├── Age > 80% of expected life → +10 points
│   ├── WO frequency increasing → +15 points
│   └── Similar asset recently failed → +10 points
├── Score > 75 → High Risk (Red) → Auto-create WO
├── Score 50-75 → Medium Risk (Yellow) → Alert FM
└── Score 25-50 → Low Risk (Green) → Monitor

ML-Based Engine (Phase 2 - Optional):
├── ML.NET (Microsoft) - runs on-premise
├── Input: Sensor time series + WO history + asset metadata
├── Model: Anomaly detection + time-to-failure regression
└── Output: Failure probability % + estimated days to failure
```

### AI Feature 2: Energy Optimization AI

```
┌─────────────────────────────────────────────────────────────────────────┐
│ AI Energy Advisor                                  [Configure] [Learn] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌────────────────────────────────────────────────────────────────────┐  │
│ │ 🤖 AI Energy Insights (Auto-Generated)                            │  │
│ │                                                                    │  │
│ │ 💡 Insight 1: HVAC on Floor 3 Zone A is consuming 23% more        │  │
│ │    energy than similar zones. Recommend thermostat recalibration.  │  │
│ │    Potential saving: BHD 450/month                                 │  │
│ │    [Apply Recommendation] [Create WO] [Dismiss] [Details]         │  │
│ │                                                                    │  │
│ │ 💡 Insight 2: Lighting on Floor 5 runs 4.2 hrs after office       │  │
│ │    hours (avg). Installing occupancy sensors could save 18%.       │  │
│ │    Potential saving: BHD 280/month                                 │  │
│ │    [View Analysis] [Create Project] [Dismiss]                      │  │
│ │                                                                    │  │
│ │ 💡 Insight 3: Weekend energy baseline increased 12% over 3 months.│  │
│ │    Possible equipment left running. Recommend weekend audit.       │  │
│ │    Potential saving: BHD 180/month                                 │  │
│ │    [Schedule Audit] [View Trend] [Dismiss]                         │  │
│ │                                                                    │  │
│ │ 📊 Total Optimization Potential: BHD 910/month (BHD 10,920/year) │  │
│ └────────────────────────────────────────────────────────────────────┘  │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Energy Forecast [ApexChart]    │ │ AI Anomaly Detection             │ │
│ │                                │ │                                  │ │
│ │ kWh ▲                          │ │ Timeline (Last 7 Days):          │ │
│ │     │     Actual               │ │                                  │ │
│ │     │  ╱╲  ╱╲                  │ │ Mon ████████████░░ Normal        │ │
│ │     │ ╱  ╲╱  ╲                 │ │ Tue ████████████░░ Normal        │ │
│ │     │╱        ╲ ╌╌╌Forecast    │ │ Wed ██████████████████ ⚠ +22%   │ │
│ │     │          ╲╌╌╌╌╌╌╌       │ │ Thu ████████████████░░ ⚠ +15%   │ │
│ │     └──────────────────►       │ │ Fri ████████████░░░░ Normal      │ │
│ │   Past        Now    Future    │ │ Sat ██████░░░░░░░░░░ Normal      │ │
│ │                                │ │ Sun ███░░░░░░░░░░░░░ ⚠ +35%    │ │
│ │ Accuracy: 94% (30-day)        │ │                                  │ │
│ │ Model: ARIMA + Weather API     │ │ 🔍 Root Cause: Server room AC  │ │
│ └────────────────────────────────┘ │    running at 100% since Wed     │ │
│                                    └──────────────────────────────────┘ │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Carbon Footprint AI Optimization                                  │   │
│ │                                                                   │   │
│ │ Current: 125 tCO₂/year    Target: 100 tCO₂/year    Gap: -25 tCO₂│   │
│ │                                                                   │   │
│ │ AI Recommended Actions to Close Gap:                              │   │
│ │ 1. Switch HVAC schedule to demand-based    → -8 tCO₂  [Plan]    │   │
│ │ 2. Install solar panels on warehouse roof  → -12 tCO₂ [Plan]    │   │
│ │ 3. Replace Floor 1-2 lighting with LED     → -5 tCO₂  [Plan]    │   │
│ │ 4. Optimize elevator scheduling            → -2 tCO₂  [Plan]    │   │
│ │                                           Total: -27 tCO₂ ✅     │   │
│ │                                                                   │   │
│ │ ROI Estimate: BHD 45,000 investment → BHD 18,000/yr savings     │   │
│ │ Payback Period: 2.5 years                                         │   │
│ └───────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

**Energy AI Implementation:**
```
Rule-Based (Phase 1):
├── Baseline calculation: Rolling 4-week average per meter per hour
├── Anomaly: Current > Baseline × 1.15 for > 2 consecutive readings
├── Waste detection: After-hours usage > 20% of business-hours usage
├── Zone comparison: Zone usage > Portfolio average × 1.2
└── Weather correlation: Energy ÷ Degree-days ratio tracking

API-Enhanced (Phase 2 - Optional):
├── Weather API (OpenWeatherMap) for temperature-adjusted baselines
├── Occupancy data for per-person energy normalization
├── Time-series forecasting: Simple exponential smoothing
└── Carbon calculation: kWh × grid emission factor (Bahrain: 0.5 kgCO₂/kWh)
```

### AI Feature 3: Smart Facility Assistant (Chat Bot)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ AI Facility Assistant                              [⚙ Settings] [Help]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │                                                                   │   │
│ │  🤖 Hi! I'm your Facility AI Assistant. I can help with:         │   │
│ │     • Book rooms and resources                                    │   │
│ │     • Check space availability                                    │   │
│ │     • Report maintenance issues                                   │   │
│ │     • View energy data and building stats                         │   │
│ │     • Track work orders and PMs                                   │   │
│ │     • Generate reports                                            │   │
│ │                                                                   │   │
│ │  ─────────────────────────────────────────────────────────────    │   │
│ │                                                                   │   │
│ │  👤 "Book conference room A for tomorrow 2-3 PM, 8 people"       │   │
│ │                                                                   │   │
│ │  🤖 I found Conference Room A (Floor 3, Cap: 12) is available    │   │
│ │     tomorrow 2:00-3:00 PM. Shall I book it?                      │   │
│ │     • Room: Conference Room A (HQ-F3-CRA)                        │   │
│ │     • Date: March 9, 2026                                         │   │
│ │     • Time: 2:00 PM - 3:00 PM                                    │   │
│ │     • Attendees: 8                                                │   │
│ │     [✅ Confirm Booking] [🔄 Suggest Alternatives] [❌ Cancel]   │   │
│ │                                                                   │   │
│ │  ─────────────────────────────────────────────────────────────    │   │
│ │                                                                   │   │
│ │  👤 "The AC on floor 3 is making a strange noise"                │   │
│ │                                                                   │   │
│ │  🤖 I'll create a maintenance request for the HVAC on Floor 3.   │   │
│ │     Based on sensor data, I can see:                              │   │
│ │     • Temperature: 24.2°C (slightly above normal)                 │   │
│ │     • Vibration sensor: 15% above baseline ⚠                    │   │
│ │     • Last PM was 45 days ago (next due in 15 days)              │   │
│ │                                                                   │   │
│ │     Recommendation: This may be a bearing issue. I suggest        │   │
│ │     creating a Priority 2 Work Order.                             │   │
│ │     [🔧 Create WO] [📋 View Asset History] [⏰ Schedule PM]     │   │
│ │                                                                   │   │
│ │  ─────────────────────────────────────────────────────────────    │   │
│ │                                                                   │   │
│ │  👤 "What's the energy usage trend for HQ this month?"           │   │
│ │                                                                   │   │
│ │  🤖 Here's HQ Tower's energy summary for March 2026:             │   │
│ │     • Total: 82,500 kWh (month-to-date)                          │   │
│ │     • Projected: 248,000 kWh (-3% vs last month ✅)              │   │
│ │     • Cost: BHD 6,200 (projected BHD 18,600)                     │   │
│ │     • Top consumer: HVAC 45%, Lighting 22%                        │   │
│ │     • Anomaly: Floor 5 lighting +18% (after-hours usage)         │   │
│ │     [📊 Full Report] [📈 View Chart] [⚡ Energy Dashboard]      │   │
│ │                                                                   │   │
│ └───────────────────────────────────────────────────────────────────┘   │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ 💬 Type your message...              [🎤 Voice] [📎 Attach] [➤] │   │
│ └───────────────────────────────────────────────────────────────────┘   │
│                                                                         │
│ Quick Actions: [Book Room] [Report Issue] [Energy Report] [Find Space] │
└─────────────────────────────────────────────────────────────────────────┘
```

**Chat AI Implementation:**
```
Phase 1: Intent-Based (No LLM Required):
├── Pattern matching for common intents:
│   ├── "book room|reserve|meeting" → Room booking flow
│   ├── "report|broken|fix|issue|noise" → Create work request
│   ├── "energy|consumption|electricity" → Energy dashboard query
│   ├── "space|available|empty|capacity" → Space lookup
│   ├── "visitor|guest|register" → Visitor registration
│   └── "status|work order|WO|PM" → WO status lookup
├── Entity extraction: dates, room names, floor numbers, asset IDs
├── Database queries for real-time data
└── Template-based responses with dynamic data

Phase 2: LLM-Enhanced (Optional - Claude API):
├── Natural language understanding for complex queries
├── Multi-turn conversation context
├── Report generation from data
├── Arabic language support (bilingual)
└── Learning from user corrections
```

### AI Feature 4: Space Optimization AI

```
┌─────────────────────────────────────────────────────────────────────────┐
│ AI Space Optimizer                             [Analyze] [Recalculate] │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌────────────────────────────────────────────────────────────────────┐  │
│ │ 🤖 Space Utilization Intelligence                                  │  │
│ │                                                                    │  │
│ │ ┌──────────────────────────────────────────────────────────────┐  │  │
│ │ │ Building: HQ Tower    Analysis Period: Last 90 Days          │  │  │
│ │ │                                                              │  │  │
│ │ │ Avg Occupancy: 68%    Peak: 89% (Tue 10AM)                  │  │  │
│ │ │ Lowest: 23% (Fri 4PM) Wasted Space: ~4,800 m²              │  │  │
│ │ └──────────────────────────────────────────────────────────────┘  │  │
│ │                                                                    │  │
│ │ 📊 Occupancy Heatmap (by Floor × Hour):                          │  │
│ │                                                                    │  │
│ │ Hour→  08  09  10  11  12  13  14  15  16  17                    │  │
│ │ F4     🟡  🟢  🟢  🟢  🟡  🟡  🟢  🟢  🟡  🔴                │  │
│ │ F3     🟡  🟡  🟢  🟢  🟡  🟡  🟢  🟢  🟡  🔴                │  │
│ │ F2     🟢  🟢  🟢  🟢  🟡  🟢  🟢  🟢  🟢  🟡                │  │
│ │ F1     🟡  🟡  🟡  🟡  🔴  🔴  🟡  🟡  🔴  🔴                │  │
│ │                                                                    │  │
│ │ 🟢 >70%  🟡 40-70%  🔴 <40%                                     │  │
│ │                                                                    │  │
│ │ 💡 AI Recommendations:                                            │  │
│ │                                                                    │  │
│ │ 1. CONSOLIDATE: Floor 1 averages 35% occupancy. Move remaining   │  │
│ │    teams to Floor 2 and convert Floor 1 to hot-desking zone.     │  │
│ │    Saving: BHD 4,500/month in operating costs                     │  │
│ │    [Simulate] [Create Move Plan] [Details]                        │  │
│ │                                                                    │  │
│ │ 2. CONVERT: 3 meeting rooms on Floor 4 average <20% booking.     │  │
│ │    Convert 2 to open collaboration spaces.                        │  │
│ │    Impact: +16 flexible seats, -2 underused rooms                 │  │
│ │    [Simulate] [View Booking Data] [Details]                       │  │
│ │                                                                    │  │
│ │ 3. HOT-DESK: Implement flexible seating for IT Dept (Floor 3).   │  │
│ │    Current: 50 desks, Avg present: 32. Reduce to 35 desks.       │  │
│ │    Saving: 60 m² reclaimed for project rooms                      │  │
│ │    [Simulate] [View Attendance] [Details]                         │  │
│ │                                                                    │  │
│ │ 4. SUBLEASE: If #1 and #3 implemented, Floor 1 becomes           │  │
│ │    available for sublease. Potential revenue: BHD 3,800/month.    │  │
│ │    [Create Lease Draft] [View Space] [Details]                    │  │
│ └────────────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────────┘
```

**Space AI Implementation:**
```
Rule-Based (Phase 1):
├── Utilization thresholds:
│   ├── Space < 30% avg occupancy for 60+ days → "Underutilized"
│   ├── Space > 90% avg occupancy → "Over capacity"
│   ├── Meeting room booked < 20% → "Consider converting"
│   └── Department attendance < 60% regularly → "Hot-desk candidate"
├── Cost calculation: Area × Cost/m² × (1 - Utilization%)
├── Consolidation detector: Adjacent floors with low utilization
└── Recommendation templates with calculated savings
```

### AI Feature 5: Automated Work Order Intelligence (CMMS + CAFM Bridge)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ AI Work Order Intelligence                     [Rules] [History] [Tune]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌────────────────────────────────────────────────────────────────────┐  │
│ │ Auto-Generated Work Orders (AI Engine)                 [Settings] │  │
│ │                                                                    │  │
│ │ ┌────────────────────────────────────────────────────────────────┐│  │
│ │ │ 🤖 AUTO-WO #347 - Created 10 min ago                         ││  │
│ │ │                                                                ││  │
│ │ │ Trigger: IoT Sensor T-F3-A01 (Temperature)                    ││  │
│ │ │ Reading: 27.8°C (Threshold: 26°C, Duration: 45 min)           ││  │
│ │ │ Rule: "HVAC Temperature Exceedance" (FD-RULE-003)              ││  │
│ │ │                                                                ││  │
│ │ │ AI Auto-Filled:                                                ││  │
│ │ │ • Asset: HVAC-F3-01 (AHU Floor 3 Zone A)                      ││  │
│ │ │ • Priority: 2 (High) - Based on comfort impact + occupancy    ││  │
│ │ │ • Category: HVAC → Cooling → Temperature regulation            ││  │
│ │ │ • Assigned: Ahmed (HVAC tech, currently available, certified) ││  │
│ │ │ • Est Duration: 2 hrs (based on similar WO history)           ││  │
│ │ │ • Probable Cause: Refrigerant low or compressor issue          ││  │
│ │ │   (based on 3 similar cases in last 6 months)                 ││  │
│ │ │ • Parts Suggested: Refrigerant R-410A (2 cans in stock)       ││  │
│ │ │                                                                ││  │
│ │ │ Correlated Data:                                               ││  │
│ │ │ • Vibration: +15% above baseline (sensor V-F3-A01)            ││  │
│ │ │ • Energy: +22% on HVAC meter (EM-002)                          ││  │
│ │ │ • Last PM: 45 days ago (next due in 15 days)                  ││  │
│ │ │ • Occupancy: 38 people affected (Floor 3)                     ││  │
│ │ │                                                                ││  │
│ │ │ [✅ Approve & Dispatch] [✏ Edit] [⏸ Hold] [❌ Dismiss]      ││  │
│ │ └────────────────────────────────────────────────────────────────┘│  │
│ │                                                                    │  │
│ │ ┌────────────────────────────────────────────────────────────────┐│  │
│ │ │ 🤖 AUTO-WO #346 - Created 2 hrs ago  → ✅ Approved           ││  │
│ │ │ Trigger: Energy anomaly on EM-005 (Lighting Floor 5)          ││  │
│ │ │ Issue: After-hours usage 4x baseline for 3 consecutive nights ││  │
│ │ │ AI Action: Created inspection WO + scheduled timer check       ││  │
│ │ └────────────────────────────────────────────────────────────────┘│  │
│ │                                                                    │  │
│ │ ┌────────────────────────────────────────────────────────────────┐│  │
│ │ │ 🤖 AUTO-WO #345 - Created yesterday → 🔧 In Progress         ││  │
│ │ │ Trigger: Lease inspection due (L-002, XYZ Ltd, Floor 5)       ││  │
│ │ │ AI Action: Created pre-lease-renewal inspection checklist      ││  │
│ │ └────────────────────────────────────────────────────────────────┘│  │
│ └────────────────────────────────────────────────────────────────────┘  │
│                                                                         │
│ ─── AI Assignment Intelligence ──────────────────────────────────────  │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ How AI Assigns Technicians:                                       │   │
│ │                                                                   │   │
│ │ Factor              │ Weight │ Ahmed │ Khalid │ Sara              │   │
│ │ ────────────────────┼────────┼───────┼────────┼──────             │   │
│ │ HVAC Certified      │  30%   │ ✅ 30 │ ✅ 30  │ ❌ 0             │   │
│ │ Currently Available │  25%   │ ✅ 25 │ ❌ 0   │ ✅ 25            │   │
│ │ Proximity to F3     │  15%   │ F2 12 │ F4 10  │ F1 8             │   │
│ │ Workload (open WOs) │  15%   │ 2→13  │ 5→8    │ 3→11            │   │
│ │ Similar WO History  │  15%   │ 8→12  │ 3→7    │ 1→2             │   │
│ │ ────────────────────┼────────┼───────┼────────┼──────             │   │
│ │ TOTAL SCORE         │  100%  │  92 ★ │  55    │  46              │   │
│ │                                                                   │   │
│ │ 🏆 AI Selected: Ahmed (Score: 92)                                │   │
│ └───────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

---

## Part 10: IoT / BMS Deep Integration Design

### IoT Architecture

```
┌─────────────────────────────────────────────────────────────────────────┐
│                      IoT INTEGRATION ARCHITECTURE                       │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│  PHYSICAL LAYER                                                         │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐    │
│  │Temp/Humid│ │Occupancy │ │Energy    │ │Air       │ │Vibration │    │
│  │Sensors   │ │Counters  │ │Meters    │ │Quality   │ │Sensors   │    │
│  │(BLE/WiFi)│ │(PIR/IR)  │ │(Modbus)  │ │(CO₂/VOC) │ │(IIoT)   │    │
│  └────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬─────┘    │
│       │            │            │            │            │            │
│  ─────┼────────────┼────────────┼────────────┼────────────┼──────      │
│       │            │            │            │            │            │
│  GATEWAY LAYER                                                          │
│  ┌────┴────────────┴────────────┴────────────┴────────────┴─────┐      │
│  │              IoT Gateway / BMS Controller                     │      │
│  │    (Collects, normalizes, buffers sensor data)                │      │
│  │    Protocols: MQTT, BACnet, Modbus, OPC-UA, REST API          │      │
│  └────────────────────────────┬──────────────────────────────────┘      │
│                               │                                         │
│  INTEGRATION LAYER            │                                         │
│  ┌────────────────────────────┼──────────────────────────────────┐      │
│  │                            ▼                                  │      │
│  │  ┌─────────────────────────────────────────────────────────┐ │      │
│  │  │           IoT Data Ingestion Service                     │ │      │
│  │  │                                                          │ │      │
│  │  │  Option A: REST API Endpoint (Push from Gateway)         │ │      │
│  │  │  POST /api/cafm/iot/readings                             │ │      │
│  │  │  { sensorCode, value, timestamp, unit }                  │ │      │
│  │  │                                                          │ │      │
│  │  │  Option B: MQTT Subscriber (Real-time)                   │ │      │
│  │  │  Topic: building/{id}/sensor/{type}/{code}               │ │      │
│  │  │                                                          │ │      │
│  │  │  Option C: Scheduled Pull (Polling)                      │ │      │
│  │  │  Background job polls BMS API every X minutes            │ │      │
│  │  └───────────────────────┬─────────────────────────────────┘ │      │
│  │                          │                                    │      │
│  │  ┌───────────────────────▼─────────────────────────────────┐ │      │
│  │  │           Data Processing Pipeline                       │ │      │
│  │  │                                                          │ │      │
│  │  │  1. Validate & Normalize (unit conversion, range check)  │ │      │
│  │  │  2. Store to CafmSensorReading / CafmMeterReading        │ │      │
│  │  │  3. Update CafmIoTSensor.LastReadingValue/Date           │ │      │
│  │  │  4. Run Fault Detection Rules (CafmFaultDetectionRule)   │ │      │
│  │  │  5. Trigger Alerts / Auto-WO if rules match              │ │      │
│  │  │  6. Push real-time update via SignalR to dashboard        │ │      │
│  │  └─────────────────────────────────────────────────────────┘ │      │
│  └───────────────────────────────────────────────────────────────┘      │
│                                                                         │
│  APPLICATION LAYER                                                      │
│  ┌──────────────────────────────────────────────────────────────┐       │
│  │  ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌──────────┐ │       │
│  │  │ Live       │ │ Historical │ │ Fault      │ │ Auto WO  │ │       │
│  │  │ Dashboard  │ │ Analytics  │ │ Detection  │ │ Creator  │ │       │
│  │  │ (SignalR)  │ │ (ApexChart)│ │ Engine     │ │ (CMMS)   │ │       │
│  │  └────────────┘ └────────────┘ └────────────┘ └──────────┘ │       │
│  └──────────────────────────────────────────────────────────────┘       │
└─────────────────────────────────────────────────────────────────────────┘
```

### IoT Data Flow - Real-Time Dashboard (SignalR)

```
┌─────────────────────────────────────────────────────────────────────────┐
│ IoT Live Monitor                    [Building: HQ ▼] [Auto-Refresh: ON]│
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Live Sensor Feed (SignalR - updates every 30 seconds)             │   │
│ │                                                                   │   │
│ │  Sensor         Type        Value    Status    Trend    Alert     │   │
│ │  ──────────────────────────────────────────────────────────────   │   │
│ │  T-F4-A01       Temp        23.1°C   ✅       ── flat   -       │   │
│ │  T-F4-B01       Temp        22.8°C   ✅       ▼ -0.2    -       │   │
│ │  T-F3-A01       Temp        27.8°C   🔴       ▲ +3.2    ⚠ HIGH │   │
│ │  T-F3-B01       Temp        23.5°C   ✅       ── flat   -       │   │
│ │  H-F3-A01       Humidity    52%      🟡       ▲ +4      ⚠ WARN │   │
│ │  H-F3-B01       Humidity    45%      ✅       ── flat   -       │   │
│ │  O-F3-OPEN      Occupancy   38       ✅       ▲ +5      -       │   │
│ │  AQ-F3-A01      Air Quality 450 ppm  ✅       ▲ +20     -       │   │
│ │  V-F3-AHU01     Vibration   2.8 mm/s 🟡       ▲ +0.8    ⚠ WARN │   │
│ │  EM-HVAC-F3     Energy      8.2 kW   🟡       ▲ +22%    ⚠ WARN │   │
│ │  ──────────────────────────────────────────────────────────────   │   │
│ │  🔴 = Critical (auto WO)  🟡 = Warning  ✅ = Normal              │   │
│ └───────────────────────────────────────────────────────────────────┘   │
│                                                                         │
│ ┌────────────────────────────────┐ ┌──────────────────────────────────┐ │
│ │ Real-Time Gauge Panel          │ │ Correlation View                 │ │
│ │                                │ │                                  │ │
│ │ Temperature     Humidity       │ │ Floor 3 Zone A - Last 6 Hours:  │ │
│ │ ┌──────────┐  ┌──────────┐   │ │                                  │ │
│ │ │    ╱╲    │  │    ╱╲    │   │ │ Temp  ▲ 27.8°C ─────╱           │ │
│ │ │   ╱  ╲   │  │   ╱  ╲   │   │ │       │         ───╱            │ │
│ │ │  ╱ 27.8╲ │  │  ╱ 52% ╲ │   │ │       │  ──────╱               │ │
│ │ │ ╱  ⚠   ╲│  │ ╱  ⚠   ╲│   │ │       └──────────────────►      │ │
│ │ │ 18  24  30│  │ 30  50  70│   │ │ Vibr  ▲ 2.8mm/s ───────╱     │ │
│ │ └──────────┘  └──────────┘   │ │       │          ────╱          │ │
│ │                                │ │       │  ────────╱             │ │
│ │ Air Quality    Occupancy       │ │       └──────────────────►      │ │
│ │ ┌──────────┐  ┌──────────┐   │ │ Energy▲ +22% ──────────╱       │ │
│ │ │    ╱╲    │  │    ╱╲    │   │ │       │         ────╱            │ │
│ │ │   ╱  ╲   │  │   ╱  ╲   │   │ │       │  ───────╱               │ │
│ │ │  ╱ 450 ╲ │  │  ╱ 38  ╲ │   │ │       └──────────────────►      │ │
│ │ │ ╱  ✅  ╲│  │ ╱  ✅  ╲│   │ │                                  │ │
│ │ │ 0  500 1000│ │ 0   25  50│   │ │ 🤖 AI: Temp, vibration, and    │ │
│ │ └──────────┘  └──────────┘   │ │ energy all rising together.     │ │
│ │                                │ │ 92% match with "compressor      │ │
│ │ Last Update: 3 sec ago 🟢    │ │ bearing failure" pattern.        │ │
│ └────────────────────────────────┘ └──────────────────────────────────┘ │
│                                                                         │
│ ┌───────────────────────────────────────────────────────────────────┐   │
│ │ Fault Detection Log (Last 24 Hours)                               │   │
│ ├──────────┬──────────┬─────────────────────┬───────────┬───────────┤   │
│ │ Time     │ Rule     │ Description         │ Severity  │ Action    │   │
│ ├──────────┼──────────┼─────────────────────┼───────────┼───────────┤   │
│ │ 10:15 AM │ FD-003   │ Temp > 26°C > 30min │ 🔴 High   │ WO #347  │   │
│ │ 09:45 AM │ FD-007   │ Vibration +15% base │ 🟡 Medium │ Alert     │   │
│ │ 09:30 AM │ FD-012   │ Energy +22% on HVAC │ 🟡 Medium │ Alert     │   │
│ │ 08:00 AM │ FD-001   │ Sensor T-F3-A01 lag │ 🟡 Medium │ Logged    │   │
│ │ Yesterday │ FD-015  │ After-hrs light F5  │ 🔵 Low    │ Report    │   │
│ └──────────┴──────────┴─────────────────────┴───────────┴───────────┘   │
└─────────────────────────────────────────────────────────────────────────┘
```

### IoT Integration Implementation Plan

```
┌─────────────────────────────────────────────────────────────────────────┐
│                   IoT IMPLEMENTATION PHASES                              │
├─────────────────────────────────────────────────────────────────────────┤
│                                                                         │
│ PHASE 1: Manual + API (Week 1-4)                                       │
│ ├── Manual meter readings via web form                                  │
│ ├── CSV/Excel import for bulk sensor data                              │
│ ├── REST API endpoint for gateway push:                                │
│ │   POST /api/services/app/cafmIoT/IngestSensorData                   │
│ │   {                                                                   │
│ │     "sensorCode": "T-F3-A01",                                       │
│ │     "value": 27.8,                                                   │
│ │     "unit": "°C",                                                    │
│ │     "timestamp": "2026-03-08T10:15:00Z"                              │
│ │   }                                                                   │
│ ├── Basic fault detection rules (threshold-based)                      │
│ ├── Email/SignalR notifications for alerts                             │
│ └── Dashboard with manual refresh                                       │
│                                                                         │
│ PHASE 2: Real-Time (Week 5-8)                                          │
│ ├── SignalR hub for live sensor updates:                                │
│ │   CafmIoTHub.cs                                                      │
│ │   - SendSensorUpdate(sensorCode, value, timestamp)                   │
│ │   - SendAlert(alertType, sensorCode, message)                        │
│ │   - SendBuildingStatus(buildingId, statusData)                       │
│ ├── Live dashboard with auto-updating gauges                           │
│ ├── Real-time floor map with sensor overlays                           │
│ ├── Background job: SensorDataAggregationJob (hourly rollups)          │
│ ├── Background job: FaultDetectionJob (every 5 min)                    │
│ └── Auto work order creation from fault rules                          │
│                                                                         │
│ PHASE 3: MQTT + Advanced (Week 9-12)                                   │
│ ├── MQTT broker integration (optional - for high-frequency sensors)    │
│ │   - MQTTnet library for .NET                                         │
│ │   - Topic structure: cafm/{tenantId}/bldg/{id}/sensor/{type}/{code} │
│ ├── BACnet/Modbus gateway adapter (for BMS systems)                    │
│ ├── Data retention policies (raw: 30 days, hourly: 1 year, daily: 5yr)│
│ ├── Virtual meter calculations (parent = sum of child meters)          │
│ ├── Weather API correlation (temperature-adjusted energy baselines)    │
│ └── Advanced analytics: pattern detection, correlation analysis        │
│                                                                         │
│ PHASE 4: AI + Predictive (Week 13-16)                                  │
│ ├── ML.NET anomaly detection model training                            │
│ ├── Predictive maintenance scoring engine                              │
│ ├── Energy forecasting model                                           │
│ ├── Occupancy prediction for space optimization                        │
│ └── AI recommendation engine (energy, space, maintenance)              │
└─────────────────────────────────────────────────────────────────────────┘
```

### IoT Entities (Additional - Add to Round 5+)

**Entity 20: CafmIoTAlert**
```
Entity Name: CafmIoTAlert
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmFaultDetectionRuleId (int, required) → FK to CafmFaultDetectionRule
- CafmIoTSensorId (int?, optional) → FK to CafmIoTSensor
- CafmEnergyMeterId (int?, optional) → FK to CafmEnergyMeter
- CafmBuildingId (int?, optional) → FK to CafmBuilding
- AlertTime (DateTime, required)
- TriggerValue (decimal?, optional)
- ThresholdValue (decimal?, optional)
- Severity (int?, optional) → 1=Low,2=Medium,3=High,4=Critical
- AlertStatus (int?, optional) → 1=Active,2=Acknowledged,3=Resolved,4=Dismissed
- AcknowledgedByUserId (long?, optional) → FK to AbpUsers
- AcknowledgedDate (DateTime?, optional)
- ResolvedDate (DateTime?, optional)
- WorkOrderId (int?, optional) → FK to CmmsWorkOrder (cross-module)
- Notes (string, optional, maxlen 1000)
```

**Entity 21: CafmAIRecommendation**
```
Entity Name: CafmAIRecommendation
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- RecommendationType (int?, optional) → 1=Energy,2=Space,3=Maintenance,4=Cost,5=Safety,6=Sustainability
- Title (string, required, maxlen 256)
- TitleAr (string, optional, maxlen 256)
- Description (string, optional, maxlen 2000)
- CafmBuildingId (int?, optional) → FK to CafmBuilding
- AffectedEntityType (string, optional, maxlen 100) → "Sensor","Meter","Space","Asset"
- AffectedEntityId (int?, optional)
- EstimatedSavingsMonthly (decimal?, optional)
- EstimatedCost (decimal?, optional)
- PaybackMonths (int?, optional)
- ConfidencePercent (int?, optional) → 0-100
- DataSourcesSummary (string, optional, maxlen 1000) → JSON list of data sources used
- Status (int?, optional) → 1=Pending,2=Accepted,3=Implemented,4=Dismissed,5=Expired
- ImplementedDate (DateTime?, optional)
- ActualSavingsMonthly (decimal?, optional) → tracked after implementation
```

**Entity 22: CafmIoTDataAggregation**
```
Entity Name: CafmIoTDataAggregation
Base Class: FullAuditedEntity
Multi-Tenant: Yes

Properties:
- CafmIoTSensorId (int?, optional) → FK to CafmIoTSensor
- CafmEnergyMeterId (int?, optional) → FK to CafmEnergyMeter
- AggregationPeriod (int, required) → 1=Hourly,2=Daily,3=Weekly,4=Monthly
- PeriodStart (DateTime, required)
- PeriodEnd (DateTime, required)
- MinValue (decimal?, optional)
- MaxValue (decimal?, optional)
- AvgValue (decimal?, optional)
- SumValue (decimal?, optional)
- ReadingCount (int?, optional)
- AnomalyCount (int?, optional)
```

---

## Part 11: AI + IoT Entity Summary (Updated)

### Complete Entity Count

| Module | New Entities | Shared Entities |
|--------|-------------|----------------|
| CMMS (existing plan) | 15 | 4 (Location, Equipment, Vendor, AssetType) |
| CAFM (original) | 19 | Same 4 shared |
| CAFM AI + IoT (new) | 3 (Alert, Recommendation, Aggregation) | - |
| **Total CAFM** | **22** | **4 shared** |
| **Grand Total (CMMS + CAFM)** | **37 new entities** | **4 shared enhanced** |

### Updated Round 5+ for AI/IoT Entities

| Round | Entity | FK Dependencies |
|-------|--------|----------------|
| 5 | CafmFaultDetectionRule | CafmIoTSensor, CafmEnergyMeter, CafmBuilding |
| 5 | CafmIoTAlert | CafmFaultDetectionRule, CafmIoTSensor, CafmEnergyMeter |
| 5 | CafmAIRecommendation | CafmBuilding |
| 5 | CafmIoTDataAggregation | CafmIoTSensor, CafmEnergyMeter |

### Backend Services for AI + IoT

```csharp
// New Application Services needed:

// 1. IoT Data Ingestion
ICafmIoTAppService
├── IngestSensorData(IngestSensorDataInput input)     // REST API for gateways
├── IngestBulkReadings(List<SensorReadingDto> readings) // Batch import
├── GetLiveSensorData(int buildingId)                  // SignalR feed
├── GetSensorHistory(int sensorId, DateTime from, DateTime to)
└── GetAggregatedData(int sensorId, AggregationPeriod period)

// 2. Fault Detection Engine
ICafmFaultDetectionAppService
├── EvaluateRules(int buildingId)                      // Called by background job
├── CreateRule(CreateFaultDetectionRuleInput input)
├── GetActiveAlerts(int? buildingId)
├── AcknowledgeAlert(int alertId)
└── ResolveAlert(int alertId, string notes)

// 3. AI Recommendation Engine
ICafmAIAppService
├── GenerateEnergyInsights(int buildingId)             // Rule-based analysis
├── GenerateSpaceRecommendations(int buildingId)       // Utilization analysis
├── GenerateMaintenancePredictions(int? assetId)       // Predictive scoring
├── GetActiveRecommendations(int? buildingId)
├── AcceptRecommendation(int recommendationId)
├── DismissRecommendation(int recommendationId)
└── TrackImplementationResults(int recommendationId)

// 4. Energy Analytics
ICafmEnergyAnalyticsAppService
├── GetConsumptionSummary(int buildingId, DateTime from, DateTime to)
├── GetConsumptionByCategory(int buildingId)            // HVAC, Lighting, etc.
├── GetEnergyForecast(int buildingId, int daysAhead)
├── GetAnomalies(int buildingId, DateTime from, DateTime to)
├── GetCarbonFootprint(int buildingId, DateTime from, DateTime to)
├── GetBenchmarkComparison(int buildingId)              // vs portfolio avg
└── GetESGReport(int? buildingId, int year, int quarter)
```

### Background Jobs for AI + IoT

```csharp
// Background Jobs (ABP BackgroundJob):

// 1. Runs every 5 minutes
CafmFaultDetectionJob
├── Reads latest sensor readings
├── Evaluates all active CafmFaultDetectionRules
├── Creates CafmIoTAlert if rule triggered
├── Auto-creates CMMS Work Order if ActionType = CreateWO or AlertAndWO
├── Sends SignalR notification to dashboard
└── Sends email/push notification to assigned FM users

// 2. Runs every hour
CafmDataAggregationJob
├── Aggregates raw sensor readings into hourly buckets
├── Calculates min, max, avg, sum per sensor per hour
├── Stores in CafmIoTDataAggregation
├── Cleans up raw data older than retention period
└── Updates CafmEnergyMeter consumption calculations

// 3. Runs daily at midnight
CafmAIRecommendationJob
├── Analyzes energy consumption patterns (last 30 days)
├── Analyzes space utilization data (last 90 days)
├── Runs predictive maintenance scoring for all monitored assets
├── Generates new CafmAIRecommendation records
├── Expires old recommendations no longer relevant
└── Calculates ROI for implemented recommendations

// 4. Runs daily
CafmLeaseAlertJob
├── Checks lease expiry dates vs notice periods
├── Sends alerts for leases expiring within notice period
├── Updates lease status (Active → Expiring)
└── Creates risk register entry for expiring high-value leases

// 5. Runs weekly
CafmESGReportJob
├── Calculates carbon footprint from energy consumption
├── Compiles water usage, waste metrics
├── Generates sustainability scorecard
└── Flags deviations from ESG targets
```

### SignalR Hub Design

```csharp
// CafmIoTHub.cs
public class CafmIoTHub : Hub
{
    // Client joins building-specific group for real-time updates
    public async Task JoinBuildingGroup(int buildingId)

    // Server pushes sensor update to all connected clients watching this building
    public async Task SendSensorUpdate(int buildingId, SensorUpdateDto data)
    // data = { sensorCode, sensorType, value, unit, status, timestamp }

    // Server pushes alert when fault detection triggers
    public async Task SendAlert(int buildingId, IoTAlertDto alert)
    // alert = { alertId, severity, sensorCode, message, suggestedAction }

    // Server pushes building-level status summary
    public async Task SendBuildingStatus(int buildingId, BuildingStatusDto status)
    // status = { avgTemp, avgHumidity, totalOccupancy, energyNow, alertCount }

    // Server pushes AI recommendation
    public async Task SendAIInsight(int buildingId, AIRecommendationDto insight)
}

// Frontend (JavaScript):
// var cafmIoTConnection = new signalR.HubConnectionBuilder()
//     .withUrl("/signalr-cafmIoT")
//     .build();
//
// cafmIoTConnection.on("SendSensorUpdate", function(data) {
//     updateSensorGauge(data.sensorCode, data.value);
//     updateSensorTable(data);
// });
//
// cafmIoTConnection.on("SendAlert", function(alert) {
//     showAlertNotification(alert);
//     addToAlertLog(alert);
//     if (alert.severity >= 3) playAlertSound();
// });
```

---

## Part 12: Updated Implementation Roadmap (with AI + IoT)

### Complete Phase Plan

| Phase | Focus | Duration | Key Deliverables |
|-------|-------|----------|-----------------|
| **Phase 1** | Foundation | 4 weeks | Buildings, Floors, Spaces, Dashboard skeleton |
| **Phase 2** | Lease & Contracts | 3 weeks | Lease CRUD, Contract SLA, Payment tracking |
| **Phase 3** | Visitor & Booking | 3 weeks | Visitor flow, Room booking, Badge printing |
| **Phase 4** | IoT Foundation | 4 weeks | Sensors, Meters, REST API, Manual readings |
| **Phase 5** | IoT Real-Time | 3 weeks | SignalR live dashboard, Fault detection rules |
| **Phase 6** | Energy & ESG | 3 weeks | Energy analytics, Carbon tracking, ESG reports |
| **Phase 7** | AI Engine | 4 weeks | Predictive scoring, Recommendations, Chat bot |
| **Phase 8** | Soft Services & Moves | 3 weeks | Service scheduling, Move management |
| **Phase 9** | Integration | 3 weeks | CMMS bridge, Auto-WO, Portfolio analytics |
| **Phase 10** | Polish & Mobile | 2 weeks | Arabic/RTL, Mobile responsive, Performance |
| **Total** | | **~32 weeks** | **Full CAFM + AI + IoT** |

### Priority Matrix

```
                    HIGH BUSINESS VALUE
                         │
            Phase 1      │    Phase 4-5
            (Foundation) │    (IoT Real-Time)
                         │
                         │    Phase 7
            Phase 2      │    (AI Engine)
            (Leases)     │
LOW EFFORT ──────────────┼──────────────── HIGH EFFORT
                         │
            Phase 3      │    Phase 6
            (Visitors)   │    (Energy/ESG)
                         │
            Phase 8      │    Phase 9
            (Services)   │    (Integration)
                         │
                    LOW BUSINESS VALUE
```

**Recommended Start Order:** Phase 1 → 2 → 4 → 5 → 3 → 7 → 6 → 8 → 9 → 10
