# GRC Documentation - Master Index

## Overview
This directory contains all technical documentation for the GRC (Governance, Risk & Compliance) application, organized by module for easy navigation and maintenance.

**Total Documentation Files**: 47+ markdown files
**Last Updated**: October 23, 2025

---

## Module Documentation

### 📁 [DocumentManagement/](./DocumentManagement/)
**Document lifecycle management, approval workflows, and reminders**

**Key Features**:
- File Approval Workflows (3 types: Parallel, Serial, Custom)
- Custom Multi-Stage Workflows (6 workflow step types)
- Document Reminders Integration
- ViewProjectFileModal Improvements
- Document Versioning and Retention

**Main Documentation**:
- [FILE_APPROVAL_WORKFLOW_GUIDE.md](./DocumentManagement/FILE_APPROVAL_WORKFLOW_GUIDE.md) ⭐ - Complete workflow guide
- [Custom Workflow Suite](./DocumentManagement/) - 7 custom workflow documents
- [ViewProjectFileModal Suite](./DocumentManagement/) - 3 improvement guides

**Status**: ✅ Production-Ready with comprehensive documentation

[📖 View DocumentManagement README](./DocumentManagement/README.md)

---

### 📁 [InternalAudit/](./InternalAudit/)
**Internal audit planning, checklist management, and 4-color pagination**

**Key Features**:
- Audit Planning and Scheduling
- Clause-Based and Process-Based Audits
- 4-Color Pagination System (Green/Red/Blue/Yellow)
- Dual Mode Support (Edit/View)
- Finding Management (Compliant, Non-Compliant, Not Applicable, Not Audited)

**Main Documentation**:
- [COMPLETE_PAGINATION_IMPLEMENTATION.md](./InternalAudit/COMPLETE_PAGINATION_IMPLEMENTATION.md) ⭐ - Pagination guide
- [BACKEND_ANSWERED_QUESTIONS_METHOD.md](./InternalAudit/BACKEND_ANSWERED_QUESTIONS_METHOD.md) - Backend implementation
- [CHANGES_TO_AddEditQuestion.md](./InternalAudit/CHANGES_TO_AddEditQuestion.md) - Frontend changes

**Status**: ✅ Production-Ready with 4-color pagination system

[📖 View InternalAudit README](./InternalAudit/README.md)

---

### 📁 [KPI/](./KPI/)
**KPI management, Highcharts V2 dashboards, DevExpress integration**

**Key Features**:
- 25 Metric Types (%, $, €, visitors, clients, etc.)
- Highcharts V2 Interactive Dashboards with Drilldown
- Formula-Based Calculated KPIs
- SQL Performance Optimizations (90% improvement)
- Dashboard Widgets (Stacked, Multiple Series, RAG Charts/Gauges)
- DevExpress Integration (Planned)

**Main Documentation**:
- [HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md](./KPI/HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md) ⭐ - Chart implementation
- [USER_TRAINING_GUIDE_KPI_MODULE.md](./KPI/USER_TRAINING_GUIDE_KPI_MODULE.md) - User guide
- [KPI_MODULE_FINAL_SUMMARY.md](./KPI/KPI_MODULE_FINAL_SUMMARY.md) - Feature overview
- [DevExpress Suite](./KPI/) - 7 DevExpress documents (planned features)

**Status**: ✅ Production-Ready, DevExpress planned

[📖 View KPI README](./KPI/README.md)

---

### 📁 [General/](./General/)
**Cross-cutting documentation and general refactoring guides**

**Content**:
- AppService update instructions
- Controller update instructions
- Complete refactoring guides
- Deployment checklists
- Phase summaries
- Implementation guides

**Use For**:
- General development guidelines
- Refactoring patterns
- Deployment procedures
- Historical project context

---

### 📁 [CorrectiveActions/](./CorrectiveActions/)
**Corrective Action Request (CAR) module documentation**

**Status**: 📝 Pending - No documentation yet
**Future Content**:
- CAR workflow documentation
- Creator access control guide
- Workflow section visibility rules

---

### 📁 [Reminders/](./Reminders/)
**Application-wide reminder system documentation**

**Status**: 📝 Pending - Integration complete, dedicated documentation needed
**Implemented Features**:
- Document reminder integration (October 23, 2025)
- Reminder CRUD operations
- Module-based reminders (RecordId + ModuleId)
- Team assignments

**Future Content**:
- Complete reminder system guide
- Integration guide for other modules
- Notification system documentation

---

## Documentation Organization

### Folder Structure
```
docs/
├── README.md (this file)
├── DocumentManagement/
│   ├── README.md
│   ├── FILE_APPROVAL_WORKFLOW_GUIDE.md ⭐
│   ├── CUSTOM_WORKFLOW_*.md (7 files)
│   └── VIEWPROJECTFILEMODAL_*.md (3 files)
├── InternalAudit/
│   ├── README.md
│   ├── COMPLETE_PAGINATION_IMPLEMENTATION.md ⭐
│   ├── BACKEND_ANSWERED_QUESTIONS_METHOD.md
│   ├── CHANGES_TO_AddEditQuestion.md
│   └── AUDIT_SCHEDULE_REFACTORING_SUMMARY.md
├── KPI/
│   ├── README.md
│   ├── HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md ⭐
│   ├── USER_TRAINING_GUIDE_KPI_MODULE.md
│   ├── KPI_MODULE_*.md (7 files)
│   └── DEVEXPRESS_KPI_*.md (7 files)
├── General/
│   ├── APPSERVICE_UPDATE_INSTRUCTIONS.md
│   ├── CONTROLLER_UPDATE_INSTRUCTIONS.md
│   ├── COMPLETE_REFACTORING_GUIDE.md
│   ├── DEPLOYMENT_CHECKLIST.md
│   └── PHASE_*.md (multiple files)
├── CorrectiveActions/
│   └── (pending)
└── Reminders/
    └── (pending)
```

---

## Quick Navigation

### For New Developers
1. Start with module README files to understand each module's purpose
2. Review the ⭐ starred documentation for key features
3. Check CLAUDE.md in project root for overall architecture

### For Users
1. [USER_TRAINING_GUIDE_KPI_MODULE.md](./KPI/USER_TRAINING_GUIDE_KPI_MODULE.md) - KPI user guide
2. Module-specific user guides (check each module's README)

### For Implementers
1. [FILE_APPROVAL_WORKFLOW_GUIDE.md](./DocumentManagement/FILE_APPROVAL_WORKFLOW_GUIDE.md) - Workflow implementation
2. [CUSTOM_WORKFLOW_INTEGRATION_GUIDE.md](./DocumentManagement/CUSTOM_WORKFLOW_INTEGRATION_GUIDE.md) - Custom workflow setup
3. [HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md](./KPI/HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md) - Chart implementation

### For Troubleshooting
1. Check module README "Common Issues" section
2. Review "Troubleshooting" sections in main guides
3. Check database verification queries in guides

---

## Documentation Standards

### File Naming Conventions
- **README.md** - Module index and overview
- **[FEATURE]_GUIDE.md** - Complete implementation guide
- **[FEATURE]_SUMMARY.md** - Quick summary
- **[FEATURE]_IMPLEMENTATION.md** - Implementation details
- **[MODULE]_[FEATURE]_*.md** - Module-specific documentation

### Status Indicators
- ✅ **Production-Ready** - Fully implemented and documented
- 🟡 **Planned** - Documented but not yet implemented
- 🔴 **Pending** - Not yet documented or implemented
- 📝 **In Progress** - Currently being documented/implemented

### Documentation Sections
Each major guide should include:
1. **Overview** - Feature description and purpose
2. **Architecture** - Technical components and structure
3. **Implementation Details** - Code locations and logic
4. **Usage/Execution** - How it works at runtime
5. **Testing Guide** - Test scenarios and verification
6. **Troubleshooting** - Common issues and solutions
7. **Related Documentation** - Links to other guides

---

## Recent Documentation Work

### October 23, 2025
- ✅ Created comprehensive FILE_APPROVAL_WORKFLOW_GUIDE.md (200+ lines)
- ✅ Organized 47+ documentation files into module folders
- ✅ Created README files for DocumentManagement, InternalAudit, KPI modules
- ✅ Implemented document reminder integration
- ✅ Added localization keys for reminder feature

### October 22, 2025
- ✅ ViewProjectFileModal infrastructure improvements
- ✅ Session summary documentation

### October 19-20, 2025
- ✅ KPI module improvements (SQL optimization, filter fix)
- ✅ DevExpress integration planning (7 documents)
- ✅ Highcharts V2 implementation

### October 18-19, 2025
- ✅ Custom Workflow implementation (FlowType = 3)
- ✅ Complete files list and verification guides

### October 10, 2025
- ✅ Audit pagination system (4-color pagination)
- ✅ Dual mode support (Edit/View)

---

## Module Feature Matrix

| Module | CRUD | Workflow | Reporting | Dashboard | Mobile | Status |
|--------|------|----------|-----------|-----------|--------|--------|
| Document Management | ✅ | ✅ | 🟡 | 🟡 | 🔴 | Production |
| Internal Audit | ✅ | ✅ | ✅ | 🟡 | 🔴 | Production |
| KPI | ✅ | 🔴 | 🟡 | ✅ | 🔴 | Production |
| Corrective Actions | ✅ | ✅ | ✅ | 🟡 | 🔴 | Production |
| Risk Management | ✅ | 🟡 | ✅ | 🟡 | 🔴 | Production |
| Incident Management | ✅ | ✅ | ✅ | 🟡 | 🔴 | Production |
| Training | ✅ | 🟡 | ✅ | 🟡 | 🔴 | Production |

**Legend**: ✅ Implemented | 🟡 Partial/Planned | 🔴 Not Implemented

---

## Documentation Metrics

### By Module
- **DocumentManagement**: 11 files (FILE_APPROVAL + Custom Workflow + ViewProjectFileModal)
- **InternalAudit**: 4 files (Pagination + Answered Questions + Audit Schedule)
- **KPI**: 17 files (Highcharts + DevExpress + Module Summaries + User Guide)
- **General**: 15+ files (Refactoring + Deployment + Phase Summaries)
- **CorrectiveActions**: 0 files (pending)
- **Reminders**: 0 files (pending)

### By Type
- Implementation Guides: 15+
- Summaries: 10+
- Quick References: 5+
- User Guides: 2+
- Troubleshooting: 3+
- README/Index: 4

### Documentation Size
- Total Files: 47+
- Total Lines: ~15,000+ (estimated)
- Largest Guide: FILE_APPROVAL_WORKFLOW_GUIDE.md (~800 lines)
- Average Guide: ~300-500 lines

---

## Contributing to Documentation

### When to Create Documentation
1. **New Feature**: Create implementation guide and summary
2. **Bug Fix**: Update troubleshooting section in relevant guide
3. **Refactoring**: Document changes in module README
4. **Performance Improvement**: Add to improvements summary

### Where to Put Documentation
1. **Module-Specific**: Place in appropriate module folder
2. **Cross-Cutting**: Place in General folder
3. **User-Facing**: Create user guide in module folder
4. **API/Integration**: Create integration guide in module folder

### Documentation Template
```markdown
# [Feature Name] - [Doc Type]

## Overview
[Brief description]

## Architecture
[Components and structure]

## Implementation Details
[Code locations and logic]

## Usage/Execution
[Runtime behavior]

## Testing Guide
[Test scenarios]

## Troubleshooting
[Common issues]

## Related Documentation
[Links to other docs]

---
**Last Updated**: [Date]
**Status**: ✅/🟡/🔴
```

---

## Future Documentation Needs

### High Priority
- [ ] Reminders System Complete Guide
- [ ] CorrectiveActions Module Documentation
- [ ] Document Versioning Guide
- [ ] File Retention and Archival Guide

### Medium Priority
- [ ] Risk Management Module Index
- [ ] Incident Management Module Index
- [ ] Training Module Index
- [ ] API Integration Guides

### Low Priority
- [ ] Mobile App Documentation
- [ ] Performance Tuning Guide
- [ ] Security Best Practices
- [ ] Deployment Automation Guide

---

## Related Resources

### Project Documentation
- **CLAUDE.md** (root) - Main project documentation and development guidelines
- **CLAUDE.local.md** (root) - User's private project instructions
- **README.md** (root) - Project README

### External Resources
- ABP Framework Documentation: https://docs.abp.io
- ASP.NET Core Documentation: https://docs.microsoft.com/aspnet/core
- Highcharts Documentation: https://www.highcharts.com/docs
- DevExpress Documentation: https://docs.devexpress.com

---

## Support and Maintenance

### Documentation Ownership
- **DocumentManagement**: Development Team
- **InternalAudit**: Development Team
- **KPI**: Development Team
- **General**: Development Team

### Review Cycle
- **Quarterly**: Review and update all documentation
- **After Major Release**: Update relevant module documentation
- **On Feature Addition**: Create/update feature documentation

### Questions and Feedback
For questions about documentation:
1. Check module README first
2. Review main guide for the feature
3. Consult troubleshooting sections
4. Contact development team

---

## Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | Oct 23, 2025 | Claude Code | Initial documentation organization into module folders |
| - | Oct 23, 2025 | Claude Code | Added FILE_APPROVAL_WORKFLOW_GUIDE.md |
| - | Oct 23, 2025 | Claude Code | Created module README files |
| - | Oct 22, 2025 | Claude Code | ViewProjectFileModal improvements |
| - | Oct 19-20, 2025 | Claude Code | KPI module enhancements |
| - | Oct 18-19, 2025 | Claude Code | Custom Workflow implementation |
| - | Oct 10, 2025 | Claude Code | Audit pagination system |

---

**Last Updated**: October 23, 2025
**Maintained By**: Development Team
**Total Documentation**: 47+ files across 6 module folders
