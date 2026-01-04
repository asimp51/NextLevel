// ============================================================================
// KPI IMPORT MODAL JAVASCRIPT - FIXED VERSION
// ============================================================================
// FILE: src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIs/_ImportKPIsModal.js
// ISSUE FIXED: Download template uses app.downloadTempFile() pattern
// ============================================================================

(function ($) {
    app.modals.ImportKPIsModal = function () {
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // FIXED: Download template link click handler
            $('#DownloadKPITemplateLink').click(function (e) {
                e.preventDefault();
                downloadTemplate();
            });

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

        // FIXED: Download template function using app.downloadTempFile()
        function downloadTemplate() {
            var url = abp.appPath + 'App/KPIs/DownloadKPIImportTemplate';

            $.get(url)
                .done(function (result) {
                    // Use ABP's built-in temp file download
                    debugger
                    app.downloadTempFile(result.result);
                })
                .fail(function () {
                    abp.message.error(app.localize('DownloadFailed'));
                });
        }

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

            // Call controller method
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

                // Trigger event to refresh KPI list
                abp.event.trigger('app.importKPIsCompleted', response);
            }
        }
    };
})(jQuery);
