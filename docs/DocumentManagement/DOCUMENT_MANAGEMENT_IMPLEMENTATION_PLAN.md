# Document Management System - Detailed Implementation Plan

**Project**: GRC Document Management Enhancement
**Version**: 1.0
**Date**: January 12, 2026
**Target**: Achieve 9/10 (Tier 1 Enterprise DMS)
**Timeline**: 12 months
**Current Score**: 7.5/10

---

## Table of Contents

1. [Executive Summary](#executive-summary)
2. [Phase 1: Critical Gaps (Months 1-3)](#phase-1-critical-gaps)
3. [Phase 2: Enhanced UX (Months 4-6)](#phase-2-enhanced-ux)
4. [Phase 3: Intelligence & Advanced Features (Months 7-12)](#phase-3-intelligence)
5. [Resource Requirements](#resource-requirements)
6. [Risk Management](#risk-management)
7. [Success Metrics](#success-metrics)

---

## Executive Summary

### Current State
- **Score**: 7.5/10 (Upper Tier 2)
- **Position**: Comparable to SharePoint 2016, Alfresco Community
- **Strengths**: World-class workflow (9/10), Excellent metadata (9/10)
- **Critical Gaps**: Search (3/10), Viewer (4/10), Check-Out (3/10), Collaboration (2/10)

### Target State
- **Score**: 9/10 (Tier 1 Enterprise)
- **Position**: Comparable to M-Files, Documentum
- **Timeline**: 12 months
- **Investment**: 2-3 full-time developers

### Prioritization Strategy
```
Priority = (Business Impact × User Frustration × Compliance Risk) / Implementation Effort

Ranking:
1. Search (CRITICAL): High impact, High frustration, Medium risk, Medium effort
2. Check-Out/Check-In (CRITICAL): High impact, High frustration, High risk (data loss), Low effort
3. Document Viewer (CRITICAL): High impact, High frustration, Low risk, Medium effort
4. Collaboration (CRITICAL): High impact, High frustration, Low risk, High effort
```

---

## Phase 1: Critical Gaps (Months 1-3)

**Goal**: Fix the 4 most critical user complaints
**Target Score**: 7.5/10 → 8.5/10

---

### Month 1: Full-Text Search with OCR

**Priority**: 🔴 **CRITICAL** - #1 User Complaint

#### Overview
Implement enterprise-grade search that finds documents by their CONTENTS, not just metadata.

#### Technology Decision

**Recommended: Azure Cognitive Search**
- **Why**: Best fit for ASP.NET Zero, integrated with Azure Blob, built-in OCR
- **Cost**: ~$250-500/month (Standard tier, 100GB, 1000 documents/day indexing)
- **Multi-Tenancy**: Native support via filters
- **Features**: Full-text, OCR, AI enrichment, facets, suggestions, semantic search

**Alternative: Elasticsearch**
- **Why**: Open-source, powerful, customizable
- **Cost**: Free (self-hosted) or ~$200/month (Elastic Cloud)
- **Multi-Tenancy**: Manual implementation with routing
- **Features**: Full-text, facets, aggregations (OCR requires plugin)

**Decision Matrix**:
| Factor | Azure Cognitive Search | Elasticsearch |
|--------|----------------------|---------------|
| Multi-Tenancy | ✅ Native | ⚠️ Manual |
| OCR | ✅ Built-in | ❌ Plugin needed |
| Azure Integration | ✅ Excellent | ⚠️ Custom |
| Learning Curve | ✅ Easy | ⚠️ Steep |
| Cost (100 users) | $500/month | $0-200/month |
| **RECOMMENDATION** | ⭐ **CHOOSE THIS** | Alternative |

#### Implementation Steps

**Week 1: Infrastructure Setup**

**Day 1-2: Azure Cognitive Search Setup**
```bash
# Azure CLI
az search service create \
  --name grc-document-search \
  --resource-group grc-rg \
  --sku standard \
  --location eastus

# Create service in Azure Portal:
# 1. Azure Portal → Create Resource → Azure Cognitive Search
# 2. Resource Group: grc-rg
# 3. Service Name: grc-document-search
# 4. Location: East US
# 5. Pricing Tier: Standard (S1)
# 6. Replicas: 2 (high availability)
# 7. Partitions: 1 (can scale later)
```

**Day 3: Add NuGet Packages**
```bash
cd src/GRC.Application
dotnet add package Azure.Search.Documents --version 11.5.1
dotnet add package Azure.AI.FormRecognizer --version 4.1.0  # For OCR

cd src/GRC.Core
dotnet add package Azure.Search.Documents --version 11.5.1
```

**Day 4-5: Create Search Infrastructure**

**File**: `src/GRC.Core/Search/IDocumentSearchService.cs`
```csharp
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.Search
{
    public interface IDocumentSearchService
    {
        /// <summary>
        /// Index a document for search
        /// </summary>
        Task<bool> IndexDocumentAsync(int documentId);

        /// <summary>
        /// Remove document from search index
        /// </summary>
        Task<bool> DeleteDocumentFromIndexAsync(int documentId);

        /// <summary>
        /// Search documents with full-text query
        /// </summary>
        Task<DocumentSearchResult> SearchAsync(DocumentSearchInput input);

        /// <summary>
        /// Get search suggestions (autocomplete)
        /// </summary>
        Task<List<string>> SuggestAsync(string query, int maxResults = 10);

        /// <summary>
        /// Rebuild entire search index (admin operation)
        /// </summary>
        Task RebuildIndexAsync();
    }

    public class DocumentSearchInput
    {
        public string Query { get; set; }
        public int? TenantId { get; set; }  // For multi-tenancy
        public int SkipCount { get; set; }
        public int MaxResultCount { get; set; } = 20;

        // Filters
        public List<int> DocumentTypes { get; set; }
        public List<int> Categories { get; set; }
        public long? OrganizationUnitId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // Advanced search
        public bool SearchInContent { get; set; } = true;  // Search file contents
        public bool SearchInMetadata { get; set; } = true;  // Search metadata
        public List<string> FileTypes { get; set; }  // Filter by extension
    }

    public class DocumentSearchResult
    {
        public List<DocumentSearchItem> Items { get; set; }
        public int TotalCount { get; set; }
        public Dictionary<string, List<SearchFacet>> Facets { get; set; }
    }

    public class DocumentSearchItem
    {
        public int Id { get; set; }
        public string DocumentName { get; set; }
        public string DocumentCode { get; set; }
        public string FileName { get; set; }
        public string DocumentTypeName { get; set; }
        public string CategoryName { get; set; }
        public DateTime CreationTime { get; set; }
        public string[] HighlightedContent { get; set; }  // Search snippets
        public double SearchScore { get; set; }  // Relevance score
    }

    public class SearchFacet
    {
        public string Value { get; set; }
        public long Count { get; set; }
    }
}
```

**Week 2: Search Service Implementation**

**File**: `src/GRC.Application/Search/DocumentSearchService.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using GRC.Configuration;
using GRC.WorkManagement;
using Microsoft.Extensions.Configuration;

namespace GRC.Search
{
    public class DocumentSearchService : IDocumentSearchService
    {
        private readonly SearchClient _searchClient;
        private readonly SearchIndexClient _indexClient;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IConfiguration _configuration;

        private const string IndexName = "projectfiles-index";

        public DocumentSearchService(
            IRepository<ProjectFile> projectFileRepository,
            IConfiguration configuration)
        {
            _projectFileRepository = projectFileRepository;
            _configuration = configuration;

            var searchEndpoint = configuration["Azure:CognitiveSearch:Endpoint"];
            var searchKey = configuration["Azure:CognitiveSearch:Key"];

            var credential = new AzureKeyCredential(searchKey);
            _searchClient = new SearchClient(new Uri(searchEndpoint), IndexName, credential);
            _indexClient = new SearchIndexClient(new Uri(searchEndpoint), credential);
        }

        public async Task<bool> IndexDocumentAsync(int documentId)
        {
            try
            {
                var document = await _projectFileRepository.GetAsync(documentId);

                // Extract text from document if needed (OCR for images, PDF extraction)
                var extractedText = await ExtractTextFromDocument(document);

                var searchDocument = new ProjectFileSearchDocument
                {
                    Id = document.Id.ToString(),
                    TenantId = document.TenantId ?? 0,
                    DocumentName = document.DocumentName,
                    DocumentCode = document.DocumentCode,
                    DocumentNo = document.DocumentNo,
                    FileName = document.FileName,
                    FileExtension = document.FileExtension,
                    DocumentTypeId = document.DocumentTypeId,
                    DocumentTypeName = document.DocumentTypeFk?.Name,
                    DocumentCategoryId = document.DocumentCategoryId,
                    DocumentCategoryName = document.DocumentCategoryFk?.Name,
                    OrganizationUnitId = document.OrganizationUnitId,
                    OrganizationUnitName = document.OrganizationUnitFk?.DisplayName,
                    Tags = document.Tags,
                    Purpose = document.Purpose,
                    Scope = document.Scope,
                    Statement = document.Statement,
                    Notes = document.Notes,
                    Content = extractedText,  // Extracted text from file
                    FileSize = document.FileSize,
                    CreationTime = document.CreationTime,
                    LastModificationTime = document.LastModificationTime,
                    ApprovalDate = document.ApprovalDate,
                    CurrentFile = document.CurrentFile,
                    ActiveFile = document.ActiveFile
                };

                await _searchClient.IndexDocumentsAsync(
                    IndexDocumentsBatch.Upload(new[] { searchDocument })
                );

                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to index document {documentId}", ex);
                return false;
            }
        }

        public async Task<bool> DeleteDocumentFromIndexAsync(int documentId)
        {
            try
            {
                await _searchClient.DeleteDocumentsAsync("Id", new[] { documentId.ToString() });
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to delete document {documentId} from index", ex);
                return false;
            }
        }

        public async Task<DocumentSearchResult> SearchAsync(DocumentSearchInput input)
        {
            try
            {
                var options = new SearchOptions
                {
                    Size = input.MaxResultCount,
                    Skip = input.SkipCount,
                    IncludeTotalCount = true,

                    // Highlight search terms in content
                    HighlightFields = { "Content", "DocumentName", "Notes" },
                    HighlightPreTag = "<mark>",
                    HighlightPostTag = "</mark>",

                    // Facets for filtering
                    Facets =
                    {
                        "DocumentTypeName,count:10",
                        "DocumentCategoryName,count:10",
                        "FileExtension,count:10",
                        "OrganizationUnitName,count:10"
                    }
                };

                // Select fields to return
                options.Select.Add("Id");
                options.Select.Add("DocumentName");
                options.Select.Add("DocumentCode");
                options.Select.Add("FileName");
                options.Select.Add("DocumentTypeName");
                options.Select.Add("CategoryName");
                options.Select.Add("CreationTime");

                // Build filter for multi-tenancy
                var filters = new List<string>();

                if (input.TenantId.HasValue)
                {
                    filters.Add($"TenantId eq {input.TenantId.Value}");
                }

                // Apply filters
                if (input.DocumentTypes?.Any() == true)
                {
                    var typeFilter = string.Join(" or ", input.DocumentTypes.Select(id => $"DocumentTypeId eq {id}"));
                    filters.Add($"({typeFilter})");
                }

                if (input.Categories?.Any() == true)
                {
                    var categoryFilter = string.Join(" or ", input.Categories.Select(id => $"DocumentCategoryId eq {id}"));
                    filters.Add($"({categoryFilter})");
                }

                if (input.OrganizationUnitId.HasValue)
                {
                    filters.Add($"OrganizationUnitId eq {input.OrganizationUnitId.Value}");
                }

                if (input.FromDate.HasValue)
                {
                    filters.Add($"CreationTime ge {input.FromDate.Value:yyyy-MM-ddTHH:mm:ssZ}");
                }

                if (input.ToDate.HasValue)
                {
                    filters.Add($"CreationTime le {input.ToDate.Value:yyyy-MM-ddTHH:mm:ssZ}");
                }

                if (filters.Any())
                {
                    options.Filter = string.Join(" and ", filters);
                }

                // Execute search
                var response = await _searchClient.SearchAsync<ProjectFileSearchDocument>(input.Query, options);

                // Build result
                var result = new DocumentSearchResult
                {
                    TotalCount = (int)(response.Value.TotalCount ?? 0),
                    Items = new List<DocumentSearchItem>(),
                    Facets = new Dictionary<string, List<SearchFacet>>()
                };

                await foreach (var item in response.Value.GetResultsAsync())
                {
                    result.Items.Add(new DocumentSearchItem
                    {
                        Id = int.Parse(item.Document.Id),
                        DocumentName = item.Document.DocumentName,
                        DocumentCode = item.Document.DocumentCode,
                        FileName = item.Document.FileName,
                        DocumentTypeName = item.Document.DocumentTypeName,
                        CategoryName = item.Document.DocumentCategoryName,
                        CreationTime = item.Document.CreationTime,
                        HighlightedContent = item.Highlights?.SelectMany(h => h.Value).ToArray(),
                        SearchScore = item.Score ?? 0
                    });
                }

                // Process facets
                if (response.Value.Facets != null)
                {
                    foreach (var facet in response.Value.Facets)
                    {
                        result.Facets[facet.Key] = facet.Value
                            .Select(f => new SearchFacet
                            {
                                Value = f.Value?.ToString(),
                                Count = f.Count ?? 0
                            })
                            .ToList();
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error("Search failed", ex);
                throw;
            }
        }

        public async Task<List<string>> SuggestAsync(string query, int maxResults = 10)
        {
            try
            {
                var options = new SuggestOptions
                {
                    Size = maxResults
                };

                var response = await _searchClient.SuggestAsync<ProjectFileSearchDocument>(
                    query,
                    "sg",  // Suggester name
                    options
                );

                return response.Value.Results
                    .Select(r => r.Text)
                    .Distinct()
                    .ToList();
            }
            catch (Exception ex)
            {
                Logger.Error("Suggest failed", ex);
                return new List<string>();
            }
        }

        public async Task RebuildIndexAsync()
        {
            try
            {
                // Create or update index
                await CreateOrUpdateIndexAsync();

                // Get all documents
                var documents = await _projectFileRepository.GetAllListAsync();

                // Index in batches of 100
                var batches = documents
                    .Select((doc, index) => new { doc, index })
                    .GroupBy(x => x.index / 100)
                    .Select(g => g.Select(x => x.doc).ToList());

                foreach (var batch in batches)
                {
                    foreach (var doc in batch)
                    {
                        await IndexDocumentAsync(doc.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Rebuild index failed", ex);
                throw;
            }
        }

        private async Task CreateOrUpdateIndexAsync()
        {
            var fieldBuilder = new FieldBuilder();
            var searchFields = fieldBuilder.Build(typeof(ProjectFileSearchDocument));

            var definition = new SearchIndex(IndexName, searchFields);

            // Add suggester for autocomplete
            definition.Suggesters.Add(new SearchSuggester("sg", "DocumentName", "Tags", "Content"));

            await _indexClient.CreateOrUpdateIndexAsync(definition);
        }

        private async Task<string> ExtractTextFromDocument(ProjectFile document)
        {
            // Implementation depends on file type
            // For PDFs: Use Azure Form Recognizer or iTextSharp
            // For Word/Excel: Use Open XML SDK
            // For Images: Use Azure Computer Vision OCR

            // Placeholder - implement based on your needs
            return string.Empty;
        }
    }

    // Search document model
    public class ProjectFileSearchDocument
    {
        [SearchableField(IsKey = true)]
        public string Id { get; set; }

        [SearchableField(IsFilterable = true)]
        public int TenantId { get; set; }

        [SearchableField(IsSortable = true)]
        public string DocumentName { get; set; }

        [SearchableField]
        public string DocumentCode { get; set; }

        [SearchableField]
        public string DocumentNo { get; set; }

        [SearchableField]
        public string FileName { get; set; }

        [SimpleField(IsFilterable = true, IsFacetable = true)]
        public string FileExtension { get; set; }

        [SimpleField(IsFilterable = true)]
        public int? DocumentTypeId { get; set; }

        [SearchableField(IsFilterable = true, IsFacetable = true)]
        public string DocumentTypeName { get; set; }

        [SimpleField(IsFilterable = true)]
        public int? DocumentCategoryId { get; set; }

        [SearchableField(IsFilterable = true, IsFacetable = true)]
        public string DocumentCategoryName { get; set; }

        [SimpleField(IsFilterable = true)]
        public long? OrganizationUnitId { get; set; }

        [SearchableField(IsFilterable = true, IsFacetable = true)]
        public string OrganizationUnitName { get; set; }

        [SearchableField]
        public string Tags { get; set; }

        [SearchableField]
        public string Purpose { get; set; }

        [SearchableField]
        public string Scope { get; set; }

        [SearchableField]
        public string Statement { get; set; }

        [SearchableField]
        public string Notes { get; set; }

        [SearchableField(AnalyzerName = LexicalAnalyzerName.Values.EnMicrosoft)]
        public string Content { get; set; }  // Extracted file content

        [SimpleField]
        public long FileSize { get; set; }

        [SimpleField(IsFilterable = true, IsSortable = true)]
        public DateTime CreationTime { get; set; }

        [SimpleField(IsSortable = true)]
        public DateTime? LastModificationTime { get; set; }

        [SimpleField(IsFilterable = true)]
        public DateTime? ApprovalDate { get; set; }

        [SimpleField(IsFilterable = true)]
        public bool CurrentFile { get; set; }

        [SimpleField(IsFilterable = true)]
        public bool ActiveFile { get; set; }
    }
}
```

**Week 3: OCR Integration**

**File**: `src/GRC.Application/Search/DocumentTextExtractor.cs`
```csharp
using System;
using System.IO;
using System.Threading.Tasks;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using GRC.WorkManagement;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using Microsoft.Extensions.Configuration;

namespace GRC.Search
{
    public class DocumentTextExtractor
    {
        private readonly IConfiguration _configuration;
        private readonly DocumentAnalysisClient _formRecognizerClient;

        public DocumentTextExtractor(IConfiguration configuration)
        {
            _configuration = configuration;

            var endpoint = configuration["Azure:FormRecognizer:Endpoint"];
            var key = configuration["Azure:FormRecognizer:Key"];

            _formRecognizerClient = new DocumentAnalysisClient(
                new Uri(endpoint),
                new AzureKeyCredential(key)
            );
        }

        public async Task<string> ExtractTextAsync(ProjectFile document)
        {
            var extension = document.FileExtension?.ToLower();

            switch (extension)
            {
                case ".pdf":
                    return await ExtractFromPdfAsync(document);

                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".bmp":
                case ".tiff":
                    return await ExtractFromImageAsync(document);

                case ".doc":
                case ".docx":
                    return await ExtractFromWordAsync(document);

                case ".txt":
                    return ExtractFromText(document);

                default:
                    return string.Empty;
            }
        }

        private async Task<string> ExtractFromPdfAsync(ProjectFile document)
        {
            try
            {
                // Try simple text extraction first
                using (var reader = new PdfReader(document.Bytes))
                {
                    var text = string.Empty;
                    for (int page = 1; page <= reader.NumberOfPages; page++)
                    {
                        text += PdfTextExtractor.GetTextFromPage(reader, page);
                    }

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        return text;
                    }
                }

                // If no text found, use OCR (scanned PDF)
                return await ExtractWithOcrAsync(document.Bytes);
            }
            catch
            {
                // Fallback to OCR
                return await ExtractWithOcrAsync(document.Bytes);
            }
        }

        private async Task<string> ExtractFromImageAsync(ProjectFile document)
        {
            return await ExtractWithOcrAsync(document.Bytes);
        }

        private async Task<string> ExtractWithOcrAsync(byte[] fileBytes)
        {
            try
            {
                using (var stream = new MemoryStream(fileBytes))
                {
                    var operation = await _formRecognizerClient.AnalyzeDocumentAsync(
                        WaitUntil.Completed,
                        "prebuilt-read",  // OCR model
                        stream
                    );

                    var result = operation.Value;
                    return result.Content;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("OCR extraction failed", ex);
                return string.Empty;
            }
        }

        private async Task<string> ExtractFromWordAsync(ProjectFile document)
        {
            // Use Open XML SDK or Azure Form Recognizer
            // Placeholder - implement based on your needs
            return string.Empty;
        }

        private string ExtractFromText(ProjectFile document)
        {
            return System.Text.Encoding.UTF8.GetString(document.Bytes);
        }
    }
}
```

**Week 4: UI Implementation**

**File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/Index.cshtml`
```html
<!-- Add advanced search section -->
<div class="row mb-3">
    <div class="col-md-12">
        <div class="card">
            <div class="card-header">
                <i class="fa fa-search mr-2"></i>@L("Search")
            </div>
            <div class="card-body">
                <!-- Main search box -->
                <div class="row mb-3">
                    <div class="col-md-10">
                        <div class="input-group">
                            <input type="text"
                                   id="MainSearchInput"
                                   class="form-control form-control-lg"
                                   placeholder="@L("SearchDocuments")"
                                   autocomplete="off">
                            <div class="input-group-append">
                                <button class="btn btn-primary" type="button" id="SearchButton">
                                    <i class="fa fa-search mr-1"></i>@L("Search")
                                </button>
                            </div>
                        </div>
                        <!-- Search suggestions dropdown -->
                        <div id="SearchSuggestions" class="list-group mt-1" style="display: none;"></div>
                    </div>
                    <div class="col-md-2">
                        <button class="btn btn-secondary btn-block" type="button" data-toggle="collapse" data-target="#AdvancedSearch">
                            <i class="fa fa-filter mr-1"></i>@L("AdvancedSearch")
                        </button>
                    </div>
                </div>

                <!-- Advanced search filters (collapsed by default) -->
                <div class="collapse" id="AdvancedSearch">
                    <div class="row">
                        <div class="col-md-3">
                            <label>@L("DocumentType")</label>
                            <select id="DocumentTypeFilter" class="form-control select2" multiple></select>
                        </div>
                        <div class="col-md-3">
                            <label>@L("Category")</label>
                            <select id="CategoryFilter" class="form-control select2" multiple></select>
                        </div>
                        <div class="col-md-3">
                            <label>@L("OrganizationUnit")</label>
                            <select id="OrganizationUnitFilter" class="form-control select2"></select>
                        </div>
                        <div class="col-md-3">
                            <label>@L("FileType")</label>
                            <select id="FileTypeFilter" class="form-control select2" multiple>
                                <option value=".pdf">PDF</option>
                                <option value=".docx">Word</option>
                                <option value=".xlsx">Excel</option>
                                <option value=".pptx">PowerPoint</option>
                            </select>
                        </div>
                    </div>
                    <div class="row mt-3">
                        <div class="col-md-3">
                            <label>@L("FromDate")</label>
                            <input type="date" id="FromDateFilter" class="form-control">
                        </div>
                        <div class="col-md-3">
                            <label>@L("ToDate")</label>
                            <input type="date" id="ToDateFilter" class="form-control">
                        </div>
                        <div class="col-md-6 d-flex align-items-end">
                            <button class="btn btn-success mr-2" type="button" id="ApplyFiltersButton">
                                <i class="fa fa-check mr-1"></i>@L("Apply")
                            </button>
                            <button class="btn btn-secondary" type="button" id="ClearFiltersButton">
                                <i class="fa fa-times mr-1"></i>@L("Clear")
                            </button>
                        </div>
                    </div>
                </div>

                <!-- Search results with highlights -->
                <div id="SearchResults" class="mt-3" style="display: none;">
                    <h5>@L("SearchResults") (<span id="SearchResultCount">0</span>)</h5>
                    <div id="SearchResultsList"></div>

                    <!-- Facets (filters based on results) -->
                    <div class="row mt-3">
                        <div class="col-md-12">
                            <h6>@L("RefineResults")</h6>
                            <div id="SearchFacets"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
```

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/Index.js`
```javascript
// Add search functionality
var _searchService = abp.services.app.projectFiles;  // Assume you added search methods to AppService
var _searchTimeout = null;

// Initialize search
$(document).ready(function() {
    initializeSearch();
});

function initializeSearch() {
    // Real-time search suggestions (autocomplete)
    $('#MainSearchInput').on('input', function() {
        clearTimeout(_searchTimeout);
        var query = $(this).val();

        if (query.length >= 3) {
            _searchTimeout = setTimeout(function() {
                loadSearchSuggestions(query);
            }, 300);  // Debounce 300ms
        } else {
            $('#SearchSuggestions').hide();
        }
    });

    // Execute search on Enter or button click
    $('#MainSearchInput').on('keypress', function(e) {
        if (e.which === 13) {
            executeSearch();
        }
    });

    $('#SearchButton').on('click', executeSearch);
    $('#ApplyFiltersButton').on('click', executeSearch);
    $('#ClearFiltersButton').on('click', clearFilters);

    // Hide suggestions when clicking outside
    $(document).on('click', function(e) {
        if (!$(e.target).closest('#MainSearchInput, #SearchSuggestions').length) {
            $('#SearchSuggestions').hide();
        }
    });
}

function loadSearchSuggestions(query) {
    _searchService.getSuggestionsFor Search({ query: query })
        .done(function(result) {
            if (result.length > 0) {
                var html = '';
                result.forEach(function(suggestion) {
                    html += '<a href="#" class="list-group-item list-group-item-action search-suggestion" data-query="' + suggestion + '">';
                    html += '<i class="fa fa-search mr-2"></i>' + suggestion;
                    html += '</a>';
                });
                $('#SearchSuggestions').html(html).show();

                // Handle suggestion click
                $('.search-suggestion').on('click', function(e) {
                    e.preventDefault();
                    var query = $(this).data('query');
                    $('#MainSearchInput').val(query);
                    $('#SearchSuggestions').hide();
                    executeSearch();
                });
            } else {
                $('#SearchSuggestions').hide();
            }
        });
}

function executeSearch() {
    var query = $('#MainSearchInput').val();

    if (!query || query.length < 2) {
        abp.message.warn(app.localize('SearchQueryTooShort'));
        return;
    }

    abp.ui.setBusy($('#SearchResults'));

    var searchInput = {
        query: query,
        documentTypes: $('#DocumentTypeFilter').val(),
        categories: $('#CategoryFilter').val(),
        organizationUnitId: $('#OrganizationUnitFilter').val(),
        fromDate: $('#FromDateFilter').val(),
        toDate: $('#ToDateFilter').val(),
        fileTypes: $('#FileTypeFilter').val(),
        maxResultCount: 50
    };

    _searchService.searchDocuments(searchInput)
        .done(function(result) {
            displaySearchResults(result);
        })
        .always(function() {
            abp.ui.clearBusy($('#SearchResults'));
        });
}

function displaySearchResults(result) {
    $('#SearchResultCount').text(result.totalCount);
    $('#SearchResults').show();

    if (result.items.length === 0) {
        $('#SearchResultsList').html('<p class="text-muted">' + app.localize('NoSearchResults') + '</p>');
        return;
    }

    var html = '<div class="list-group">';
    result.items.forEach(function(item) {
        html += '<a href="/App/ProjectFiles/ViewFile/' + item.id + '" class="list-group-item list-group-item-action">';
        html += '<div class="d-flex w-100 justify-content-between">';
        html += '<h5 class="mb-1">' + item.documentName + '</h5>';
        html += '<small class="text-muted">' + moment(item.creationTime).format('L') + '</small>';
        html += '</div>';
        html += '<p class="mb-1"><strong>' + app.localize('Code') + ':</strong> ' + (item.documentCode || '-') + '</p>';
        html += '<small class="text-muted"><i class="fa fa-file mr-1"></i>' + item.fileName + '</small>';

        // Show highlighted content snippets
        if (item.highlightedContent && item.highlightedContent.length > 0) {
            html += '<div class="mt-2 p-2 bg-light border-left border-warning">';
            html += '<small>' + item.highlightedContent[0] + '</small>';
            html += '</div>';
        }

        html += '<div class="mt-1">';
        html += '<span class="badge badge-primary mr-1">' + (item.documentTypeName || '-') + '</span>';
        html += '<span class="badge badge-secondary">' + (item.categoryName || '-') + '</span>';
        html += '<span class="badge badge-info ml-2"><i class="fa fa-star mr-1"></i>' + item.searchScore.toFixed(2) + '</span>';
        html += '</div>';
        html += '</a>';
    });
    html += '</div>';

    $('#SearchResultsList').html(html);

    // Display facets
    displaySearchFacets(result.facets);
}

function displaySearchFacets(facets) {
    if (!facets || Object.keys(facets).length === 0) {
        $('#SearchFacets').hide();
        return;
    }

    var html = '<div class="row">';

    for (var facetName in facets) {
        html += '<div class="col-md-3">';
        html += '<h6>' + app.localize(facetName) + '</h6>';
        html += '<div class="list-group">';

        facets[facetName].forEach(function(facet) {
            html += '<a href="#" class="list-group-item list-group-item-action facet-filter" data-facet="' + facetName + '" data-value="' + facet.value + '">';
            html += facet.value + ' <span class="badge badge-primary badge-pill">' + facet.count + '</span>';
            html += '</a>';
        });

        html += '</div></div>';
    }

    html += '</div>';

    $('#SearchFacets').html(html).show();

    // Handle facet click
    $('.facet-filter').on('click', function(e) {
        e.preventDefault();
        // Apply facet filter and re-search
        // Implementation depends on your UI design
    });
}

function clearFilters() {
    $('#DocumentTypeFilter').val(null).trigger('change');
    $('#CategoryFilter').val(null).trigger('change');
    $('#OrganizationUnitFilter').val(null).trigger('change');
    $('#FileTypeFilter').val(null).trigger('change');
    $('#FromDateFilter').val('');
    $('#ToDateFilter').val('');
}
```

**Configuration**:
```json
// appsettings.json
{
  "Azure": {
    "CognitiveSearch": {
      "Endpoint": "https://grc-document-search.search.windows.net",
      "Key": "YOUR_SEARCH_KEY_HERE"
    },
    "FormRecognizer": {
      "Endpoint": "https://grc-form-recognizer.cognitiveservices.azure.com/",
      "Key": "YOUR_FORM_RECOGNIZER_KEY_HERE"
    }
  }
}
```

#### Testing Checklist

- [ ] Search by document name returns results
- [ ] Search by document content returns results
- [ ] Search in PDF contents works (OCR)
- [ ] Search suggestions (autocomplete) work
- [ ] Advanced filters work (document type, category, date)
- [ ] Faceted search refines results
- [ ] Multi-tenancy isolation works (users only see their tenant's docs)
- [ ] Search highlights show matched terms
- [ ] Relevance ranking is sensible
- [ ] Performance: Search responds in <500ms for 10,000 documents

#### Deliverables

✅ Azure Cognitive Search configured
✅ Search service implemented
✅ OCR integration for PDFs and images
✅ Advanced search UI with filters
✅ Autocomplete/suggestions
✅ Faceted search
✅ Search result highlighting
✅ Multi-tenant search isolation

---

### Month 2: Check-Out/Check-In System

**Priority**: 🔴 **CRITICAL** - Prevents Data Loss

#### Overview
Implement formal check-out/check-in workflow to prevent simultaneous editing conflicts and data loss.

#### Database Changes

**Migration**: `AddCheckOutCheckInFields.cs`
```csharp
public partial class AddCheckOutCheckInFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsCheckedOut",
            table: "ProjectFiles",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<long>(
            name: "CheckedOutBy",
            table: "ProjectFiles",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "CheckedOutDate",
            table: "ProjectFiles",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "CheckOutExpiresDate",
            table: "ProjectFiles",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CheckOutComment",
            table: "ProjectFiles",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsWorkingCopy",
            table: "ProjectFiles",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<int>(
            name: "WorkingCopyOf",
            table: "ProjectFiles",
            nullable: true);

        // Add foreign keys
        migrationBuilder.CreateIndex(
            name: "IX_ProjectFiles_CheckedOutBy",
            table: "ProjectFiles",
            column: "CheckedOutBy");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectFiles_WorkingCopyOf",
            table: "ProjectFiles",
            column: "WorkingCopyOf");

        migrationBuilder.AddForeignKey(
            name: "FK_ProjectFiles_AbpUsers_CheckedOutBy",
            table: "ProjectFiles",
            column: "CheckedOutBy",
            principalTable: "AbpUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ProjectFiles_ProjectFiles_WorkingCopyOf",
            table: "ProjectFiles",
            column: "WorkingCopyOf",
            principalTable: "ProjectFiles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ProjectFiles_AbpUsers_CheckedOutBy",
            table: "ProjectFiles");

        migrationBuilder.DropForeignKey(
            name: "FK_ProjectFiles_ProjectFiles_WorkingCopyOf",
            table: "ProjectFiles");

        migrationBuilder.DropIndex(
            name: "IX_ProjectFiles_CheckedOutBy",
            table: "ProjectFiles");

        migrationBuilder.DropIndex(
            name: "IX_ProjectFiles_WorkingCopyOf",
            table: "ProjectFiles");

        migrationBuilder.DropColumn(name: "IsCheckedOut", table: "ProjectFiles");
        migrationBuilder.DropColumn(name: "CheckedOutBy", table: "ProjectFiles");
        migrationBuilder.DropColumn(name: "CheckedOutDate", table: "ProjectFiles");
        migrationBuilder.DropColumn(name: "CheckOutExpiresDate", table: "ProjectFiles");
        migrationBuilder.DropColumn(name: "CheckOutComment", table: "ProjectFiles");
        migrationBuilder.DropColumn(name: "IsWorkingCopy", table: "ProjectFiles");
        migrationBuilder.DropColumn(name: "WorkingCopyOf", table: "ProjectFiles");
    }
}
```

#### Entity Updates

**File**: `src/GRC.Core/WorkManagement/ProjectFile.cs`
```csharp
public class ProjectFile : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
{
    // ... existing fields ...

    // Check-Out/Check-In fields
    public virtual bool IsCheckedOut { get; set; }
    public virtual long? CheckedOutBy { get; set; }

    [ForeignKey("CheckedOutBy")]
    public virtual User CheckedOutByUser { get; set; }

    public virtual DateTime? CheckedOutDate { get; set; }
    public virtual DateTime? CheckOutExpiresDate { get; set; }
    public virtual string CheckOutComment { get; set; }

    // Working copy fields
    public virtual bool IsWorkingCopy { get; set; }
    public virtual int? WorkingCopyOf { get; set; }

    [ForeignKey("WorkingCopyOf")]
    public virtual ProjectFile WorkingCopyOfDocument { get; set; }
}
```

#### Application Service Methods

**File**: `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs`
```csharp
// Add these methods to ProjectFilesAppService

[AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
public async Task<CheckOutOutput> CheckOut(CheckOutInput input)
{
    var document = await _projectFileRepository.GetAsync(input.DocumentId);

    // Validate: Not already checked out
    if (document.IsCheckedOut)
    {
        if (document.CheckedOutBy == AbpSession.UserId)
        {
            throw new UserFriendlyException(L("DocumentAlreadyCheckedOutByYou"));
        }
        else
        {
            var user = await _lookup_userRepository.GetAsync(document.CheckedOutBy.Value);
            throw new UserFriendlyException(L("DocumentAlreadyCheckedOutBy", user.FullName));
        }
    }

    // Validate: Current version only
    if (!document.CurrentFile)
    {
        throw new UserFriendlyException(L("CanOnlyCheckOutCurrentVersion"));
    }

    // Create working copy
    var workingCopy = new ProjectFile
    {
        TenantId = document.TenantId,
        DocumentName = document.DocumentName + " (Working Copy)",
        DocumentCode = document.DocumentCode,
        DocumentNo = document.DocumentNo,
        DocumentTypeId = document.DocumentTypeId,
        DocumentCategoryId = document.DocumentCategoryId,
        OrganizationUnitId = document.OrganizationUnitId,
        Purpose = document.Purpose,
        Scope = document.Scope,
        Statement = document.Statement,
        Tags = document.Tags,
        Notes = document.Notes,
        Version = document.Version,
        FileExtension = document.FileExtension,
        ContentType = document.ContentType,
        FileName = document.FileName,
        FileSize = document.FileSize,
        FilePath = document.FilePath,
        Bytes = document.Bytes,
        IsWorkingCopy = true,
        WorkingCopyOf = document.Id,
        CurrentFile = false,
        ActiveFile = false
    };

    var workingCopyId = await _projectFileRepository.InsertAndGetIdAsync(workingCopy);

    // Set check-out flags on original
    document.IsCheckedOut = true;
    document.CheckedOutBy = AbpSession.UserId;
    document.CheckedOutDate = DateTime.Now;
    document.CheckOutExpiresDate = input.AutoUnlockAfterHours.HasValue
        ? DateTime.Now.AddHours(input.AutoUnlockAfterHours.Value)
        : (DateTime?)null;
    document.CheckOutComment = input.Comment;

    await _projectFileRepository.UpdateAsync(document);
    await CurrentUnitOfWork.SaveChangesAsync();

    // Notify other users
    await SendCheckOutNotificationAsync(document);

    return new CheckOutOutput
    {
        WorkingCopyId = workingCopyId,
        Message = L("DocumentCheckedOutSuccessfully")
    };
}

[AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
public async Task<CheckInOutput> CheckIn(CheckInInput input)
{
    var workingCopy = await _projectFileRepository.GetAsync(input.WorkingCopyId);

    // Validate: Is working copy
    if (!workingCopy.IsWorkingCopy || !workingCopy.WorkingCopyOf.HasValue)
    {
        throw new UserFriendlyException(L("NotAWorkingCopy"));
    }

    var originalDocument = await _projectFileRepository.GetAsync(workingCopy.WorkingCopyOf.Value);

    // Validate: Checked out by current user
    if (originalDocument.CheckedOutBy != AbpSession.UserId)
    {
        throw new UserFriendlyException(L("CanOnlyCheckInYourOwnCheckOut"));
    }

    // Create new version from working copy
    var newVersion = new ProjectFile
    {
        TenantId = originalDocument.TenantId,
        DocumentName = originalDocument.DocumentName,
        DocumentCode = originalDocument.DocumentCode,
        DocumentNo = originalDocument.DocumentNo,
        DocumentTypeId = originalDocument.DocumentTypeId,
        DocumentCategoryId = originalDocument.DocumentCategoryId,
        OrganizationUnitId = originalDocument.OrganizationUnitId,
        Purpose = workingCopy.Purpose,  // From working copy
        Scope = workingCopy.Scope,
        Statement = workingCopy.Statement,
        Tags = workingCopy.Tags,
        Notes = workingCopy.Notes + "\n\nCheck-In Comment: " + input.VersionComment,
        Version = input.NewVersionNumber,
        FileExtension = workingCopy.FileExtension,
        ContentType = workingCopy.ContentType,
        FileName = workingCopy.FileName,
        FileSize = workingCopy.FileSize,
        FilePath = workingCopy.FilePath,
        Bytes = workingCopy.Bytes,  // Updated file
        ParentId = originalDocument.Id,
        CurrentFile = true,
        ActiveFile = true,
        IsWorkingCopy = false
    };

    var newVersionId = await _projectFileRepository.InsertAndGetIdAsync(newVersion);

    // Update original: No longer current version
    originalDocument.CurrentFile = false;

    // Clear check-out flags
    originalDocument.IsCheckedOut = false;
    originalDocument.CheckedOutBy = null;
    originalDocument.CheckedOutDate = null;
    originalDocument.CheckOutExpiresDate = null;
    originalDocument.CheckOutComment = null;

    await _projectFileRepository.UpdateAsync(originalDocument);

    // Delete working copy
    await _projectFileRepository.DeleteAsync(workingCopy);

    await CurrentUnitOfWork.SaveChangesAsync();

    // Notify users
    await SendCheckInNotificationAsync(newVersion, input.VersionComment);

    // Update search index
    if (_documentSearchService != null)
    {
        await _documentSearchService.IndexDocumentAsync(newVersionId);
    }

    return new CheckInOutput
    {
        NewVersionId = newVersionId,
        Message = L("DocumentCheckedInSuccessfully")
    };
}

[AbpAuthorize(AppPermissions.Pages_ProjectFiles_Edit)]
public async Task UndoCheckOut(int documentId)
{
    var document = await _projectFileRepository.GetAsync(documentId);

    // Validate: Checked out by current user
    if (!document.IsCheckedOut)
    {
        throw new UserFriendlyException(L("DocumentNotCheckedOut"));
    }

    if (document.CheckedOutBy != AbpSession.UserId)
    {
        throw new UserFriendlyException(L("CanOnlyUndoYourOwnCheckOut"));
    }

    // Find and delete working copy
    var workingCopy = await _projectFileRepository.FirstOrDefaultAsync(
        w => w.IsWorkingCopy && w.WorkingCopyOf == documentId
    );

    if (workingCopy != null)
    {
        await _projectFileRepository.DeleteAsync(workingCopy);
    }

    // Clear check-out flags
    document.IsCheckedOut = false;
    document.CheckedOutBy = null;
    document.CheckedOutDate = null;
    document.CheckOutExpiresDate = null;
    document.CheckOutComment = null;

    await _projectFileRepository.UpdateAsync(document);
    await CurrentUnitOfWork.SaveChangesAsync();
}

public async Task<CheckOutStatusDto> GetCheckOutStatus(int documentId)
{
    var document = await _projectFileRepository.GetAsync(documentId);

    if (!document.IsCheckedOut)
    {
        return new CheckOutStatusDto
        {
            IsCheckedOut = false,
            CanCheckOut = document.CurrentFile,
            CanCheckIn = false,
            CanUndoCheckOut = false
        };
    }

    var isCurrentUser = document.CheckedOutBy == AbpSession.UserId;
    var checkedOutByUser = await _lookup_userRepository.GetAsync(document.CheckedOutBy.Value);

    return new CheckOutStatusDto
    {
        IsCheckedOut = true,
        CheckedOutBy = checkedOutByUser.FullName,
        CheckedOutDate = document.CheckedOutDate,
        CheckOutExpiresDate = document.CheckOutExpiresDate,
        CheckOutComment = document.CheckOutComment,
        IsCheckedOutByCurrentUser = isCurrentUser,
        CanCheckOut = false,
        CanCheckIn = isCurrentUser,
        CanUndoCheckOut = isCurrentUser
    };
}

private async Task SendCheckOutNotificationAsync(ProjectFile document)
{
    // Notify document followers or team members
    var notification = new UserNotification
    {
        Notification = new TenantNotification
        {
            NotificationName = "DocumentCheckedOut",
            Data = new DocumentCheckOutNotificationData
            {
                DocumentName = document.DocumentName,
                CheckedOutBy = (await _lookup_userRepository.GetAsync(AbpSession.UserId.Value)).FullName
            },
            Severity = NotificationSeverity.Info
        }
    };

    // Implement notification logic
}

private async Task SendCheckInNotificationAsync(ProjectFile newVersion, string comment)
{
    // Notify document followers or team members
    // Implementation similar to SendCheckOutNotificationAsync
}

// Background job to auto-unlock expired check-outs
public class CheckOutExpirationJob : BackgroundJob<CheckOutExpirationArgs>
{
    private readonly IRepository<ProjectFile> _repository;

    public CheckOutExpirationJob(IRepository<ProjectFile> repository)
    {
        _repository = repository;
    }

    public override void Execute(CheckOutExpirationArgs args)
    {
        var expiredCheckOuts = _repository.GetAllList(
            d => d.IsCheckedOut &&
                 d.CheckOutExpiresDate.HasValue &&
                 d.CheckOutExpiresDate.Value <= DateTime.Now
        );

        foreach (var doc in expiredCheckOuts)
        {
            // Auto-undo check-out
            doc.IsCheckedOut = false;
            doc.CheckedOutBy = null;
            doc.CheckedOutDate = null;
            doc.CheckOutExpiresDate = null;
            doc.CheckOutComment = null;

            // Delete working copy if exists
            var workingCopy = _repository.FirstOrDefault(
                w => w.IsWorkingCopy && w.WorkingCopyOf == doc.Id
            );
            if (workingCopy != null)
            {
                _repository.Delete(workingCopy);
            }

            _repository.Update(doc);
        }
    }
}
```

#### DTOs

**File**: `src/GRC.Application.Shared/WorkManagement/Dtos/CheckOutDtos.cs`
```csharp
public class CheckOutInput
{
    public int DocumentId { get; set; }
    public string Comment { get; set; }
    public int? AutoUnlockAfterHours { get; set; }  // Optional auto-unlock (e.g., 24 hours)
}

public class CheckOutOutput
{
    public int WorkingCopyId { get; set; }
    public string Message { get; set; }
}

public class CheckInInput
{
    public int WorkingCopyId { get; set; }
    public string VersionComment { get; set; }
    public string NewVersionNumber { get; set; }
}

public class CheckInOutput
{
    public int NewVersionId { get; set; }
    public string Message { get; set; }
}

public class CheckOutStatusDto
{
    public bool IsCheckedOut { get; set; }
    public string CheckedOutBy { get; set; }
    public DateTime? CheckedOutDate { get; set; }
    public DateTime? CheckOutExpiresDate { get; set; }
    public string CheckOutComment { get; set; }
    public bool IsCheckedOutByCurrentUser { get; set; }
    public bool CanCheckOut { get; set; }
    public bool CanCheckIn { get; set; }
    public bool CanUndoCheckOut { get; set; }
}
```

#### UI Implementation

**File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/Index.cshtml`
```html
<!-- Add to document list actions -->
<button class="btn btn-sm btn-warning check-out-btn" data-id="@item.Id" title="@L("CheckOut")">
    <i class="fa fa-lock mr-1"></i>@L("CheckOut")
</button>

<button class="btn btn-sm btn-success check-in-btn" data-id="@item.Id" title="@L("CheckIn")" style="display: none;">
    <i class="fa fa-unlock mr-1"></i>@L("CheckIn")
</button>

<button class="btn btn-sm btn-secondary undo-check-out-btn" data-id="@item.Id" title="@L("UndoCheckOut")" style="display: none;">
    <i class="fa fa-undo mr-1"></i>@L("UndoCheckOut")
</button>

<!-- Check-out status banner -->
<div class="alert alert-warning check-out-banner" data-id="@item.Id" style="display: none;">
    <i class="fa fa-lock mr-2"></i>
    <strong>@L("CheckedOut"):</strong>
    <span class="checked-out-info"></span>
</div>
```

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/Index.js`
```javascript
// Initialize check-out/check-in buttons
function initializeCheckOutCheckIn() {
    // Check status for all documents
    $('.document-row').each(function() {
        var documentId = $(this).data('id');
        updateCheckOutStatus(documentId);
    });

    // Check-Out button click
    $(document).on('click', '.check-out-btn', function() {
        var documentId = $(this).data('id');
        showCheckOutDialog(documentId);
    });

    // Check-In button click
    $(document).on('click', '.check-in-btn', function() {
        var documentId = $(this).data('id');
        showCheckInDialog(documentId);
    });

    // Undo Check-Out button click
    $(document).on('click', '.undo-check-out-btn', function() {
        var documentId = $(this).data('id');
        confirmUndoCheckOut(documentId);
    });
}

function updateCheckOutStatus(documentId) {
    _projectFilesService.getCheckOutStatus(documentId)
        .done(function(status) {
            var $row = $('.document-row[data-id="' + documentId + '"]');

            if (status.isCheckedOut) {
                // Show check-out banner
                var bannerText = status.checkedOutBy + ' ' +
                                app.localize('On') + ' ' +
                                moment(status.checkedOutDate).format('L LT');

                $row.find('.checked-out-info').text(bannerText);
                $row.find('.check-out-banner').show();

                // Show appropriate buttons
                $row.find('.check-out-btn').hide();

                if (status.isCheckedOutByCurrentUser) {
                    $row.find('.check-in-btn').show();
                    $row.find('.undo-check-out-btn').show();
                } else {
                    $row.find('.check-in-btn').hide();
                    $row.find('.undo-check-out-btn').hide();
                }
            } else {
                // Hide banner, show check-out button
                $row.find('.check-out-banner').hide();

                if (status.canCheckOut) {
                    $row.find('.check-out-btn').show();
                } else {
                    $row.find('.check-out-btn').hide();
                }

                $row.find('.check-in-btn').hide();
                $row.find('.undo-check-out-btn').hide();
            }
        });
}

function showCheckOutDialog(documentId) {
    abp.message.confirm(
        app.localize('CheckOutConfirmMessage'),
        app.localize('CheckOut'),
        function(isConfirmed) {
            if (isConfirmed) {
                var comment = prompt(app.localize('CheckOutCommentOptional'));

                abp.ui.setBusy();
                _projectFilesService.checkOut({
                    documentId: documentId,
                    comment: comment,
                    autoUnlockAfterHours: 24  // Auto-unlock after 24 hours
                })
                .done(function(result) {
                    abp.notify.success(result.message);
                    updateCheckOutStatus(documentId);
                })
                .always(function() {
                    abp.ui.clearBusy();
                });
            }
        }
    );
}

function showCheckInDialog(documentId) {
    // Show modal with version comment input
    var html = '<div class="form-group">';
    html += '<label>' + app.localize('VersionNumber') + '</label>';
    html += '<input type="text" id="VersionNumber" class="form-control" placeholder="1.1">';
    html += '</div>';
    html += '<div class="form-group">';
    html += '<label>' + app.localize('VersionComment') + ' *</label>';
    html += '<textarea id="VersionComment" class="form-control" rows="3" required></textarea>';
    html += '</div>';

    abp.message.confirm(
        html,
        app.localize('CheckIn'),
        function(isConfirmed) {
            if (isConfirmed) {
                var versionNumber = $('#VersionNumber').val();
                var versionComment = $('#VersionComment').val();

                if (!versionComment) {
                    abp.message.warn(app.localize('VersionCommentRequired'));
                    return;
                }

                abp.ui.setBusy();
                _projectFilesService.checkIn({
                    workingCopyId: documentId,  // This would be the working copy ID
                    versionComment: versionComment,
                    newVersionNumber: versionNumber
                })
                .done(function(result) {
                    abp.notify.success(result.message);
                    // Refresh document list
                    getProjectFiles();
                })
                .always(function() {
                    abp.ui.clearBusy();
                });
            }
        }
    );
}

function confirmUndoCheckOut(documentId) {
    abp.message.confirm(
        app.localize('UndoCheckOutConfirmMessage'),
        app.localize('UndoCheckOut'),
        function(isConfirmed) {
            if (isConfirmed) {
                abp.ui.setBusy();
                _projectFilesService.undoCheckOut(documentId)
                    .done(function() {
                        abp.notify.success(app.localize('CheckOutUndone'));
                        updateCheckOutStatus(documentId);
                    })
                    .always(function() {
                        abp.ui.clearBusy();
                    });
            }
        }
    );
}

// Call on page load
$(document).ready(function() {
    initializeCheckOutCheckIn();
});
```

#### Testing Checklist

- [ ] User can check out a document
- [ ] Working copy is created
- [ ] Original document shows "checked out" status
- [ ] Other users see "checked out by [Name]" message
- [ ] Other users cannot check out the same document
- [ ] User can edit working copy
- [ ] User can check in with version comment
- [ ] New version is created from working copy
- [ ] Working copy is deleted after check-in
- [ ] Check-out status is cleared
- [ ] User can undo check-out (discard changes)
- [ ] Auto-unlock works after expiration time
- [ ] Multi-tenancy: Users only see their tenant's documents

#### Deliverables

✅ Database schema with check-out fields
✅ Check-out/check-in application service methods
✅ Working copy management
✅ UI with check-out status indicators
✅ Automatic expiration job
✅ Notifications for check-out/check-in events

---

### Month 3: Document Viewer Integration

**Priority**: 🔴 **CRITICAL** - Major UX Improvement

#### Overview
Enable in-browser viewing of documents (PDF, Word, Excel, images) without downloading.

#### Technology Decision

**Phase 1: Syncfusion PDF Viewer** (Week 1) - Already Licensed!
- **Why**: You already have Syncfusion license, quick win for PDFs
- **Cost**: $0 (included)
- **Features**: PDF viewing, annotations, form filling, search within PDF

**Phase 2: GroupDocs.Viewer** (Week 2-3) - Comprehensive Solution
- **Why**: Supports 170+ file formats (Office, CAD, images, etc.)
- **Cost**: ~$1,500/year per developer
- **Features**: View all formats, extract pages, rotate, zoom, thumbnails

**Phase 3: Office Online Integration** (Week 4) - Optional
- **Why**: Full editing in browser
- **Cost**: Requires Microsoft 365 E3 (~$20/user/month)
- **Features**: Real-time co-authoring, full Office experience

#### Week 1: Syncfusion PDF Viewer

**File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/ViewFile.cshtml`
```cshtml
@using GRC.Web.Areas.App.Models.ProjectFiles
@model ViewFileViewModel

@section Scripts {
    <script src="~/lib/syncfusion/ej2-pdfviewer.min.js"></script>
}

@section Styles {
    <link href="~/lib/syncfusion/ej2-pdfviewer.css" rel="stylesheet" />
}

<div class="content d-flex flex-column flex-column-fluid">
    <abp-page-subheader title="@L("ViewDocument")" description="@Model.Document.DocumentName">
        <button class="btn btn-primary" onclick="downloadDocument()">
            <i class="fa fa-download mr-1"></i>@L("Download")
        </button>
        <button class="btn btn-secondary" onclick="printDocument()">
            <i class="fa fa-print mr-1"></i>@L("Print")
        </button>
    </abp-page-subheader>

    <div class="d-flex flex-column-fluid">
        <div class="container">
            <div class="card">
                <div class="card-body p-0">
                    @if (Model.Document.FileExtension.ToLower() == ".pdf")
                    {
                        <!-- Syncfusion PDF Viewer -->
                        <ejs-pdfviewer id="pdfviewer"
                                       documentPath="@Url.Action("GetDocument", "ProjectFiles", new { id = Model.Document.Id })"
                                       serviceUrl="/api/PdfViewer"
                                       enableAnnotation="true"
                                       enableFormFields="true"
                                       enableTextSearch="true"
                                       enablePrint="true"
                                       enableDownload="true"
                                       height="800px">
                        </ejs-pdfviewer>
                    }
                    else if (Model.IsImage)
                    {
                        <!-- Image Viewer -->
                        <div class="text-center p-5">
                            <img src="@Url.Action("GetDocument", "ProjectFiles", new { id = Model.Document.Id })"
                                 alt="@Model.Document.FileName"
                                 class="img-fluid"
                                 style="max-height: 800px;" />
                        </div>
                    }
                    else
                    {
                        <!-- Fallback: Download message -->
                        <div class="text-center p-5">
                            <i class="fa fa-file fa-5x text-muted mb-3"></i>
                            <p class="text-muted">@L("PreviewNotAvailable")</p>
                            <button class="btn btn-primary" onclick="downloadDocument()">
                                <i class="fa fa-download mr-1"></i>@L("DownloadToView")
                            </button>
                        </div>
                    }
                </div>
            </div>

            <!-- Document metadata sidebar -->
            <div class="card mt-3">
                <div class="card-header">
                    <h3 class="card-title">@L("DocumentInformation")</h3>
                </div>
                <div class="card-body">
                    <table class="table table-sm">
                        <tr>
                            <th>@L("DocumentName")</th>
                            <td>@Model.Document.DocumentName</td>
                        </tr>
                        <tr>
                            <th>@L("DocumentCode")</th>
                            <td>@Model.Document.DocumentCode</td>
                        </tr>
                        <tr>
                            <th>@L("FileName")</th>
                            <td>@Model.Document.FileName</td>
                        </tr>
                        <tr>
                            <th>@L("FileSize")</th>
                            <td>@((Model.Document.FileSize / 1024.0).ToString("N2")) KB</td>
                        </tr>
                        <tr>
                            <th>@L("Version")</th>
                            <td>@Model.Document.Version</td>
                        </tr>
                        <tr>
                            <th>@L("CreationTime")</th>
                            <td>@Model.Document.CreationTime.ToString("g")</td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>
</div>

<script>
    function downloadDocument() {
        window.location.href = '@Url.Action("DownloadFile", "ProjectFiles", new { id = Model.Document.Id })';
    }

    function printDocument() {
        var pdfViewer = document.getElementById('pdfviewer').ej2_instances[0];
        if (pdfViewer) {
            pdfViewer.print.print();
        }
    }
</script>
```

**Controller Method**:
```csharp
public async Task<IActionResult> GetDocument(int id)
{
    var document = await _projectFileRepository.GetAsync(id);

    // Check permissions
    if (!await IsUserAuthorizedToView(document))
    {
        return Unauthorized();
    }

    // Return file bytes
    return File(document.Bytes, document.ContentType);
}
```

#### Week 2-3: GroupDocs.Viewer for All Formats

**NuGet Package**:
```bash
dotnet add package GroupDocs.Viewer --version 23.12.0
```

**Configuration**:
```csharp
// Startup.cs
services.AddSingleton<GroupDocs.Viewer.Viewer>();
```

**API Controller**:
```csharp
[ApiController]
[Route("api/[controller]")]
public class DocumentViewerController : ControllerBase
{
    private readonly IRepository<ProjectFile> _projectFileRepository;

    public DocumentViewerController(IRepository<ProjectFile> projectFileRepository)
    {
        _projectFileRepository = projectFileRepository;
    }

    [HttpGet("view/{documentId}")]
    public async Task<IActionResult> ViewDocument(int documentId, [FromQuery] string format = "html")
    {
        var document = await _projectFileRepository.GetAsync(documentId);

        using (var stream = new MemoryStream(document.Bytes))
        using (var viewer = new GroupDocs.Viewer.Viewer(stream))
        {
            var viewOptions = format.ToLower() switch
            {
                "pdf" => new PdfViewOptions(stream => new MemoryStream()),
                "png" => new PngViewOptions(pageNumber => new MemoryStream()),
                _ => new HtmlViewOptions(pageNumber => new MemoryStream(), (pageNumber, stream) => { })
            };

            viewer.View(viewOptions);

            // Return rendered output
            return File(stream.ToArray(), GetContentType(format));
        }
    }

    [HttpGet("pages/{documentId}")]
    public async Task<IActionResult> GetPageCount(int documentId)
    {
        var document = await _projectFileRepository.GetAsync(documentId);

        using (var stream = new MemoryStream(document.Bytes))
        using (var viewer = new GroupDocs.Viewer.Viewer(stream))
        {
            var viewInfo = viewer.GetViewInfo(ViewInfoOptions.ForHtmlView());
            return Ok(new { pageCount = viewInfo.Pages.Count });
        }
    }

    private string GetContentType(string format)
    {
        return format.ToLower() switch
        {
            "pdf" => "application/pdf",
            "png" => "image/png",
            _ => "text/html"
        };
    }
}
```

**UI Integration**:
```html
<!-- Universal document viewer -->
<div id="document-viewer" style="height: 800px; border: 1px solid #ddd;"></div>

<script>
    function loadDocument(documentId) {
        fetch('/api/DocumentViewer/view/' + documentId + '?format=html')
            .then(response => response.text())
            .then(html => {
                document.getElementById('document-viewer').innerHTML = html;
            });
    }

    // Load document on page load
    loadDocument(@Model.DocumentId);
</script>
```

#### Week 4: Document Thumbnails

**Background Job**:
```csharp
public class ThumbnailGenerationJob : BackgroundJob<ThumbnailGenerationArgs>
{
    private readonly IRepository<ProjectFile> _projectFileRepository;

    public override async Task ExecuteAsync(ThumbnailGenerationArgs args)
    {
        var document = await _projectFileRepository.GetAsync(args.DocumentId);

        using (var stream = new MemoryStream(document.Bytes))
        using (var viewer = new GroupDocs.Viewer.Viewer(stream))
        {
            var viewOptions = new PngViewOptions(pageNumber =>
                File.Create($"thumbnails/{document.Id}_thumb.png")
            );

            viewOptions.Width = 200;
            viewOptions.Height = 200;

            viewer.View(viewOptions, 1);  // First page only
        }

        // Save thumbnail path to database
        document.ThumbnailPath = $"thumbnails/{document.Id}_thumb.png";
        await _projectFileRepository.UpdateAsync(document);
    }
}

// Trigger after document upload
await BackgroundJobManager.EnqueueAsync<ThumbnailGenerationJob, ThumbnailGenerationArgs>(
    new ThumbnailGenerationArgs { DocumentId = documentId }
);
```

#### Testing Checklist

- [ ] PDF files display in Syncfusion viewer
- [ ] Can annotate PDFs
- [ ] Can search within PDFs
- [ ] Can print PDFs
- [ ] Office documents display (Word, Excel, PowerPoint)
- [ ] Images display correctly
- [ ] CAD files display (if needed)
- [ ] Thumbnails generate automatically
- [ ] Thumbnails display in document list
- [ ] Viewer works on mobile devices
- [ ] Multi-tenancy isolation works
- [ ] Performance: Large files (50MB+) load in <5 seconds

#### Deliverables

✅ Syncfusion PDF Viewer integrated
✅ GroupDocs.Viewer for all file types
✅ Document thumbnails generation
✅ Preview pane in document list
✅ Mobile-responsive viewer
✅ Print and download from viewer

---

## Success Metrics - Phase 1

After completing Phase 1 (Months 1-3), measure:

| Metric | Before | Target | How to Measure |
|--------|--------|--------|----------------|
| **User Search Success Rate** | N/A | >80% | Survey: "Did you find what you were looking for?" |
| **Average Search Time** | N/A | <30 seconds | Google Analytics or custom tracking |
| **Check-Out Conflicts** | Unknown | 0 per month | Log check-out failures |
| **Download-to-View Ratio** | 100% | <30% | Track downloads vs in-browser views |
| **User Satisfaction** | N/A | >4/5 | Monthly survey |
| **Overall DMS Score** | 7.5/10 | **8.5/10** | Feature audit |

**Expected Outcome**: After Phase 1, you should reach **8.5/10** - firmly in **Tier 2 upper range**, close to Tier 1.

---

*Continued in next document...*

**END OF PHASE 1**
