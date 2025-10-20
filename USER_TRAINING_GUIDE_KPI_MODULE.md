# 📚 KPI Module - User Training Guide

**Version:** 2.0
**Date:** October 19, 2025
**For:** End Users, KPI Managers, Administrators

---

## 📋 Table of Contents

1. [Introduction](#introduction)
2. [Getting Started](#getting-started)
3. [Creating Your First KPI](#creating-your-first-kpi)
4. [Using the Formula Builder](#using-the-formula-builder)
5. [Understanding the Dependency Graph](#understanding-the-dependency-graph)
6. [Setting Up Alerts](#setting-up-alerts)
7. [Viewing Trend Charts](#viewing-trend-charts)
8. [Monitoring KPI Health](#monitoring-kpi-health)
9. [Best Practices](#best-practices)
10. [Troubleshooting](#troubleshooting)
11. [FAQs](#faqs)

---

## 🎯 Introduction

Welcome to the KPI (Key Performance Indicator) Management Module! This guide will help you:

- ✅ Create and manage KPIs
- ✅ Build complex formulas easily
- ✅ Set up automatic alerts
- ✅ Visualize trends and dependencies
- ✅ Monitor overall KPI health

### What's New in Version 2.0?

🎉 **Major Improvements:**
- **70-90% faster** calculations
- **Real-time progress** indicators
- **Formula builder** with autocomplete
- **Visual dependency** graphs
- **Smart alerts** via email/SMS
- **Historical trend** charts

---

## 🚀 Getting Started

### Accessing the KPI Module

1. Log in to the GRC Application
2. Navigate to **Administration** → **KPIs**
3. You'll see the KPI Management dashboard

### User Interface Overview

```
┌─────────────────────────────────────────────────┐
│  KPI Management                       [+ New]   │
├─────────────────────────────────────────────────┤
│  Search: [____________]     Filters: [v]        │
├─────────────────────────────────────────────────┤
│  KPI Name    │  Current  │  Target  │  Status  │
│  Sales       │  $125K    │  $100K   │  🟢 Good │
│  Quality     │    92%    │    95%   │  🟡 Warn │
│  Efficiency  │    78%    │    80%   │  🔴 Low  │
└─────────────────────────────────────────────────┘
```

### Permission Levels

| Permission | Can Do |
|-----------|--------|
| **View** | See KPIs and reports |
| **Create** | Add new KPIs |
| **Edit** | Modify existing KPIs |
| **Delete** | Remove KPIs |
| **Admin** | Full access + alerts setup |

---

## 📝 Creating Your First KPI

### Step-by-Step Guide

#### Step 1: Click "Create New KPI"

Click the **+ Create New KPI** button in the top right.

#### Step 2: Fill in Basic Information

```
KPI Name: *           [Monthly Sales Revenue          ]
Description:          [Total sales revenue per month  ]
Category:             [Financial ▼]
Organizational Unit:  [Sales Department ▼]
```

**Tips:**
- Use clear, descriptive names
- Include units in the name (e.g., "Sales Revenue ($)")
- Add helpful descriptions for others

#### Step 3: Set Calculation Method

Choose how your KPI is calculated:

**Option A: Manual Entry**
- You or team members enter values manually
- Good for: Survey scores, manual counts, external data

**Option B: Formula-Based**
- Automatically calculated from other KPIs
- Good for: Ratios, percentages, derived metrics

#### Step 4: Configure Target & Thresholds

```
Target Value:     [100000]  (What you're aiming for)
Direction:        [⬆ Higher is Better ▼]

Thresholds:
  🟢 Excellent:   >= 110%  of target
  🟢 Good:        >= 100%  of target
  🟡 Warning:     >= 80%   of target
  🔴 Critical:    < 80%    of target
```

#### Step 5: Set Frequency

```
Calculation Frequency:  [Monthly ▼]

Options:
  • Daily    - Updated every day
  • Weekly   - Updated every week
  • Monthly  - Updated every month
  • Quarterly- Updated every quarter
  • Yearly   - Updated every year
```

#### Step 6: Assign Owner

```
Assigned To:  [John Smith ▼]
```

The assigned person is responsible for:
- Entering data (if manual)
- Monitoring performance
- Responding to alerts

#### Step 7: Save

Click **Save** to create your KPI!

---

## 🧮 Using the Formula Builder

### When to Use Formulas?

Use formulas when your KPI is calculated from other KPIs:

**Examples:**
- **Profit Margin** = (Revenue - Costs) / Revenue × 100
- **Customer Satisfaction** = (Positive Surveys / Total Surveys) × 100
- **Efficiency** = Actual Output / Target Output × 100

### Opening the Formula Builder

1. When creating/editing a KPI, find the **Formula** field
2. Click the **📐 Formula Builder** button
3. The builder will open

### Formula Builder Interface

```
┌────────────────────────────────────────────────┐
│  Formula Builder                               │
├────────────────────────────────────────────────┤
│  [Type formula here... Type '[' for KPIs    ] │
│                                                 │
│  Quick Insert:                                  │
│  [+ Add] [- Sub] [× Mul] [÷ Div] [(  )] [#]   │
│                                                 │
│  ✅ Formula is valid                            │
└────────────────────────────────────────────────┘
```

### How to Build a Formula

#### Method 1: Autocomplete (Recommended)

1. **Type `[`** - A dropdown will appear with all available KPIs
2. **Start typing** - The list filters as you type
3. **Select a KPI** - Click or press Enter
4. **Add operators** - Use the quick insert buttons or type +, -, *, /

**Example:**
```
Type: [
See:  [Revenue]
      [Costs]
      [Profit]

Select: Revenue
Type: -
Type: [
Select: Costs
```

Result: `[Revenue] - [Costs]`

#### Method 2: Quick Insert Buttons

1. **Click KPI List** button - See all available KPIs
2. **Click a KPI** - It's inserted at cursor position
3. **Click operator buttons** - +, -, *, /
4. **Click parentheses** - For grouping

### Formula Examples

#### Example 1: Profit Margin Percentage
```
Formula: ([Revenue] - [Costs]) / [Revenue] * 100
Result:  If Revenue=$150K, Costs=$100K → 33.33%
```

#### Example 2: Overall Customer Satisfaction
```
Formula: ([Positive Reviews] + [Neutral Reviews] * 0.5) / [Total Reviews] * 100
Result:  Weighted average satisfaction score
```

#### Example 3: Employee Efficiency
```
Formula: [Units Produced] / [Hours Worked]
Result:  Units per hour productivity metric
```

### Validation

The formula builder validates in real-time:

✅ **Green Checkmark** - Formula is valid
```
✅ Formula is valid
```

❌ **Red Errors** - Problems detected
```
❌ Formula Errors:
  • Unknown KPI: Revenu (Did you mean "Revenue"?)
  • Unbalanced brackets: 3 open, 2 close
```

**Common Errors:**
- Misspelled KPI names → Use autocomplete!
- Unbalanced brackets → Count your `[` and `]`
- Invalid characters → Only use +, -, *, /, (, ), numbers, [KPI Names]

### Testing Your Formula

1. Click **Preview** button
2. See calculated result with current KPI values
3. Verify it makes sense

---

## 🕸️ Understanding the Dependency Graph

### What is the Dependency Graph?

A visual map showing how your KPIs relate to each other.

**Example:**
```
          [Revenue]
              ↓
        [Profit Margin] ←── [Costs]
              ↓
      [Company Score]
```

### Opening the Graph

1. Go to KPI Management page
2. Click **View Dependencies** button
3. Interactive graph appears

### Reading the Graph

**Node Colors:**
- 🟢 **Green Circle** - Regular KPI (manual entry)
- 🔵 **Blue Circle** - Formula KPI (calculated)
- 🔴 **Red Circle** - Circular dependency (ERROR!)

**Arrows:**
- Show which KPIs depend on others
- Direction: Parent → Dependent

### Interacting with the Graph

#### Zoom & Pan
- **Mouse Wheel** - Zoom in/out
- **Click & Drag background** - Pan around
- **Pinch** (touchscreen) - Zoom

#### Move Nodes
- **Click & Drag a node** - Reposition it
- Useful for untangling complex graphs

#### Click a Node
- Shows KPI details:
  - Name, Description
  - Current value
  - Formula (if applicable)
  - Number of dependencies

#### Detect Circular Dependencies

**What's a circular dependency?**
```
Bad Example:
  KPI A depends on KPI B
  KPI B depends on KPI C
  KPI C depends on KPI A  ← CIRCULAR!
```

**How to detect:**
1. Click **Detect Circular Dependencies** button
2. Red nodes will pulse
3. Fix by breaking the circle

### Exporting the Graph

Click **Export** button → Choose format:
- **PNG** - Image file
- **PDF** - Print-ready document
- **SVG** - Vector graphic (for editing)

**Use cases:**
- Documentation
- Presentations
- Audit reports

---

## 🔔 Setting Up Alerts

### What Are KPI Alerts?

Automatic notifications when KPIs cross thresholds.

**Example:**
- Sales drop below $50K → Send email to Sales Manager
- Quality falls below 90% → Send SMS to QA Director

### Creating an Alert Rule

#### Step 1: Open KPI Settings

1. Click **Edit** on a KPI
2. Navigate to **Alerts** tab
3. Click **+ Add Alert Rule**

#### Step 2: Name Your Rule

```
Rule Name: [Critical Sales Drop Alert]
```

#### Step 3: Set Condition

```
Trigger when value is:
  [Less Than ▼] [50000]
```

**Condition Types:**
- **Greater Than** - Value exceeds threshold
- **Less Than** - Value drops below threshold
- **Equals** - Value matches exactly
- **Between** - Value within range
- **Percentage Change** - Change by X% from previous period

**Examples:**
```
Sales > $100,000
Quality < 90%
Defects == 0
Temperature between 18°C and 22°C
Revenue decreased by 20%
```

#### Step 4: Set Severity

```
Severity: [🔴 Critical ▼]
```

- **Info** 🔵 - Informational only
- **Warning** 🟡 - Needs attention soon
- **Critical** 🔴 - Urgent action required

#### Step 5: Choose Notification Channels

```
☑ Email
☑ SMS
☐ Push Notification

Email Recipients:
[sales-manager@company.com, ceo@company.com]

☑ Also notify KPI assigned user
☑ Notify organization unit members
```

#### Step 6: Advanced Settings

```
Cooldown Period:  [60] minutes
  (Don't send duplicate alerts for 60 min)

Escalation Time:  [30] minutes
  If not acknowledged in 30 min, escalate to:
  [Director of Sales ▼]
```

**Cooldown** prevents alert spam:
- Without: 100 alerts in 1 hour! 😱
- With 60-min cooldown: 1 alert, wait 60 min, then 1 more

**Escalation** ensures action:
- Alert sent at 10:00 AM
- Not acknowledged by 10:30 AM
- Automatically escalates to supervisor

#### Step 7: Message Template

```
Message:
[{KPIName} has dropped to {Value}, below the critical threshold of {Threshold}. Immediate action required!]
```

**Available placeholders:**
- `{KPIName}` - Name of the KPI
- `{Value}` - Current value
- `{Threshold}` - Threshold that was breached
- `{Date}` - Current date
- `{Time}` - Current time

**Example result:**
```
Sales Revenue has dropped to $45,000, below the critical
threshold of $50,000. Immediate action required!
```

### Managing Alerts

#### Acknowledging an Alert

When you receive an alert:

1. Click **Acknowledge** link in email/SMS
2. Or go to **Alerts** page
3. Click ✅ **Acknowledge**

This tells the system:
- "I've seen this alert"
- "I'm working on it"
- Stops escalation

#### Resolving an Alert

When the issue is fixed:

1. Go to **Alerts** page
2. Find the alert
3. Click **Resolve**
4. Add resolution notes:
```
Resolution Notes:
[Contacted sales team, implemented new promotion campaign. Sales recovering.]
```

#### Dismissing an Alert

If alert is not relevant:

1. Find the alert
2. Click **Dismiss**
3. No further action taken

---

## 📈 Viewing Trend Charts

### Opening a Trend Chart

1. Go to KPI Management page
2. Click **📊 View Trends** on any KPI
3. Or click **Chart** icon in KPI row

### Understanding the Chart

```
┌────────────────────────────────────────────────┐
│  Sales Revenue - Year Trend          [≡]      │
├────────────────────────────────────────────────┤
│  $150K ┼                              ●        │
│  $100K ┼           ●        ●    ●             │
│   $50K ┼      ●                                │
│      0 ┴─────┬─────┬─────┬─────┬─────┬─────   │
│           2020   2021   2022   2023   2024     │
│                                                 │
│  ● Actual  ─ Target                            │
└────────────────────────────────────────────────┘
```

**Elements:**
- **Blue Line/Points** - Actual values
- **Green Dotted Line** - Target values
- **Red/Orange/Green zones** - Performance zones

### Drill-Down Feature

Click on any data point to drill down:

```
Year → Quarter → Month → Week → Day
```

**Example:**
1. Click on **2024** → See 4 quarters (Q1, Q2, Q3, Q4)
2. Click on **Q3** → See 3 months (Jul, Aug, Sep)
3. Click on **September** → See 4-5 weeks
4. Click on **Week 2** → See 7 days

### Breadcrumb Navigation

At the top of the chart:
```
Year > Quarter > Month > Week
  ↑ Click to go back up
```

### Changing Chart Type

Click the **Chart Type** dropdown:
- **Line** - Show trends over time (default)
- **Column** - Compare periods
- **Area** - Show cumulative effect
- **Gauge** - Current value vs target

### Comparing KPIs

1. Click **Compare** button
2. Select another KPI
3. Both appear on same chart

**Useful for:**
- Revenue vs Costs
- Quality vs Quantity
- Actual vs Budget

### Exporting Charts

Click **Export** button → Choose:
- **PNG** - Image
- **PDF** - Print-ready
- **CSV** - Raw data (Excel)
- **Excel** - Formatted spreadsheet

---

## 🏥 Monitoring KPI Health

### Accessing the Health Dashboard

1. Go to **KPI Management**
2. Click **Health Dashboard** button (top right)
3. Overview appears

### Dashboard Widgets

#### 1. Overall Health Score

```
┌──────────────────┐
│  Health Score    │
│                  │
│      87%         │
│   ────────●──    │
│  0%        100%  │
│                  │
│  🟢 Good Health  │
└──────────────────┘
```

**Score Breakdown:**
- **90-100%** 🟢 - Excellent health
- **70-89%** 🟡 - Good, minor issues
- **50-69%** 🟠 - Fair, needs attention
- **0-49%** 🔴 - Poor, urgent action needed

**Factors:**
- KPIs with recent data
- Formula KPIs without errors
- Active alert rules
- Data quality

#### 2. KPI Statistics

```
Total KPIs:      125
Active KPIs:     112
Formula KPIs:     45
Manual KPIs:      67
```

#### 3. Performance Metrics

```
Avg Calculation Time:  75ms  (↓ 85% faster!)
Cache Hit Ratio:      85.5%
Database Queries:       50   (↓ 95% reduction!)
```

#### 4. Top Performers

```
KPI Name          | Current | Target | Performance
──────────────────┼─────────┼────────┼────────────
Customer Sat.     |   98%   |  95%   |  103% 🟢
Sales Revenue     | $125K   | $100K  |  125% 🟢
Product Quality   |   94%   |  90%   |  104% 🟢
```

#### 5. Bottom Performers

```
KPI Name          | Current | Target | Performance
──────────────────┼─────────┼────────┼────────────
Employee Turnover |   15%   |  8%    |   53% 🔴
Defect Rate       |  5.2%   |  2%    |   38% 🔴
Customer Wait Time|  12min  |  5min  |   42% 🔴
```

#### 6. Recent Activity

```
✓ Sales Revenue calculated (10:30 AM)
✓ Quality Score calculated (10:25 AM)
⚠ Alert: Inventory Low (10:15 AM)
✓ Customer Satisfaction updated (10:00 AM)
```

### Taking Action from the Dashboard

**If health score is low:**

1. **Check Bottom Performers** - Focus on worst KPIs first
2. **Review Active Alerts** - Address urgent issues
3. **Verify Data Quality** - Ensure recent updates
4. **Fix Broken Formulas** - Check dependency errors

---

## 💡 Best Practices

### KPI Naming Conventions

**Good Names:**
- ✅ "Monthly Sales Revenue ($)"
- ✅ "Customer Satisfaction Score (%)"
- ✅ "Production Efficiency (units/hour)"

**Bad Names:**
- ❌ "KPI1" (not descriptive)
- ❌ "Sales" (too vague, no unit)
- ❌ "The total amount of money from sales" (too long)

**Tips:**
- Use consistent terminology
- Include units
- Keep it concise (< 50 characters)

### Setting Realistic Targets

**SMART Targets:**
- **S**pecific - Clear, unambiguous
- **M**easurable - Quantifiable
- **A**chievable - Realistic
- **R**elevant - Aligned with goals
- **T**ime-bound - Has a deadline

**Example:**
```
❌ Bad:  "Increase sales"
✅ Good: "Increase monthly sales to $100,000 by Q4 2025"
```

### Formula Best Practices

1. **Keep Formulas Simple**
   - Max 3-4 KPI references
   - Break complex formulas into multiple KPIs

2. **Avoid Circular Dependencies**
   - KPI A shouldn't depend on KPI B if KPI B depends on KPI A

3. **Document Formulas**
   - Add clear descriptions
   - Explain the business logic

4. **Test Formulas**
   - Use preview feature
   - Verify with manual calculation

### Alert Best Practices

1. **Don't Over-Alert**
   - Too many alerts = ignored alerts
   - Use appropriate severity levels
   - Set reasonable cooldown periods

2. **Target the Right People**
   - Send to those who can act
   - Don't spam everyone

3. **Use Escalation Wisely**
   - Only for truly critical issues
   - Set reasonable escalation times (30-60 min)

4. **Review Alert History**
   - Monthly check: Are alerts useful?
   - Adjust thresholds if too sensitive/insensitive

### Data Entry Best Practices

1. **Enter Data Promptly**
   - Don't wait until month-end
   - Regular updates = better trends

2. **Verify Before Submitting**
   - Double-check numbers
   - Typos affect formulas!

3. **Add Notes When Needed**
   - Explain unusual values
   - Document special circumstances

---

## 🔧 Troubleshooting

### Common Issues & Solutions

#### Issue: Formula not calculating

**Symptoms:**
- Formula KPI shows 0 or blank
- Error message in logs

**Solutions:**
1. **Check dependencies** - Are all referenced KPIs active?
2. **Verify KPI names** - Must match exactly (use autocomplete!)
3. **Check for circular dependencies** - Use dependency graph
4. **Review formula syntax** - Use formula builder validation

#### Issue: Not receiving alerts

**Symptoms:**
- Alert rule configured but no emails/SMS

**Solutions:**
1. **Verify email address** - Check for typos
2. **Check spam folder** - Alerts may be filtered
3. **Confirm rule is active** - Toggle should be ON
4. **Check cooldown period** - May be in cooldown
5. **Verify threshold** - Is value actually crossing threshold?

#### Issue: Slow performance

**Symptoms:**
- Charts loading slowly
- Calculations taking long

**Solutions:**
1. **Clear browser cache** - Ctrl+F5 to refresh
2. **Check date range** - Smaller ranges load faster
3. **Report to admin** - May need to rebuild indexes

#### Issue: Can't see a KPI

**Symptoms:**
- KPI exists but not visible to you

**Solutions:**
1. **Check permissions** - Ask admin for access
2. **Verify organization unit** - May be in different unit
3. **Check filters** - Clear all filters

#### Issue: Trend chart shows no data

**Symptoms:**
- Chart is empty

**Solutions:**
1. **Verify date range** - Expand range
2. **Check data exists** - Go to KPI details
3. **Refresh the page** - May be a loading issue

---

## ❓ FAQs

### General Questions

**Q: How often are KPIs calculated?**
A: Depends on the KPI's frequency setting (Daily, Weekly, Monthly, etc.). Formula KPIs calculate automatically when dependencies update.

**Q: Can I edit a KPI after creating it?**
A: Yes! Click the Edit button. Note: Changing formulas may affect historical data.

**Q: What happens if I delete a KPI?**
A: The KPI and all its historical data are deleted. If other KPIs depend on it, their formulas will break. Check dependencies first!

**Q: Can multiple people edit the same KPI?**
A: Only one person can edit at a time. The system prevents conflicts.

### Formula Questions

**Q: Can formulas use external data?**
A: Not directly. Create a manual-entry KPI for external data, then reference it in formulas.

**Q: What math operations are supported?**
A: Currently: +, -, *, /, ( ). Advanced functions (SUM, AVG, etc.) coming soon!

**Q: How many KPIs can I reference in a formula?**
A: No hard limit, but keep it reasonable (< 10) for readability.

**Q: What if a referenced KPI has no data?**
A: The formula will use 0 or the last known value, depending on configuration.

### Alert Questions

**Q: Can I set up alerts for multiple KPIs at once?**
A: Not yet. Create alert rules for each KPI individually.

**Q: How quickly are alerts sent?**
A: Usually within 1-5 minutes of threshold breach.

**Q: Can I snooze an alert?**
A: Yes, acknowledge it to stop escalation. It won't alert again during cooldown period.

**Q: What's the difference between Acknowledge and Resolve?**
A: **Acknowledge** = "I've seen it, working on it"
   **Resolve** = "Issue is fixed, close the alert"

### Chart Questions

**Q: Can I download chart data to Excel?**
A: Yes! Click Export → Excel.

**Q: How far back does historical data go?**
A: Depends on when the KPI was created. Usually unlimited history.

**Q: Can I add my own annotations to charts?**
A: Yes, click "Add Annotation" and mark significant events.

---

## 📞 Getting Help

### Support Resources

**Documentation:**
- User Guide: This document
- Technical Guide: For administrators
- Video Tutorials: Coming soon!

**Support Channels:**
- **Email:** support@grc.company.com
- **Phone:** (555) 123-4567
- **Chat:** Click help icon (?) in bottom right

**Training Sessions:**
- Monthly webinars: First Tuesday, 2 PM
- On-demand videos: help.grc.company.com
- One-on-one training: Contact your manager

---

## 🎓 Quick Reference Card

### Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Create new KPI | Ctrl+N |
| Search KPIs | Ctrl+F |
| Save changes | Ctrl+S |
| Cancel/Close | Esc |
| Help | F1 |

### Icon Legend

| Icon | Meaning |
|------|---------|
| 🟢 | Meeting or exceeding target |
| 🟡 | Warning - near threshold |
| 🔴 | Critical - below threshold |
| 📊 | View trends/charts |
| 🔔 | Alert active |
| 📐 | Formula builder |
| 🕸️ | Dependency graph |
| ⬇ | Export/Download |

---

**End of User Training Guide**

For technical questions, contact your system administrator.
For business questions, contact your KPI manager.

*Last updated: October 19, 2025*
*Version 2.0*
