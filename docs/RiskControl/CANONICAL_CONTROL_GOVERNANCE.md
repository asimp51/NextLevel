# Canonical Control Governance - Who Determines the Canonical Control

## Canonical Control Lifecycle

A canonical control doesn't start as a perfect, standardized entry. It matures over time through different hands:

```
WHO TOUCHES IT                    WHAT STATE IT'S IN

Any User (Ahmed,        --------> DRAFT
Sara, etc)                        Born from a user's narration
                                  ShortName: auto-guessed
                                  Category: user-selected or empty
                                  Owner: unassigned
        |
        | User clicked [New] or system auto-created
        v
Risk Coordinator        --------> UNDER REVIEW
(Dept level)                      Validates: is this truly new?
                                  Checks: duplicate of existing?
                                  Suggests: merge or keep?
        |
        | Recommends to GRC Admin
        v
GRC Admin /             --------> APPROVED
Compliance Officer                ShortName: standardized
                                  Category: confirmed
                                  Owner: assigned
                                  Synonyms: populated
        |
        | Published to library
        v
                                  ACTIVE
                                  Available for all users to link
                                  Appears in suggestions
                                  Included in reports
```

---

## Three Distinct Roles

### Role 1: Control Narrator (Any Risk User)

This is Ahmed, Sara, Khalid - the people doing day-to-day risk assessments.

WHAT THEY DO:
- Write control narrations in their own words
- Link their narration to a suggested canonical
- Click [New] when no match exists
- Assess effectiveness per their risk (Q1-Q4)

WHAT THEY DON'T DO:
- Cannot edit another user's canonical control
- Cannot merge or delete canonicals
- Cannot assign control owners
- Cannot modify the synonym dictionary

When they click [New], they give it a quick name. That's all. They go back to their risk work.

### Role 2: Risk Coordinator (Department Level)

Each department or process area has one. This is the person who already reviews risks in the system today.

WHAT THEY DO:
- Review Draft canonicals from their department
- First-pass cleanup: fix obvious typos, naming
- Flag duplicates: "this looks like CC-7"
- Recommend to GRC Admin: approve / merge / reject

WHAT THEY DON'T DO:
- Cannot approve canonicals (only recommend)
- Cannot merge across departments
- Cannot modify the synonym dictionary

They see only their department's drafts. They are the filter so the GRC Admin doesn't drown in noise.

### Role 3: GRC Admin / Compliance Officer (Central Authority)

This is the person who owns the canonical library. One person (or a small team) across the entire organization.

WHAT THEY DO:
- Approve/reject draft canonicals
- Standardize ShortName and Category
- Assign Control Owners
- Merge duplicate canonicals
- Maintain synonym dictionary
- Link unlinked (Ignored) narrations
- Seed initial library from frameworks (ISO 27001 Annex A, NIST, COSO, etc.)
- Publish canonicals to Active status
- Retire obsolete controls

THIS PERSON DETERMINES THE CANONICAL CONTROL.

---

## Real Example: Who Does What, When

### DAY 1 - Ahmed enters a control

Ahmed (IT Ops) is assessing Risk: "Unauthorized Access"
He types: "MFA is enabled on all critical systems"
System: No match found (library is new)
Ahmed clicks [New]
He types ShortName: "MFA"

```
DATABASE:
CanonicalControl { Id:1, ShortName:"MFA", Status:"Draft", CreatedBy:Ahmed }
ControlNarration { CanonicalId:1, RiskHazardId:42, Narration:"MFA is enabled..." }
```

### DAY 2 - Sara enters a similar control

Sara (Finance) is assessing Risk: "Financial Fraud"
She types: "Two-factor authentication enforced for payments"
System suggests: CC-1 "MFA" (Draft) - 1 narration by Ahmed
Sara clicks [Link to CC-1]

```
DATABASE:
ControlNarration { CanonicalId:1, RiskHazardId:88, Narration:"Two-factor auth..." }
(CC-1 now has 2 narrations across 2 departments)
```

### DAY 3 - Risk Coordinator reviews

IT Risk Coordinator sees CC-1 "MFA" in Draft queue
- 2 narrations from 2 departments
- ShortName looks reasonable
- Recommends: "Approve. Suggest owner = IT Security Manager"

```
DATABASE:
CanonicalControl { Id:1, Status:"Under Review", ReviewedBy:Coordinator }
```

### DAY 5 - GRC Admin finalizes

GRC Admin opens review queue:

CC-1: "MFA" (recommended by IT Coordinator)

Admin actions:
- ShortName: "Multi-Factor Authentication (MFA)" <-- standardized
- Category: "Preventive"
- Type: "IT / Automated"
- Owner: IT Security Manager <-- accountable person
- Synonyms added: "2FA", "two-factor", "OTP", "two-step"
- Status: ACTIVE <-- published to library

```
DATABASE:
CanonicalControl {
  Id:1,
  ShortName:"Multi-Factor Authentication (MFA)",
  Category:"Preventive",
  OwnerId: IT Security Mgr,
  Status:"Active"
}
ControlSynonym { CanonicalId:1, Keyword:"2FA" }
ControlSynonym { CanonicalId:1, Keyword:"two-factor" }
ControlSynonym { CanonicalId:1, Keyword:"OTP" }
```

### DAY 8 - Khalid benefits automatically

Khalid (HR) types: "Multi-factor auth required for HR portal"
System suggests: CC-1 "Multi-Factor Authentication (MFA)" <-- Active, high confidence
  3 existing narrations shown
Khalid clicks [Link] -> Done in 1 click

The library worked. No admin needed this time.

---

## Seeding Strategy: Day Zero

Before any user enters anything, should the library be empty or pre-populated?

### Option A: Start Empty (Pure Bottom-Up)
- Library: empty
- First user creates first Draft canonical
- Library grows 100% from user input
- Pro: No upfront effort
- Con: First few weeks have lots of Drafts, lots of admin work, many duplicates before synonyms are built up

### Option B: Seed from Framework (Hybrid) <-- RECOMMENDED
- GRC Admin pre-loads 30-50 canonical controls from existing framework or standard (ISO 27001, etc.)
- Example seed:

| Id | ShortName                     | Status |
|----|-------------------------------|--------|
| 1  | Multi-Factor Authentication   | Active |
| 2  | Firewall Management           | Active |
| 3  | Backup & Recovery             | Active |
| 4  | Access Control Review         | Active |
| 5  | Encryption at Rest            | Active |
| .. | ...                           | Active |
| 30 | Incident Response Plan        | Active |

- Synonyms pre-populated for each
- Pro: Users get suggestions from day one, 70-80% of narrations will match a seeded control
- Con: 1-2 days of GRC Admin effort upfront

### Option C: Migrate from Existing Data
- RiskControls table already has hundreds of entries
- Run a one-time grouping query to find most common control descriptions
- Top results become seed canonicals
- Pro: Built from actual data, covers controls the org actually uses
- Con: Needs cleanup (similar descriptions won't group perfectly)

### Recommendation: Option B + C combined
Seed from standards, enrich from existing data. Best of both worlds.

---

## Summary

```
ANSWER: The GRC Admin / Compliance Officer determines the canonical control.

Users PROPOSE canonical controls (via [New])
Coordinators FILTER and RECOMMEND
GRC Admin DECIDES: approve, merge, reject, standardize

The canonical library is a GOVERNED ASSET, not a free-for-all wiki.

Users have WRITE access to narrations (their words)
GRC Admin has WRITE access to canonicals (the standard)
```
