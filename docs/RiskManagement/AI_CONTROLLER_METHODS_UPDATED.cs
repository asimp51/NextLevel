// ========================================
// RiskHazardsController - AI Methods Updated
// File: src/GRC.Web.Mvc/Areas/App/Controllers/RiskHazardsController.cs
// Date: January 30, 2025
//
// INSTRUCTIONS:
// Replace each of the 7 AI methods in RiskHazardsController.cs with the corresponding method below.
// All methods use the new IAzureOpenAIService with full localization.
// ========================================

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;

// ========================================
// METHOD 1: GetSuggestions (Line ~239)
// ========================================
/// <summary>
/// Streams AI-generated risk suggestions for an activity
/// </summary>
public async Task GetSuggestions(string Activityname)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetRiskSuggestionsStreaming(Activityname);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}C\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// METHOD 2: GetControlSuggestions (Line ~339)
// ========================================
/// <summary>
/// Streams AI-generated control suggestions for a risk
/// </summary>
public async Task GetControlSuggestions(int? id, string riskName, string riskDescription)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetControlSuggestionsStreaming(riskName, riskDescription);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// METHOD 3: GetReason (Line ~510)
// ========================================
/// <summary>
/// Streams worst case scenario analysis for a hazard
/// </summary>
public async Task GetReason(string Hazard, string Activity)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetWorstCaseScenarioStreaming(Hazard, Activity);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}C\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// METHOD 4: GetPlan (Line ~581)
// ========================================
/// <summary>
/// Streams contingency plan for a hazard
/// </summary>
public async Task GetPlan(string Hazard, string Activity)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetContingencyPlanStreaming(Hazard, Activity);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}C\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// METHOD 5: GetCauses (Line ~655)
// ========================================
/// <summary>
/// Streams cause suggestions (threats) for a hazard
/// </summary>
public async Task GetCauses(string Hazard, string Activity)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetCauseSuggestionsStreaming(Hazard, Activity);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}C\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// METHOD 6: GetConsequences (Line ~725)
// ========================================
/// <summary>
/// Streams consequence suggestions for a hazard
/// </summary>
public async Task GetConsequences(string Hazard, string Activity)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetConsequenceSuggestionsStreaming(Hazard, Activity);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}C\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// METHOD 7: GetPostEventMitigation (Line ~795)
// ========================================
/// <summary>
/// Streams post-event mitigation suggestions for a hazard
/// </summary>
public async Task GetPostEventMitigation(string Hazard, string Activity, string Controls)
{
    var response = Response;
    response.Headers.Add("Content-Type", "text/event-stream");
    string FinishReason = "stop";

    // Call service - returns IEnumerable<StreamingChatCompletionUpdate>
    IEnumerable<StreamingChatCompletionUpdate> completionUpdates =
        _azureOpenAIService.GetPostEventMitigationStreaming(Hazard, Activity, Controls);

    // Streaming loop
    foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
    {
        if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
        {
            await response.WriteAsync($"data: {FinishReason}C\n\n");
            await response.Body.FlushAsync();
            await response.CompleteAsync();
        }
        else
        {
            foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
            {
                if (!string.IsNullOrWhiteSpace(contentPart.Text))
                {
                    await response.WriteAsync($"data: {contentPart.Text}\n\n");
                    await response.Body.FlushAsync();
                }
            }
        }
    }
}

// ========================================
// SUMMARY OF CHANGES
// ========================================
//
// For each method:
// 1. REMOVED: ~40-60 lines of client creation and hardcoded prompts
// 2. ADDED: 1 line calling _azureOpenAIService
// 3. KEPT: Streaming loop unchanged (same SSE format)
//
// Benefits:
// - Code reduction: ~630 lines → ~245 lines (61% reduction)
// - All prompts localized in GRC.xml
// - Centralized AI configuration
// - Reusable service layer
// - .NET 3.1 compatible (IEnumerable<StreamingChatCompletionUpdate>)
//
// ========================================
