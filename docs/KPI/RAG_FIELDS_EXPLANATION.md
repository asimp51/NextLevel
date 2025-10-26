# RAG Fields Explanation for KPI Import

## What are RAG Fields?

**RAG** = **Red, Amber, Green** - A traffic light system used to indicate KPI performance status.

Your database uses **4 RAG thresholds** instead of simple "Threshold Start/End":

### Database Fields:
- **RAG01** (`decimal?`) - Red threshold (Poor performance)
- **RAG02** (`decimal?`) - Amber/Yellow low threshold (Warning - below target)
- **RAG03** (`decimal?`) - Amber/Yellow high threshold (Warning - approaching target)
- **RAG04** (`decimal?`) - Green threshold (Good performance/target met)

## How RAG Works

### Example: Revenue KPI with Target = $100,000

```
RAG01 (Red):        $60,000  - Performance < $60K = RED (Poor)
RAG02 (Amber Low):  $75,000  - Performance $60K-$75K = AMBER (Below target)
RAG03 (Amber High): $90,000  - Performance $75K-$90K = AMBER (Approaching target)
RAG04 (Green):      $100,000 - Performance ≥ $100K = GREEN (Target met)
```

### Visual Indicator:
```
│ Red Zone │ Amber Zone │ Amber Zone │ Green Zone │
├──────────┼────────────┼────────────┼────────────┤
0      60K        75K         90K        100K     ∞
      RAG01      RAG02       RAG03      RAG04
```

## Excel Template Headers

### ✅ CORRECT (Now Fixed):
```
KPI Name (*)
Description
Frequency (*)
Metric (*)
Metric Name
Start Value
Target Value (*)
RAG01 (Red)
RAG02 (Amber Low)
RAG03 (Amber High)
RAG04 (Green)
Organization Unit
```

### ❌ WRONG (Previous version):
```
Threshold Start  ← Does NOT exist in database
Threshold End    ← Does NOT exist in database
```

## Import Example

### Excel Row:
| KPI Name | Description | Frequency | Metric | Target | RAG01 | RAG02 | RAG03 | RAG04 |
|----------|-------------|-----------|--------|--------|-------|-------|-------|-------|
| Revenue  | Monthly revenue | 3 | 2 | 100000 | 60000 | 75000 | 90000 | 100000 |

### Result in Database:
```csharp
KPI {
    KPIName = "Revenue",
    Description = "Monthly revenue",
    Frequency = 3,      // Monthly
    Metric = 2,         // $
    TargetValue = 100000,
    RAG01 = 60000,      // Red
    RAG02 = 75000,      // Amber Low
    RAG03 = 90000,      // Amber High
    RAG04 = 100000      // Green
}
```

## Common RAG Patterns

### Pattern 1: Higher is Better (Revenue, Sales, etc.)
```
Target = 100
RAG01 = 50   (Red if < 50)
RAG02 = 70   (Amber if 50-70)
RAG03 = 85   (Amber if 70-85)
RAG04 = 100  (Green if ≥ 100)
```

### Pattern 2: Lower is Better (Costs, Errors, etc.)
```
Target = 10
RAG01 = 50   (Red if > 50)
RAG02 = 30   (Amber if 30-50)
RAG03 = 15   (Amber if 15-30)
RAG04 = 10   (Green if ≤ 10)
```

### Pattern 3: Target Range (Customer Satisfaction 90-100%)
```
Target = 95
RAG01 = 70   (Red if < 70)
RAG02 = 80   (Amber if 70-80)
RAG03 = 90   (Amber if 90-100)
RAG04 = 95   (Green if ≥ 95)
```

## What Changed in the Code

### Before (Wrong):
```csharp
string[] headers = {
    "KPI Name (*)",
    ...
    "Threshold Start",  // ❌ Not in database
    "Threshold End",    // ❌ Not in database
    "Organization Unit"
};
```

### After (Correct):
```csharp
string[] headers = {
    "KPI Name (*)",
    ...
    "RAG01 (Red)",          // ✅ Maps to KPI.RAG01
    "RAG02 (Amber Low)",    // ✅ Maps to KPI.RAG02
    "RAG03 (Amber High)",   // ✅ Maps to KPI.RAG03
    "RAG04 (Green)",        // ✅ Maps to KPI.RAG04
    "Organization Unit"
};
```

## Import Method Updates Needed

You also need to update the `ImportKPIsFromExcel()` method to read these columns correctly:

```csharp
// Get cell values for RAG fields
var rag01Str = row.GetCell(7)?.ToString() ?? "";  // RAG01 (Red)
var rag02Str = row.GetCell(8)?.ToString() ?? "";  // RAG02 (Amber Low)
var rag03Str = row.GetCell(9)?.ToString() ?? "";  // RAG03 (Amber High)
var rag04Str = row.GetCell(10)?.ToString() ?? ""; // RAG04 (Green)

// Parse and assign
kpiDto.RAG01 = decimal.TryParse(rag01Str, out var rag01) ? (decimal?)rag01 : null;
kpiDto.RAG02 = decimal.TryParse(rag02Str, out var rag02) ? (decimal?)rag02 : null;
kpiDto.RAG03 = decimal.TryParse(rag03Str, out var rag03) ? (decimal?)rag03 : null;
kpiDto.RAG04 = decimal.TryParse(rag04Str, out var rag04) ? (decimal?)rag04 : null;
```

## Status

✅ Excel template headers FIXED - now use RAG01-RAG04
✅ Example row updated with correct RAG values
⚠️ ImportKPIsFromExcel() method needs updating to read RAG columns

## Next Steps

1. Update the import method to read columns 7-10 as RAG01-RAG04
2. Test the import with the corrected template
3. Verify RAG values are saved correctly in database

This matches your actual database schema!
