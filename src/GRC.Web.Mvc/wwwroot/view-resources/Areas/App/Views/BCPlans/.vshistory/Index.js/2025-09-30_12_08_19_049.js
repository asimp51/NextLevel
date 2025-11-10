ï»¿(function () {
    $(function () {

        var _$bcPlansTable = $('#BCPlansTable');
        var _bcPlansService = abp.services.app.bCPlans;
        var _entityTypeFullName = 'GRC.BCM.BCPlan';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCPlans.Create'),
            edit: abp.auth.hasPermission('Pages.BCPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCPlans.Delete')
        };

        var _createOrEditModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCPlanModal'
        });



        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z");
        }

        var dataTable = _$bcPlansTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _bcPlansService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCPlansTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        scopeFilter: $('#ScopeFilterId').val(),
                        objectiveFilter: $('#ObjectiveFilterId').val(),
                        responsibilitiesFilter: $('#ResponsibilitiesFilterId').val(),
                        criteriaFilter: $('#CriteriaFilterId').val(),
                        disruptionJsonFilter: $('#DisruptionJsonFilterId').val(),
                        linkedProcessFilter: $('#LinkedProcessFilterId').val(),
                        recoveryStrategiesFilter: $('#RecoveryStrategiesFilterId').val(),
                        teamsFilter: $('#TeamsFilterId').val(),
                        tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val(),
                        bcRevoveryStrategyTitleFilter: $('#BCRevoveryStrategyTitleFilterId').val(),
                        biProcessTitleFilter: $('#BIProcessTitleFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //  width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'fas fa-edit mr-2',
                                visible: function (data) {
                                    return _permissions.edit && !data.record.bcPlan.isAttachment;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcPlan.id });
                                }
                            },
                            {
                                text: function (data) {
                                    return 'Files (' + (data.fileCount || 0) + ')';
                                },
                                iconStyle: 'fas fa-paperclip mr-2',
                                visible: function (data) {
                                    return data.record.fileCount && data.record.fileCount > 0;
                                },
                                action: function (data) {
                                    showBCPlanFilesModal(data.record.bcPlan.id);
                                }
                            },
                            //{
                            //    text: app.localize('History'),
                            //    iconStyle: 'fas fa-history mr-2',
                            //    visible: function () {
                            //        return entityHistoryIsEnabled();
                            //    },
                            //    action: function (data) {
                            //        _entityTypeHistoryModal.open({
                            //            entityTypeFullName: _entityTypeFullName,
                            //            entityId: data.record.bcPlan.id
                            //        });
                            //    }
                            //},
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCPlan(data.record.bcPlan);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcPlan.title",
                    name: "title"
                }
            ]
        });

        function getBCPlans() {
            dataTable.ajax.reload();
        }

        function deleteBCPlan(bcPlan) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcPlansService.delete({
                            id: bcPlan.id
                        }).done(function () {
                            getBCPlans(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });

        $('#CreateNewBCPlanButton').click(function () {
            _createOrEditModal.open({ isUploadMode: false });
        });

        $('#UploadBCPlanButton').click(function () {
            _createOrEditModal.open({ isUploadMode: true });
        });



        abp.event.on('app.createOrEditBCPlanModalSaved', function () {
            getBCPlans();
        });

        $('#GetBCPlansButton').click(function (e) {
            e.preventDefault();
            getBCPlans();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCPlans();
            }
        });

        // ============= BCP FILES MODAL FUNCTIONALITY =============

        function showBCPlanFilesModal(bcPlanId) {
            console.log('Opening files modal for BCP ID:', bcPlanId);

            // Show loading modal
            abp.ui.setBusy();

            _bcPlansService.getBCPlanFiles(bcPlanId).done(function (result) {
                abp.ui.clearBusy();
                console.log('Files loaded:', result);

                if (!result || result.length === 0) {
                    abp.message.info('No files found for this BCP.');
                    return;
                }

                // Create modal HTML
                var modalHtml = createFilesModalHtml(result, bcPlanId);

                // Remove existing modal if present
                $('#bcpFilesModal').remove();

                // Append modal to body
                $('body').append(modalHtml);

                // Show modal
                $('#bcpFilesModal').modal('show');

                // Add event handlers
                setupFileModalEventHandlers();

            }).fail(function (error) {
                abp.ui.clearBusy();
                console.error('Error loading files:', error);
                abp.message.error('Failed to load files.');
            });
        }

        function createFilesModalHtml(files, bcPlanId) {
            var modalHtml = `
                <div class="modal fade" id="bcpFilesModal" tabindex="-1" role="dialog">
                    <div class="modal-dialog modal-lg" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title">
                                    <i class="fas fa-paperclip"></i> BCP Files (${files.length})
                                </h4>
                                <button type="button" class="close" data-dismiss="modal">
                                    <span>&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div class="table-responsive">
                                    <table class="table table-striped">
                                        <thead>
                                            <tr>
                                                <th>File Name</th>
                                                <th>Size</th>
                                                <th>Type</th>
                                                <th>Upload Date</th>
                                                <th>Actions</th>
                                            </tr>
                                        </thead>
                                        <tbody>`;

            files.forEach(function (file) {
                var fileName = file.documentName || file.fileName || 'Unknown';
                var fileSize = file.fileSize ? formatFileSize(file.fileSize) : 'N/A';
                var fileType = file.fileExtension || 'N/A';
                var uploadDate = file.creationTime ? new Date(file.creationTime).toLocaleDateString() : 'N/A';
                var fileUrl = file.filePath || '';
                var fileExt = file.fileExtension || '';

                modalHtml += `
                                            <tr>
                                                <td>
                                                    <i class="${getFileIcon(file.fileExtension)}"></i>
                                                    <span class="ml-2">${fileName}</span>
                                                </td>
                                                <td>${fileSize}</td>
                                                <td><span class="badge1 badge-secondary">${fileType}</span></td>
                                                <td>${uploadDate}</td>
                                                <td>
                                                    <div class="btn-group">
                                                        <button type="button" class="btn btn-sm btn-outline-primary file-view-btn"
                                                                data-file-url="${fileUrl}" data-file-ext="${fileExt}" title="View File">
                                                            <i class="fas fa-eye"></i>
                                                        </button>
                                                        <button type="button" class="btn btn-sm btn-outline-success file-download-btn"
                                                                data-file-url="${fileUrl}" title="Download File">
                                                            <i class="fas fa-download"></i>
                                                        </button>
                                                    </div>
                                                </td>
                                            </tr>`;
            });

            modalHtml += `
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                            </div>
                        </div>
                    </div>
                </div>`;

            return modalHtml;
        }

        function setupFileModalEventHandlers() {
            // View file handler
            $(document).off('click', '.file-view-btn').on('click', '.file-view-btn', function () {
                var fileUrl = $(this).data('file-url');
                var fileExt = $(this).data('file-ext');
                window.open('/App/BCPlans/ViewFile?url=' + encodeURIComponent(fileUrl) + '&ext=' + encodeURIComponent(fileExt), '_blank');
            });

            // Download file handler
            $(document).off('click', '.file-download-btn').on('click', '.file-download-btn', function () {
                var fileUrl = $(this).data('file-url');
                window.location.href = '/App/BCPlans/DownloadFile?url=' + encodeURIComponent(fileUrl);
            });
        }

        function formatFileSize(bytes) {
            if (bytes === 0) return '0 Bytes';
            const k = 1024;
            const sizes = ['Bytes', 'KB', 'MB', 'GB'];
            const i = Math.floor(Math.log(bytes) / Math.log(k));
            return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
        }

        function getFileIcon(extension) {
            if (!extension) return 'fas fa-file';

            extension = extension.toLowerCase();
            if (extension.includes('pdf')) return 'fas fa-file-pdf text-danger';
            if (extension.includes('doc') || extension.includes('docx')) return 'fas fa-file-word text-primary';
            if (extension.includes('xls') || extension.includes('xlsx')) return 'fas fa-file-excel text-success';
            if (extension.includes('ppt') || extension.includes('pptx')) return 'fas fa-file-powerpoint text-warning';
            if (extension.includes('jpg') || extension.includes('jpeg') || extension.includes('png') || extension.includes('gif')) return 'fas fa-file-image text-info';
            if (extension.includes('zip') || extension.includes('rar')) return 'fas fa-file-archive text-secondary';

            return 'fas fa-file';
        }

        // Make showBCPlanFilesModal globally accessible
        window.showBCPlanFilesModal = showBCPlanFilesModal;

    });
})();
