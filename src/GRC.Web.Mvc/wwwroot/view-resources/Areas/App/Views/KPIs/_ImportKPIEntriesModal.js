(function ($) {
    app.modals.ImportKPIEntriesModal = function () {
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // FIXED: Download template link click handler
            $('#DownloadKPIEntriesTemplateLink').click(function (e) {
                e.preventDefault();
                downloadTemplate();
            });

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

        // FIXED: Download template function using app.downloadTempFile()
        function downloadTemplate() {
            var url = abp.appPath + 'App/KPIs/DownloadKPIEntriesImportTemplate';

            $.get(url)
                .done(function (result) {
                    // Use ABP's built-in temp file download
                    app.downloadTempFile(result.result);
                })
                .fail(function () {
                    abp.message.error(app.localize('DownloadFailed'));
                });
        }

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

                // Trigger event to refresh KPI list
                abp.event.trigger('app.importKPIEntriesCompleted', response);
            }
        }
    };
})(jQuery);
