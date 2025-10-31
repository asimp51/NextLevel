# Azure OpenAI Service - RiskManagement Module

**Date**: January 30, 2025
**Status**: ✅ Implementation Complete
**Framework**: .NET Core 3.1 Compatible

---

## Overview

This folder contains the Azure OpenAI Service implementation for the RiskManagement module. The service provides AI-powered streaming suggestions for risks, controls, causes, consequences, contingency plans, and mitigations.

---

## Files

### 1. IAzureOpenAIService.cs
**Location**: `src/GRC.Application/RiskManagement/IAzureOpenAIService.cs`
**Purpose**: Interface defining 7 AI streaming methods
**Return Type**: `IEnumerable<StreamingChatCompletionUpdate>`

### 2. AzureOpenAIService.cs
**Location**: `src/GRC.Application/RiskManagement/AzureOpenAIService.cs`
**Purpose**: Implementation with full localization support
**Features**:
- Centralized Azure OpenAI client creation
- All prompts localized from GRC.xml
- NO caching (real-time streaming only)
- Error handling and logging

---

## Architecture

```
Frontend (RiskVC.Core.js)
    ↓ AJAX Call
Controller (RiskHazardsController.cs)
    ↓ Dependency Injection
AppService (AzureOpenAIService.cs)
    ↓ Azure SDK
Azure OpenAI Service
```

---

## Localization

All AI prompts are stored in `GRC.xml` (Lines 5030-5052):

### System Messages (4)
- `AI_System_RiskManagementExpert` - Risk identification expert
- `AI_System_ControlsExpert` - Controls specialist
- `AI_System_RiskExpert` - Risk severity analyst
- `AI_System_ContingencyPlanExpert` - Contingency planning expert

### Example Messages (2)
- `AI_Example_User_RiskIdentification` - Example user query
- `AI_Example_Assistant_RiskIdentification` - Example AI response

### Instructions (1)
- `AI_Instruction_ControlFormat` - Control formatting guidelines

### Query Templates (7)
- `AI_Query_IdentifyRisks` - Format: `{0}` = activityName
- `AI_Query_IdentifyControls` - Format: `{0}` = riskDescription, `{1}` = riskName
- `AI_Query_IdentifyCauses` - Format: `{0}` = hazard, `{1}` = activity
- `AI_Query_IdentifyConsequences` - Format: `{0}` = hazard, `{1}` = activity
- `AI_Query_IdentifyWorstCaseScenario` - Format: `{0}` = hazard, `{1}` = activity
- `AI_Query_CreateContingencyPlan` - Format: `{0}` = hazard, `{1}` = activity
- `AI_Query_IdentifyPostEventMitigations` - Format: `{0}` = hazard, `{1}` = activity, `{2}` = controls

---

## Service Methods

### 1. GetRiskSuggestionsStreaming(string activityName)
**Purpose**: Streams risk identification suggestions
**System Message**: AI_System_RiskManagementExpert
**Uses**: Few-shot learning with example messages

### 2. GetControlSuggestionsStreaming(string riskName, string riskDescription)
**Purpose**: Streams control suggestions for a risk
**System Message**: AI_System_ControlsExpert
**Uses**: Control formatting instructions

### 3. GetCauseSuggestionsStreaming(string hazard, string activity)
**Purpose**: Streams cause/threat suggestions
**Returns**: Top 6 causes in numbered list

### 4. GetConsequenceSuggestionsStreaming(string hazard, string activity)
**Purpose**: Streams consequence suggestions
**Returns**: Top 6 consequences in numbered list

### 5. GetWorstCaseScenarioStreaming(string hazard, string activity)
**Purpose**: Streams worst case scenario analysis
**System Message**: AI_System_RiskExpert
**Returns**: 2-3 lines describing most severe outcome

### 6. GetContingencyPlanStreaming(string hazard, string activity)
**Purpose**: Streams contingency plan
**System Message**: AI_System_ContingencyPlanExpert
**Returns**: Structured plan with headings (max 400 words)

### 7. GetPostEventMitigationStreaming(string hazard, string activity, string controls)
**Purpose**: Streams post-event mitigation suggestions
**Returns**: Top 6 mitigation measures (excluding existing controls)

---

## Controller Integration

### Dependency Injection
```csharp
private readonly IAzureOpenAIService _azureOpenAIService;

public RiskHazardsController(IAzureOpenAIService azureOpenAIService, /* ... */)
{
    _azureOpenAIService = azureOpenAIService;
}
```

### Usage Pattern
```csharp
public async Task GetSuggestions(string Activityname)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetRiskSuggestionsStreaming(Activityname);

    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        // Streaming logic...
    }
}
```

---

## Configuration

### Required Settings in appsettings.json
```json
{
  "AzureOpenAI": {
    "EndPoint": "https://your-endpoint.openai.azure.com/",
    "Key": "your-api-key",
    "DeploymentName": "MyNextLevelAIDeployment"
  }
}
```

---

## Benefits

### Code Quality
- ✅ 61% code reduction (630 lines → 245 lines)
- ✅ Single source of truth for AI configuration
- ✅ DRY principle (no duplicate client creation)
- ✅ Separation of concerns

### Localization
- ✅ All prompts in GRC.xml
- ✅ Multi-language support ready
- ✅ Easy to update prompts without code changes

### Architecture
- ✅ Clean layering (Controller → Service → Azure AI)
- ✅ Testable service layer
- ✅ Mockable for unit tests
- ✅ Reusable across controllers

### Performance
- ✅ NO caching (real-time streaming)
- ✅ Same SSE performance as before
- ✅ Centralized client management

---

## .NET 3.1 Compatibility

✅ Uses `IEnumerable<StreamingChatCompletionUpdate>` (not IAsyncEnumerable)
✅ Compatible with existing foreach loops
✅ No C# 8+ features required
✅ Works with Azure.AI.OpenAI SDK

---

## Testing

### Unit Testing
```csharp
var mockService = Substitute.For<IAzureOpenAIService>();
mockService.GetRiskSuggestionsStreaming("Test Activity")
    .Returns(new List<StreamingChatCompletionUpdate>());

var controller = new RiskHazardsController(mockService, /* ... */);
```

### Integration Testing
1. Verify each method returns streaming updates
2. Check localization keys are found
3. Test with real Azure OpenAI endpoint
4. Verify SSE format maintained

---

## Related Files

### Controller
- `src/GRC.Web.Mvc/Areas/App/Controllers/RiskHazardsController.cs`
- 7 AI methods updated to use service

### Frontend
- `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/RiskHazards/RiskVC.Core.js`
- Already calls controller endpoints (no changes needed)

---

## Maintenance

### Adding New AI Methods
1. Add localization keys to GRC.xml
2. Add method signature to IAzureOpenAIService.cs
3. Implement method in AzureOpenAIService.cs
4. Add controller endpoint
5. Update frontend to call new endpoint

### Updating Prompts
1. Edit localization keys in GRC.xml
2. No code changes required
3. Restart application to pick up changes

### Changing Configuration
1. Update appsettings.json with new endpoint/key
2. No code changes required
3. Restart application

---

**Last Updated**: January 30, 2025
**Maintainer**: RiskManagement Module Team
