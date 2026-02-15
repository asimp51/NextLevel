(function ($) {
    app.modals.MOCApprovalReportModal = function () {

        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;
        var _projectFilesService = abp.services.app.projectFiles;
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Approve button
            modal.find('#btnApproveMOC').off('click').on('click', function () {
                if ($(this).prop('disabled')) return;
                handleApproval(1);
            });

            // Reject button
            modal.find('#btnRejectMOC').off('click').on('click', function () {
                if ($(this).prop('disabled')) return;
                handleApproval(2);
            });

            // Document view buttons - open blob URL directly
            modal.find('.btn-view-moc-file').off('click').on('click', function () {
                var url = $(this).data('url');
                if (url) {
                    window.open(url, '_blank');
                }
            });

            // Initialize Implementation Responsibility DropDownTree
            initImplResponsibilityDropdown();

            // Save Implementation Responsibility button
            modal.find('#btnSaveImplResp').off('click').on('click', function () {
                saveImplementeeSignature();
            });

            // Initialize Highcharts
            initCharts();
        };

        function initImplResponsibilityDropdown() {
            var implRespElement = document.getElementById('MOCApproval_ImplResp');
            if (!implRespElement) return;

            var implRespDropdown = ej.base.getComponent(implRespElement, 'dropdowntree');
            if (!implRespDropdown) {
                setTimeout(initImplResponsibilityDropdown, 300);
                return;
            }

            var userData = (typeof mocApprovalUserData !== 'undefined') ? mocApprovalUserData : [];

            // Pre-select saved values
            var savedImplResp = $('#MOCApproval_ImplementeeSignature').val() || '';
            if (savedImplResp && savedImplResp.trim() !== '') {
                var savedUserIds = savedImplResp.split(',').map(function (s) { return String(s).trim(); });
                var selectedTreeIds = userData.filter(function (item) {
                    return item.userId && savedUserIds.includes(String(item.userId));
                }).map(function (item) { return item.id; });

                if (selectedTreeIds.length > 0) {
                    implRespDropdown.value = selectedTreeIds;
                    implRespDropdown.dataBind();
                }
            }

            // On change - update hidden input with comma-separated user IDs
            implRespDropdown.change = function (args) {
                var selectedValues = implRespDropdown.value || [];
                var userIds = [];
                selectedValues.forEach(function (nodeId) {
                    var matchedItem = userData.find(function (item) { return item.id === nodeId; });
                    if (matchedItem && matchedItem.userId) {
                        userIds.push(matchedItem.userId);
                    }
                });
                $('#MOCApproval_ImplementeeSignature').val(userIds.join(','));
            };
        }

        function saveImplementeeSignature() {
            var mocId = parseInt($('#MOCApproval_MOCId').val()) || 0;
            var implementeeSignature = $('#MOCApproval_ImplementeeSignature').val() || '';

            if (mocId <= 0) {
                abp.message.warn(app.localize('AnErrorOccurred'));
                return;
            }

            abp.ui.setBusy();
            $.ajax({
                url: abp.appPath + 'App/ManagementOfChanges/UpdateImplementeeSignature',
                type: 'POST',
                data: { mocId: mocId, implementeeSignature: implementeeSignature },
                success: function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));

                    // If last approver and implementee was set, enable the approve/reject buttons
                    if (typeof mocApprovalIsLastApprover !== 'undefined' && mocApprovalIsLastApprover) {
                        if (implementeeSignature && implementeeSignature.trim() !== '') {
                            $('#btnApproveMOC').prop('disabled', false);
                            $('#btnRejectMOC').prop('disabled', false);
                            $('#implRespWarning').slideUp(200);
                        } else {
                            $('#btnApproveMOC').prop('disabled', true);
                            $('#btnRejectMOC').prop('disabled', true);
                            $('#implRespWarning').slideDown(200);
                        }
                    }
                },
                error: function () {
                    abp.message.error(app.localize('AnErrorOccurred'));
                },
                complete: function () {
                    abp.ui.clearBusy();
                }
            });
        }

        function initCharts() {
            if (typeof Highcharts === 'undefined' || typeof mocApprovalChartData === 'undefined') return;

            var data = mocApprovalChartData;
            var primaryColor = '#341F97';

            // === Impact Bar Chart (by Category) ===
            if (data.impactItems && data.impactItems.length > 0 && document.getElementById('mocApprovalImpactBarChart')) {
                var categoryCount = {};
                data.impactItems.forEach(function (item) {
                    var name = item.categoryName || item.categoryId || 'Unknown';
                    categoryCount[name] = (categoryCount[name] || 0) + 1;
                });

                Highcharts.chart('mocApprovalImpactBarChart', {
                    chart: { type: 'bar', height: 220 },
                    title: { text: app.localize('ImpactByCategory') || 'Impact by Category', style: { fontSize: '13px', fontWeight: '600', color: primaryColor } },
                    credits: { enabled: false },
                    xAxis: { categories: Object.keys(categoryCount), labels: { style: { fontSize: '11px' } } },
                    yAxis: { min: 0, title: { text: '' }, allowDecimals: false },
                    legend: { enabled: false },
                    colors: [primaryColor],
                    series: [{ name: app.localize('Count') || 'Count', data: Object.values(categoryCount) }]
                });
            }

            // === Impact Pie Chart (by Level) ===
            if (data.impactItems && data.impactItems.length > 0 && document.getElementById('mocApprovalImpactPieChart')) {
                var levelLabels = { '0': app.localize('NoImpact') || 'No Impact', '1': app.localize('Low') || 'Low', '2': app.localize('Medium') || 'Medium', '3': app.localize('High') || 'High' };
                var levelColors = { '0': '#6c757d', '1': '#28a745', '2': '#ffc107', '3': '#dc3545' };
                var levelCount = {};

                data.impactItems.forEach(function (item) {
                    var lvl = String(item.impactLevel || '0');
                    levelCount[lvl] = (levelCount[lvl] || 0) + 1;
                });

                var pieData = [];
                for (var key in levelCount) {
                    if (levelCount[key] > 0) {
                        pieData.push({ name: levelLabels[key] || key, y: levelCount[key], color: levelColors[key] || primaryColor });
                    }
                }

                Highcharts.chart('mocApprovalImpactPieChart', {
                    chart: { type: 'pie', height: 220 },
                    title: { text: app.localize('ImpactLevelDistribution') || 'Impact Level Distribution', style: { fontSize: '13px', fontWeight: '600', color: primaryColor } },
                    credits: { enabled: false },
                    plotOptions: { pie: { innerSize: '50%', allowPointSelect: true, cursor: 'pointer', dataLabels: { enabled: true, format: '{point.name}: {point.y}', style: { fontSize: '11px' } } } },
                    series: [{ name: app.localize('Count') || 'Count', data: pieData }]
                });
            }

            // === Training Chart (Trainees + Duration) ===
            if (data.trainingItems && data.trainingItems.length > 0 && document.getElementById('mocApprovalTrainingChart')) {
                var categories = [];
                var traineesData = [];
                var durationData = [];

                data.trainingItems.forEach(function (item) {
                    categories.push(item.description || '-');
                    traineesData.push(item.numberOfTrainees || 0);
                    var dur = String(item.duration || '0');
                    durationData.push(parseFloat(dur.replace(/[^0-9.]/g, '')) || 0);
                });

                Highcharts.chart('mocApprovalTrainingChart', {
                    chart: { height: 220 },
                    title: { text: app.localize('TrainingOverview') || 'Training Overview', style: { fontSize: '13px', fontWeight: '600', color: primaryColor } },
                    credits: { enabled: false },
                    xAxis: { categories: categories, labels: { style: { fontSize: '11px' } } },
                    yAxis: [
                        { title: { text: app.localize('Trainees') || 'Trainees' }, allowDecimals: false },
                        { title: { text: app.localize('DurationHours') || 'Duration (hrs)' }, opposite: true }
                    ],
                    legend: { layout: 'horizontal', align: 'center', verticalAlign: 'top', floating: false },
                    series: [
                        { name: app.localize('Trainees') || 'Trainees', type: 'column', data: traineesData, color: primaryColor },
                        { name: app.localize('DurationHours') || 'Duration (hrs)', type: 'spline', yAxis: 1, data: durationData, color: '#EE6666', marker: { radius: 4 } }
                    ]
                });
            }

            // === Cost Bar Chart (Estimated) ===
            if (data.costItems && data.costItems.length > 0 && document.getElementById('mocApprovalCostBarChart')) {
                var costCategories = [];
                var estimatedData = [];

                data.costItems.forEach(function (item, index) {
                    costCategories.push(item.description || ('Item ' + (index + 1)));
                    estimatedData.push(item.estimatedCost || 0);
                });

                Highcharts.chart('mocApprovalCostBarChart', {
                    chart: { type: 'column', height: 220 },
                    title: { text: app.localize('CostComparison') || 'Cost Breakdown', style: { fontSize: '13px', fontWeight: '600', color: primaryColor } },
                    credits: { enabled: false },
                    xAxis: { categories: costCategories, labels: { style: { fontSize: '11px' } } },
                    yAxis: { min: 0, title: { text: '' }, labels: { formatter: function () { return '$' + Highcharts.numberFormat(this.value, 0, '.', ','); } } },
                    legend: { enabled: false },
                    tooltip: { pointFormatter: function () { return '<b>$' + Highcharts.numberFormat(this.y, 2, '.', ',') + '</b>'; } },
                    series: [{ name: app.localize('Estimated') || 'Estimated', data: estimatedData, color: primaryColor }]
                });
            }

            // === Cost Pie Chart (Distribution) ===
            if (data.costItems && data.costItems.length > 0 && document.getElementById('mocApprovalCostPieChart')) {
                var costPieData = [];
                var costColors = ['#341F97', '#5D3FD3', '#7B68EE', '#9370DB', '#BA55D3', '#DA70D6'];

                data.costItems.forEach(function (item, index) {
                    costPieData.push({
                        name: item.description || ('Item ' + (index + 1)),
                        y: item.estimatedCost || 0,
                        color: costColors[index % costColors.length]
                    });
                });

                Highcharts.chart('mocApprovalCostPieChart', {
                    chart: { type: 'pie', height: 220 },
                    title: { text: app.localize('CostDistribution') || 'Cost Distribution', style: { fontSize: '13px', fontWeight: '600', color: primaryColor } },
                    credits: { enabled: false },
                    plotOptions: { pie: { innerSize: '50%', allowPointSelect: true, cursor: 'pointer', dataLabels: { enabled: true, format: '{point.name}: {point.percentage:.1f}%', style: { fontSize: '10px' } } } },
                    tooltip: { pointFormatter: function () { return '<b>$' + Highcharts.numberFormat(this.y, 2, '.', ',') + '</b>'; } },
                    series: [{ name: app.localize('Cost') || 'Cost', data: costPieData }]
                });
            }
        }

        function handleApproval(status) {
            var modal = _modalManager.getModal();

            // Find the workflow form from the Workflow ViewComponent
            var _$form = modal.find('form[name=ProjectFileWorkflowInformationsForm]');

            if (_$form.length === 0) {
                abp.message.warn(app.localize('NoActiveWorkflowStepForYou'));
                return;
            }

            if (!_$form.valid()) {
                return;
            }

            var confirmMessage = status === 1
                ? app.localize('AreYouSureYouWantToApproveThisDocument')
                : app.localize('AreYouSureYouWantToRejectThisDocument');

            abp.message.confirm(
                '',
                confirmMessage,
                function (isConfirmed) {
                    if (isConfirmed) {
                        submitApproval(status, _$form);
                    }
                }
            );
        }

        function submitApproval(status, form) {
            abp.ui.setBusy();

            var formData = form.serializeFormToObject();
            formData.status = status;

            var flowType = parseInt(formData.flow) || 1;

            // Handle file upload
            var fileInput = document.getElementById('fileinput');
            if (fileInput && fileInput.files.length > 0) {
                var file = fileInput.files[0];
                var reader = new FileReader();

                reader.onload = function (e) {
                    var arrayBuffer = e.target.result;
                    var bytes = new Uint8Array(arrayBuffer);
                    formData.bytes = Array.from(bytes);
                    formData.fileName = file.name;
                    formData.contentType = file.type || 'application/octet-stream';
                    var dotIndex = file.name.lastIndexOf('.');
                    formData.fileExtension = dotIndex >= 0 ? file.name.substring(dotIndex) : '';
                    saveApproval(formData, flowType);
                };

                reader.readAsArrayBuffer(file);
            } else {
                saveApproval(formData, flowType);
            }
        }

        function saveApproval(formData, flowType) {
            if (flowType === 3) {
                // Custom Workflow
                var input = {
                    workflowId: parseInt(formData.id),
                    status: formData.status,
                    comments: formData.comment || '',
                    bytes: formData.bytes || null,
                    fileName: formData.fileName || null,
                    contentType: formData.contentType || null,
                    fileExtension: formData.fileExtension || null
                };

                _projectFilesService.processCustomWorkflowStep(input)
                    .done(function () {
                        onSuccess(formData);
                    })
                    .fail(function (error) {
                        abp.message.error(error.message || app.localize('AnErrorOccurred'));
                    })
                    .always(function () {
                        abp.ui.clearBusy();
                    });
            } else {
                // Regular Workflow (Parallel or Serial)
                _projectFileWorkflowsService.createOrEdit(formData)
                    .done(function () {
                        onSuccess(formData);
                    })
                    .fail(function (error) {
                        abp.message.error(error.message || app.localize('AnErrorOccurred'));
                    })
                    .always(function () {
                        abp.ui.clearBusy();
                    });
            }
        }

        function onSuccess(formData) {
            abp.notify.success(app.localize('SavedSuccessfully'));
            _modalManager.close();
            abp.event.trigger('app.mocApprovalProcessed');
            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
            abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: formData.projectFileId });
        }

    };
})(jQuery);
