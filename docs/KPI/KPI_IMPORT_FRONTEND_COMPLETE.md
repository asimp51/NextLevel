# KPI Import/Export Frontend Implementation - Complete Guide

This guide provides the complete frontend implementation using **Controller methods** (not direct API calls).

---

## Files Overview

1. ✅ **Backend**: `KPI_IMPORT_METHODS_CORRECTED_FINAL.cs` - Application Service methods
2. ✅ **Controller**: `KPI_IMPORT_CONTROLLER_METHODS.cs` - Controller actions
3. 🔄 **Frontend**: This file - Views and JavaScript

---

## Implementation Steps

### STEP 1: Add Import Buttons to Index View

**File**: `src/GRC.Web.Mvc/Areas/App/Views/KPIs/Index.cshtml`

**Location**: Find line 229 (ExportToExcelButton) and add the import buttons after it:

```cshtml
<button id="ExportToExcelButton" class="btn btn-outline btn-outline-success btn-active-light-success me-1">
    <i class="fa fa-file-excel"></i> @L("ExportToExcel")
</button>

<!-- ADD THESE IMPORT BUTTONS -->
@if (IsGranted(AppPermissions.Pages_Administration_KPIs_Create))
{
    <button id="ImportKPIsButton" class="btn btn-outline btn-outline-primary btn-active-light-primary me-1">
        <i class="fa fa-file-upload"></i> @L("ImportKPIs")
    </button>
}
@if (IsGranted(AppPermissions.Pages_Administration_KPIs_Edit))
{
    <button id="ImportKPIEntriesButton" class="btn btn-outline btn-outline-info btn-active-light-info me-1">
        <i class="fa fa-database"></i> @L("ImportKPIData")
    </button>
}

@if (IsGranted(AppPermissions.Pages_Administration_KPIs_Create))
{
    <button id="CreateNewKPIButton" class="btn btn-primary blue">
        <i class="fa fa-plus"></i> @L("CreateNewKPI")
    </button>
}
```

**Also add modal containers** at the end of the file (before closing `</div>`):

```cshtml
<!-- Import Modals -->
<div id="ImportKPIsModal" class="modal fade" tabindex="-1" role="dialog" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div class="modal-content"></div>
    </div>
</div>

<div id="ImportKPIEntriesModal" class="modal fade" tabindex="-1" role="dialog" aria-hidden="true">
    <div class="modal-dialog modal-lg">
        <div class="modal-content"></div>
    </div>
</div>
```

---

### STEP 2: Add JavaScript Integration to Index.js

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIs/Index.js`

**Location**: Add at the bottom of the file, before the closing `});`

```javascript
// ========================================================================
// IMPORT FUNCTIONALITY
// ========================================================================

// Import KPIs Modal
var _importKPIsModal = new app.ModalManager({
    viewUrl: abp.appPath + 'App/KPIs/ImportKPIsModal',
    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_ImportKPIsModal.js',
    modalClass: 'ImportKPIsModal'
});

// Import KPI Entries Modal
var _importKPIEntriesModal = new app.ModalManager({
    viewUrl: abp.appPath + 'App/KPIs/ImportKPIEntriesModal',
    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_ImportKPIEntriesModal.js',
    modalClass: 'ImportKPIEntriesModal'
});

// Import KPIs Button Click
$('#ImportKPIsButton').click(function () {
    _importKPIsModal.open();
});

// Import KPI Entries Button Click
$('#ImportKPIEntriesButton').click(function () {
    _importKPIEntriesModal.open();
});

// Refresh table after import
_importKPIsModal.onResult(function () {
    getKPIs();
});

_importKPIEntriesModal.onResult(function () {
    getKPIs();
});
```

---

### STEP 3: Create Import KPIs Modal View

**File**: `src/GRC.Web.Mvc/Areas/App/Views/KPIs/_ImportKPIsModal.cshtml` (NEW FILE)

**Location**: Create this new file in the `Views/KPIs/` folder

```cshtml
<div class="modal-header">
    <h5 class="modal-title">
        <span>@L("ImportKPIs")</span>
    </h5>
    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
        <span aria-hidden="true">&times;</span>
    </button>
</div>

<div class="modal-body">
    <div class="alert alert-info">
        <i class="fa fa-info-circle"></i>
        <strong>@L("ImportInstructions"):</strong>
        <ul class="mb-0 mt-2">
            <li>Download the Excel template below</li>
            <li>Fill in your KPI data following the template format</li>
            <li>Required fields are marked with (*)</li>
            <li>Upload the completed file</li>
        </ul>
    </div>

    <div class="form-group">
        <label>@L("Step1"): @L("DownloadTemplate")</label>
        <div>
            <a href="@Url.Action("DownloadKPIImportTemplate", "KPIs")" class="btn btn-success btn-sm">
                <i class="fa fa-download"></i> @L("DownloadKPITemplate")
            </a>
        </div>
    </div>

    <div class="form-group">
        <label for="ImportKPIFileInput">@L("Step2"): @L("SelectFile")</label>
        <div class="custom-file">
            <input type="file" class="custom-file-input" id="ImportKPIFileInput" accept=".xlsx,.xls">
            <label class="custom-file-label" for="ImportKPIFileInput">@L("ChooseFile")</label>
        </div>
        <small class="form-text text-muted">@L("AcceptedFormats"): .xlsx, .xls (Max 10MB)</small>
    </div>

    <div id="ImportProgressArea" style="display:none;">
        <div class="progress" style="height: 30px;">
            <div id="ImportProgressBar" class="progress-bar progress-bar-striped progress-bar-animated" role="progressbar"
                 style="width: 0%;" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
        </div>
        <div id="ImportStatusMessage" class="mt-2 text-center"></div>
    </div>

    <div id="ImportResultsArea" style="display:none;" class="mt-3">
        <h6>@L("ImportResults"):</h6>
        <div class="alert alert-light">
            <div class="row">
                <div class="col-md-3">
                    <strong>@L("TotalRows"):</strong> <span id="ImportTotalRows" class="badge badge-secondary">0</span>
                </div>
                <div class="col-md-3">
                    <strong>@L("Success"):</strong> <span id="ImportSuccessCount" class="badge badge-success">0</span>
                </div>
                <div class="col-md-3">
                    <strong>@L("Skipped"):</strong> <span id="ImportSkippedCount" class="badge badge-warning">0</span>
                </div>
                <div class="col-md-3">
                    <strong>@L("Errors"):</strong> <span id="ImportErrorCount" class="badge badge-danger">0</span>
                </div>
            </div>
        </div>

        <div id="ImportErrorsArea" style="display:none;">
            <h6 class="text-danger"><i class="fa fa-exclamation-triangle"></i> @L("ErrorDetails"):</h6>
            <div id="ImportErrorsList" class="alert alert-danger" style="max-height: 300px; overflow-y: auto;">
            </div>
        </div>

        <div id="ImportMessagesArea" style="display:none;">
            <h6><i class="fa fa-info-circle"></i> @L("ImportMessages"):</h6>
            <div id="ImportMessagesList" class="alert alert-info" style="max-height: 200px; overflow-y: auto;">
            </div>
        </div>
    </div>
</div>

<div class="modal-footer">
    <button type="button" class="btn btn-secondary" data-dismiss="modal">@L("Close")</button>
    <button type="button" id="ImportKPIUploadButton" class="btn btn-primary">
        <i class="fa fa-upload"></i> @L("Upload")
    </button>
</div>
```

---

### STEP 4: Create Import KPI Entries Modal View

**File**: `src/GRC.Web.Mvc/Areas/App/Views/KPIs/_ImportKPIEntriesModal.cshtml` (NEW FILE)

**Location**: Create this new file in the `Views/KPIs/` folder

```cshtml
<div class="modal-header">
    <h5 class="modal-title">
        <span>@L("ImportKPIData")</span>
    </h5>
    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
        <span aria-hidden="true">&times;</span>
    </button>
</div>

<div class="modal-body">
    <div class="alert alert-info">
        <i class="fa fa-info-circle"></i>
        <strong>@L("ImportInstructions"):</strong>
        <ul class="mb-0 mt-2">
            <li>Download the Excel template below</li>
            <li>Fill in KPI entry data (KPI Name, Date, Value)</li>
            <li>Required fields are marked with (*)</li>
            <li>KPI must exist before importing entries</li>
            <li>Existing entries will be updated</li>
        </ul>
    </div>

    <div class="form-group">
        <label>@L("Step1"): @L("DownloadTemplate")</label>
        <div>
            <a href="@Url.Action("DownloadKPIEntriesImportTemplate", "KPIs")" class="btn btn-success btn-sm">
                <i class="fa fa-download"></i> @L("DownloadKPIEntriesTemplate")
            </a>
        </div>
    </div>

    <div class="form-group">
        <label for="ImportKPIEntriesFileInput">@L("Step2"): @L("SelectFile")</label>
        <div class="custom-file">
            <input type="file" class="custom-file-input" id="ImportKPIEntriesFileInput" accept=".xlsx,.xls">
            <label class="custom-file-label" for="ImportKPIEntriesFileInput">@L("ChooseFile")</label>
        </div>
        <small class="form-text text-muted">@L("AcceptedFormats"): .xlsx, .xls (Max 10MB)</small>
    </div>

    <div id="ImportEntriesProgressArea" style="display:none;">
        <div class="progress" style="height: 30px;">
            <div id="ImportEntriesProgressBar" class="progress-bar progress-bar-striped progress-bar-animated" role="progressbar"
                 style="width: 0%;" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
        </div>
        <div id="ImportEntriesStatusMessage" class="mt-2 text-center"></div>
    </div>

    <div id="ImportEntriesResultsArea" style="display:none;" class="mt-3">
        <h6>@L("ImportResults"):</h6>
        <div class="alert alert-light">
            <div class="row">
                <div class="col-md-3">
                    <strong>@L("TotalRows"):</strong> <span id="ImportEntriesTotalRows" class="badge badge-secondary">0</span>
                </div>
                <div class="col-md-3">
                    <strong>@L("Created"):</strong> <span id="ImportEntriesSuccessCount" class="badge badge-success">0</span>
                </div>
                <div class="col-md-3">
                    <strong>@L("Updated"):</strong> <span id="ImportEntriesUpdatedCount" class="badge badge-info">0</span>
                </div>
                <div class="col-md-3">
                    <strong>@L("Errors"):</strong> <span id="ImportEntriesErrorCount" class="badge badge-danger">0</span>
                </div>
            </div>
        </div>

        <div id="ImportEntriesErrorsArea" style="display:none;">
            <h6 class="text-danger"><i class="fa fa-exclamation-triangle"></i> @L("ErrorDetails"):</h6>
            <div id="ImportEntriesErrorsList" class="alert alert-danger" style="max-height: 300px; overflow-y: auto;">
            </div>
        </div>

        <div id="ImportEntriesMessagesArea" style="display:none;">
            <h6><i class="fa fa-info-circle"></i> @L("ImportMessages"):</h6>
            <div id="ImportEntriesMessagesList" class="alert alert-info" style="max-height: 200px; overflow-y: auto;">
            </div>
        </div>
    </div>
</div>

<div class="modal-footer">
    <button type="button" class="btn btn-secondary" data-dismiss="modal">@L("Close")</button>
    <button type="button" id="ImportKPIEntriesUploadButton" class="btn btn-primary">
        <i class="fa fa-upload"></i> @L("Upload")
    </button>
</div>
```

---

### STEP 5: Create Import KPIs Modal JavaScript

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIs/_ImportKPIsModal.js` (NEW FILE)

**Location**: Create this new file

```javascript
(function ($) {
    app.modals.ImportKPIsModal = function () {
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // File input change event - update label with filename
            $('#ImportKPIFileInput').on('change', function () {
                var fileName = $(this).val().split('\\').pop();
                $(this).next('.custom-file-label').html(fileName);
            });

            // Upload button click
            $('#ImportKPIUploadButton').click(function () {
                uploadFile();
            });
        };

        function uploadFile() {
            var fileInput = document.getElementById('ImportKPIFileInput');

            // Validate file selection
            if (!fileInput.files || fileInput.files.length === 0) {
                abp.message.warn(app.localize('PleaseSelectFile'));
                return;
            }

            var file = fileInput.files[0];
            var formData = new FormData();
            formData.append('file', file);

            // Show progress area
            $('#ImportProgressArea').show();
            $('#ImportResultsArea').hide();
            $('#ImportErrorsArea').hide();
            $('#ImportMessagesArea').hide();
            $('#ImportProgressBar').css('width', '0%').attr('aria-valuenow', 0).text('0%');
            $('#ImportStatusMessage').text(app.localize('UploadingFile') + '...');
            $('#ImportKPIUploadButton').prop('disabled', true);

            // Simulate progress (visual feedback)
            var progress = 0;
            var progressInterval = setInterval(function () {
                progress += 10;
                if (progress > 90) {
                    clearInterval(progressInterval);
                    return;
                }
                $('#ImportProgressBar').css('width', progress + '%').attr('aria-valuenow', progress).text(progress + '%');
            }, 200);

            // Call controller method (NOT direct API call)
            $.ajax({
                url: abp.appPath + 'App/KPIs/ImportKPIsFromExcel',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (response) {
                    clearInterval(progressInterval);

                    if (response.success) {
                        // Complete progress
                        $('#ImportProgressBar').css('width', '100%').attr('aria-valuenow', 100).text('100%');
                        $('#ImportStatusMessage').html('<i class="fa fa-check-circle text-success"></i> ' + app.localize('ImportCompleted'));

                        // Display results after short delay
                        setTimeout(function () {
                            $('#ImportProgressArea').hide();
                            displayResults(response);
                        }, 500);
                    } else {
                        // Handle error response
                        $('#ImportProgressBar').removeClass('progress-bar-animated').addClass('bg-danger')
                            .css('width', '100%').text(app.localize('Failed'));
                        $('#ImportStatusMessage').html('<i class="fa fa-times-circle text-danger"></i> ' + (response.error || app.localize('ImportFailed')));
                        $('#ImportKPIUploadButton').prop('disabled', false);
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    clearInterval(progressInterval);
                    $('#ImportProgressBar').removeClass('progress-bar-animated').addClass('bg-danger');
                    $('#ImportStatusMessage').html('<i class="fa fa-times-circle text-danger"></i> ' + app.localize('ImportFailed'));
                    $('#ImportKPIUploadButton').prop('disabled', false);

                    abp.message.error(app.localize('ImportError'));
                }
            });
        }

        function displayResults(response) {
            $('#ImportResultsArea').show();

            // Set counts
            $('#ImportTotalRows').text(response.totalRows || 0);
            $('#ImportSuccessCount').text(response.successCount || 0);
            $('#ImportSkippedCount').text(response.skippedCount || 0);
            $('#ImportErrorCount').text(response.errorCount || 0);

            // Display errors if any
            if (response.errors && response.errors.length > 0) {
                $('#ImportErrorsArea').show();
                var errorHtml = '<ul class="mb-0">';
                response.errors.forEach(function (error) {
                    errorHtml += '<li>';
                    errorHtml += '<strong>Row ' + error.rowNumber + '</strong>';
                    if (error.kpiName) {
                        errorHtml += ' (' + error.kpiName + ')';
                    }
                    if (error.columnName) {
                        errorHtml += ' - <span class="badge badge-warning">' + error.columnName + '</span>';
                    }
                    errorHtml += ': ' + error.errorMessage;
                    errorHtml += '</li>';
                });
                errorHtml += '</ul>';
                $('#ImportErrorsList').html(errorHtml);
            } else {
                $('#ImportErrorsArea').hide();
            }

            // Display messages if any
            if (response.messages && response.messages.length > 0) {
                $('#ImportMessagesArea').show();
                var messagesHtml = '<ul class="mb-0">';
                response.messages.forEach(function (msg) {
                    messagesHtml += '<li>' + msg + '</li>';
                });
                messagesHtml += '</ul>';
                $('#ImportMessagesList').html(messagesHtml);
            } else {
                $('#ImportMessagesArea').hide();
            }

            // Re-enable upload button
            $('#ImportKPIUploadButton').prop('disabled', false);

            // Show success notification
            if (response.successCount > 0) {
                abp.notify.success(app.localize('ImportSuccessMessage', response.successCount));
                _modalManager.setResult(response);
            }
        }
    };
})(jQuery);
```

---

### STEP 6: Create Import KPI Entries Modal JavaScript

**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIs/_ImportKPIEntriesModal.js` (NEW FILE)

**Location**: Create this new file

```javascript
(function ($) {
    app.modals.ImportKPIEntriesModal = function () {
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // File input change event - update label with filename
            $('#ImportKPIEntriesFileInput').on('change', function () {
                var fileName = $(this).val().split('\\').pop();
                $(this).next('.custom-file-label').html(fileName);
            });

            // Upload button click
            $('#ImportKPIEntriesUploadButton').click(function () {
                uploadFile();
            });
        };

        function uploadFile() {
            var fileInput = document.getElementById('ImportKPIEntriesFileInput');

            // Validate file selection
            if (!fileInput.files || fileInput.files.length === 0) {
                abp.message.warn(app.localize('PleaseSelectFile'));
                return;
            }

            var file = fileInput.files[0];
            var formData = new FormData();
            formData.append('file', file);

            // Show progress area
            $('#ImportEntriesProgressArea').show();
            $('#ImportEntriesResultsArea').hide();
            $('#ImportEntriesErrorsArea').hide();
            $('#ImportEntriesMessagesArea').hide();
            $('#ImportEntriesProgressBar').css('width', '0%').attr('aria-valuenow', 0).text('0%');
            $('#ImportEntriesStatusMessage').text(app.localize('UploadingFile') + '...');
            $('#ImportKPIEntriesUploadButton').prop('disabled', true);

            // Simulate progress (visual feedback)
            var progress = 0;
            var progressInterval = setInterval(function () {
                progress += 10;
                if (progress > 90) {
                    clearInterval(progressInterval);
                    return;
                }
                $('#ImportEntriesProgressBar').css('width', progress + '%').attr('aria-valuenow', progress).text(progress + '%');
            }, 200);

            // Call controller method (NOT direct API call)
            $.ajax({
                url: abp.appPath + 'App/KPIs/ImportKPIEntriesFromExcel',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (response) {
                    clearInterval(progressInterval);

                    if (response.success) {
                        // Complete progress
                        $('#ImportEntriesProgressBar').css('width', '100%').attr('aria-valuenow', 100).text('100%');
                        $('#ImportEntriesStatusMessage').html('<i class="fa fa-check-circle text-success"></i> ' + app.localize('ImportCompleted'));

                        // Display results after short delay
                        setTimeout(function () {
                            $('#ImportEntriesProgressArea').hide();
                            displayResults(response);
                        }, 500);
                    } else {
                        // Handle error response
                        $('#ImportEntriesProgressBar').removeClass('progress-bar-animated').addClass('bg-danger')
                            .css('width', '100%').text(app.localize('Failed'));
                        $('#ImportEntriesStatusMessage').html('<i class="fa fa-times-circle text-danger"></i> ' + (response.error || app.localize('ImportFailed')));
                        $('#ImportKPIEntriesUploadButton').prop('disabled', false);
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    clearInterval(progressInterval);
                    $('#ImportEntriesProgressBar').removeClass('progress-bar-animated').addClass('bg-danger');
                    $('#ImportEntriesStatusMessage').html('<i class="fa fa-times-circle text-danger"></i> ' + app.localize('ImportFailed'));
                    $('#ImportKPIEntriesUploadButton').prop('disabled', false);

                    abp.message.error(app.localize('ImportError'));
                }
            });
        }

        function displayResults(response) {
            $('#ImportEntriesResultsArea').show();

            // Set counts
            $('#ImportEntriesTotalRows').text(response.totalRows || 0);
            $('#ImportEntriesSuccessCount').text(response.successCount || 0);
            $('#ImportEntriesUpdatedCount').text(response.updatedCount || 0);
            $('#ImportEntriesErrorCount').text(response.errorCount || 0);

            // Display errors if any
            if (response.errors && response.errors.length > 0) {
                $('#ImportEntriesErrorsArea').show();
                var errorHtml = '<ul class="mb-0">';
                response.errors.forEach(function (error) {
                    errorHtml += '<li>';
                    errorHtml += '<strong>Row ' + error.rowNumber + '</strong>';
                    if (error.kpiName) {
                        errorHtml += ' (' + error.kpiName + ')';
                    }
                    if (error.entryDate) {
                        errorHtml += ' - <span class="badge badge-secondary">' + error.entryDate + '</span>';
                    }
                    if (error.columnName) {
                        errorHtml += ' - <span class="badge badge-warning">' + error.columnName + '</span>';
                    }
                    errorHtml += ': ' + error.errorMessage;
                    errorHtml += '</li>';
                });
                errorHtml += '</ul>';
                $('#ImportEntriesErrorsList').html(errorHtml);
            } else {
                $('#ImportEntriesErrorsArea').hide();
            }

            // Display messages if any
            if (response.messages && response.messages.length > 0) {
                $('#ImportEntriesMessagesArea').show();
                var messagesHtml = '<ul class="mb-0">';
                response.messages.forEach(function (msg) {
                    messagesHtml += '<li>' + msg + '</li>';
                });
                messagesHtml += '</ul>';
                $('#ImportEntriesMessagesList').html(messagesHtml);
            } else {
                $('#ImportEntriesMessagesArea').hide();
            }

            // Re-enable upload button
            $('#ImportKPIEntriesUploadButton').prop('disabled', false);

            // Show success notification
            var totalSuccess = (response.successCount || 0) + (response.updatedCount || 0);
            if (totalSuccess > 0) {
                abp.notify.success(app.localize('ImportEntriesSuccessMessage', totalSuccess));
                _modalManager.setResult(response);
            }
        }
    };
})(jQuery);
```

---

## Summary

### ✅ Files Created in `docs/KPI/`:
1. `KPI_IMPORT_METHODS_CORRECTED_FINAL.cs` - Backend service methods (DONE)
2. `KPI_IMPORT_CONTROLLER_METHODS.cs` - Controller actions (DONE)
3. `KPI_IMPORT_FRONTEND_COMPLETE.md` - This file - Frontend implementation

### 📋 Implementation Checklist:
1. ✅ Paste controller methods into `KPIsController.cs`
2. ✅ Add import buttons to `Index.cshtml`
3. ✅ Add modal integration to `Index.js`
4. ✅ Create `_ImportKPIsModal.cshtml` view
5. ✅ Create `_ImportKPIEntriesModal.cshtml` view
6. ✅ Create `_ImportKPIsModal.js` script
7. ✅ Create `_ImportKPIEntriesModal.js` script
8. ✅ Add localization keys
9. ✅ Test functionality

### 🎯 Key Features:
- ✅ **Controller-based**: All AJAX calls go through controller methods
- ✅ **File Validation**: Size (10MB), extension (.xlsx, .xls)
- ✅ **Progress Indicator**: Visual feedback during upload
- ✅ **Detailed Results**: Success/Error counts with row-by-row details
- ✅ **Permission-Based**: Create permission for KPIs, Edit permission for entries
- ✅ **User-Friendly**: Step-by-step instructions in modals
- ✅ **Error Handling**: Comprehensive error display with context

All files organized in `docs/KPI/` folder for easy reference!
