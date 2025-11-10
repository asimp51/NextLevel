ï»¿(function ($) {
    Dropzone.autoDiscover = false;
    Dropzone.options.myDropzone = false;
    app.modals.CreateOrEditManagementOfChangeModal = function () {
     
        var _managementOfChangesService = abp.services.app.managementOfChanges;

        var _modalManager;
        var _$managementOfChangeInformationForm = null;

		        var _ManagementOfChangeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _ManagementOfChangetypeOfChangeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/TypeOfChangeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeTypeOfChangeLookupTableModal.js',
            modalClass: 'TypeOfChangeLookupTableModal'
        });        var _ManagementOfChangeorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
		
        function formatState(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }

        // Global variables for data
        var projectFileUserList = [];
        var managementOfChangeCommunicated = [];
        
        // Template functions for DropDownTree
        function conditionalTemplate(data) {
            if (data.userId != null) {
                return `
                    <div>
                        <img class='profile-image-sm profile-image-sm eimage' src='/Profile/GetProfilePictureByUser?userId=${data.userId}' alt='${data.fullname}'/>
                        <div>
                            <div class='ename'>${data.fullname} <span class='ejob'>(${data.designationTitle})</span></div>
                        </div>
                    </div>
                `;
            }
            else if (data.parentId != null) {
                return `
                    <div>
                        <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/5838/5838911.png' alt='${data.fullname}'/>
                        <div>
                            <div class='ename'>${data.fullname}</div>
                        </div>
                    </div>
                `;
            }
            else {
                return `
                    <div>
                        <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1570/1570970.png' alt='${data.fullname}'/>
                        <div>
                            <div class='ename'>${data.fullname}</div>
                        </div>
                    </div>
                `;
            }
        }

        function valueTemplate(data) {
            if (data.userId != null) {
                return `<span class='ml-2'><img src='/Profile/GetProfilePictureByUser?userId=${data.userId}' class="profile-image-sm rounded-circle mr-1" alt='${data.fullname}'/>${data.fullname}</span>`;
            }
            return '';
        }

        // Set data function to be called from CSHTML
        this.setData = function(userList, communicatedData) {
            projectFileUserList = userList || [];
            managementOfChangeCommunicated = communicatedData || [];
        };

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var modalId = _modalManager.getModalId();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
            var moduleId = $("#ManagementOfChange_ModuleId").val();

            _$managementOfChangeInformationForm = _modalManager.getModal().find('form[name=ManagementOfChangeInformationsForm]');
            _$managementOfChangeInformationForm.validate();
            $(".select2-multiple").select2();
            //$("#communicatedTo").select2({
            //    placeholder: "select users",
            //  //  dropdownParent: $('#' + modalId),
            //    templateResult: formatState,
            //    templateSelection: formatState
            //});
            //$("#ImplementedById").select2({
            //  //  dropdownParent: $('#' + modalId),
            //    templateResult: formatState,
            //    templateSelection: formatState
            //});
            $("#typeOfChangeId").select2({
                dropdownParent: $('#' + modalId),
            });
            
            // Function to check and toggle DocumentManagementId visibility
            function toggleDocumentManagementVisibility() {
                var selectedText = $("#typeOfChangeId").find('option:selected').text();
                var documentContainer = $("#documentManagementId").closest('.col-md-4');
                
                if (moduleId == "6" || (selectedText && selectedText.toLowerCase().includes('document'))) {
                    documentContainer.show();
                } else {
                    documentContainer.hide();
                    $("#documentManagementId").val('').trigger('change');
                }
            }
            
            // Hide DocumentManagementId field by default and check initial state
            $("#documentManagementId").closest('.col-md-4').hide();
            toggleDocumentManagementVisibility();
            
            // Handle TypeOfChange change to show/hide DocumentManagementId
            $("#typeOfChangeId").change(function() {
                toggleDocumentManagementVisibility();
            });
            $("#organizationUnitId").select2({
                dropdownParent: $('#' + modalId),
            });
            
            // Initialize MOCCategory and MOCSubCategory dropdowns
            $("#mocCategoryId").select2({
                dropdownParent: $('#' + modalId),
            });
            $("#mocSubCategoryId").select2({
                dropdownParent: $('#' + modalId),
            });
            $("#processId").select2({
                dropdownParent: $('#' + modalId),
            });
            
            // Handle MOCCategory change to filter MOCSubCategory
            $("#mocCategoryId").change(function() {
                var selectedMOCCategoryId = $(this).val();
                var mocSubCategoryDropdown = $("#mocSubCategoryId");
                
                // Clear current options
                mocSubCategoryDropdown.empty().append('<option value="">Select MOC Sub Category</option>');
                
                if (selectedMOCCategoryId && selectedMOCCategoryId !== '') {
                    // Show loading indicator
                    mocSubCategoryDropdown.prop('disabled', true);
                    
                    // Make AJAX call to get filtered subcategories
                    $.ajax({
                        url: abp.appPath + 'App/ManagementOfChanges/GetMOCSubCategoriesByMOCCategory',
                        type: 'GET',
                        data: { mocCategoryId: selectedMOCCategoryId },
                        success: function(result) {
                            // Clear loading and enable dropdown
                            mocSubCategoryDropdown.prop('disabled', false);
                            
                            // Add filtered options
                            $.each(result.result, function(index, item) {
                                mocSubCategoryDropdown.append(
                                    $('<option></option>').val(item.id).text(item.displayName)
                                );
                            });
                        },
                        error: function() {
                            mocSubCategoryDropdown.prop('disabled', false);
                            abp.notify.error('Error loading MOC Sub Categories');
                        }
                    });
                } else {
                    // If no MOCCategory selected, disable MOCSubCategory
                    mocSubCategoryDropdown.prop('disabled', true);
                }
            });
            
            // Handle OrganizationUnit change to filter BIProcess
            $("#organizationUnitId").change(function() {
                var selectedOrganizationUnitId = $(this).val();
                var processDropdown = $("#processId");
                
                // Clear current options
                processDropdown.empty().append('<option value="">Select Process</option>');
                
                if (selectedOrganizationUnitId && selectedOrganizationUnitId !== '') {
                    // Show loading indicator
                    processDropdown.prop('disabled', true);
                    
                    // Make AJAX call to get filtered processes
                    $.ajax({
                        url: abp.appPath + 'App/ManagementOfChanges/GetBIProcessesByOrganizationUnit',
                        type: 'GET',
                        data: { organizationUnitId: selectedOrganizationUnitId },
                        success: function (result) {
                            debugger;
                            // Clear loading and enable dropdown
                            processDropdown.prop('disabled', false);
                            
                            // Add filtered options
                            $.each(result.result, function(index, item) {
                                processDropdown.append(
                                    $('<option></option>').val(item.id).text(item.displayName)
                                );
                            });
                        },
                        error: function() {
                            processDropdown.prop('disabled', false);
                            abp.notify.error('Error loading Processes');
                        }
                    });
                } else {
                    // If no OrganizationUnit selected, disable Process
                    processDropdown.prop('disabled', true);
                }
            });
            
            // Handle changeDuration change to show/hide temporary date container
            $("#changeDuration").change(function() {
                var selectedDuration = $(this).val();
                var temporaryDateContainer = $("#temporary-date-container");
                
                if (selectedDuration === 'Temporary') {
                    temporaryDateContainer.show();
                    temporaryDateContainer.find('#temporary-end-date').prop('required', true);
                } else {
                    temporaryDateContainer.hide();
                    temporaryDateContainer.find('#temporary-end-date').prop('required', false);
                }
            });
            
            // Handle formal study radio buttons
            $('input[name="formal-study"]').change(function() {
                var studyDetailsContainer = $("#study-details");
                
                if ($(this).val() === 'yes' && $(this).is(':checked')) {
                    studyDetailsContainer.show();
                    studyDetailsContainer.find('#study-description').prop('required', true);
                } else {
                    studyDetailsContainer.hide();
                    studyDetailsContainer.find('#study-description').prop('required', false);
                }
            });
            
            // Handle training required radio buttons
            $('input[name="training-required"]').change(function() {
                var trainingItemsContainer = $("#training-items-container");
                
                if ($(this).val() === 'yes' && $(this).is(':checked')) {
                    trainingItemsContainer.show();
                } else {
                    trainingItemsContainer.hide();
                }
            });
            
            // Add impact items
            $(document).on('click', '#add-impact', function () {
                const category = $('#mocCategoryId').val();
                const subcategories = $('#mocSubCategoryId').val();

                if (!category || !subcategories || subcategories.length === 0) {
                    alert('Please select both MOC category and at least one sub-category');
                    return;
                }

                const categoryText = $('#mocCategoryId option:selected').text();

                subcategories.forEach(function (subcatVal) {
                    const subcategoryText = $(`#mocSubCategoryId option[value="${subcatVal}"]`).text();

                    if ($(`.impact-item1[data-subcategory="${subcatVal}"]`).length > 0) {
                        return;
                    }

                    const newItem = `
                        <div class="impact-item1" data-category="${category}" data-subcategory="${subcatVal}">
                            <div class="impact-item-header">
                                <div class="impact-item-title">${subcategoryText}</div>
                                <button class="btn btn-sm btn-outline-danger remove-impact">Remove</button>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <label class="form-label">Category</label>
                                    <select class="form-select" disabled>
                                        <option>${categoryText}</option>
                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Sub-category</label>
                                    <select class="form-select" disabled>
                                        <option>${subcategoryText}</option>
                                    </select>
                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="col-md-6">
                                    <label class="form-label">Impact Level</label>
                                    <select class="form-select impact-level">
                                        <option value="none">No Impact</option>
                                        <option value="low">Low Impact</option>
                                        <option value="medium">Medium Impact</option>
                                        <option value="high">High Impact</option>
                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Comments</label>
                                    <input type="text" class="form-control impact-comment" placeholder="Enter comments">
                                </div>
                            </div>
                        </div>
                    `;

                    $('#impact-items-container').append(newItem);
                });

                $('#mocCategoryId').val('');
                $('#mocSubCategoryId').val('').prop('disabled', true);

                updateImpactChart();
            });
          
            // Remove impact item
            $(document).on('click', '.remove-impact', function() {
                $(this).closest('.impact-item1').remove();
                updateImpactChart();
            });
            
            // Update impact level selection
            $(document).on('change', '.impact-level', function() {
                updateImpactChart();
            });
            
            // Update impact chart
            function updateImpactChart() {
                // Count impact levels
                const counts = {
                    none: 0,
                    low: 0,
                    medium: 0,
                    high: 0
                };
                
                $('.impact-level').each(function() {
                    counts[$(this).val()]++;
                });
                
                // Update chart
                const ctx = document.getElementById('impactChart').getContext('2d');
                
                if (window.impactChart && typeof window.impactChart.destroy === 'function') {
                    window.impactChart.destroy();
                }
                
                window.impactChart = new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: ['No Impact', 'Low Impact', 'Medium Impact', 'High Impact'],
                        datasets: [{
                            label: 'Impact Levels',
                            data: [counts.none, counts.low, counts.medium, counts.high],
                            backgroundColor: [
                                '#95a5a6',
                                '#2ecc71',
                                '#f39c12',
                                '#e74c3c'
                            ],
                            borderWidth: 1
                        }]
                    },
                    options: {
                        responsive: true,
                        scales: {
                            y: {
                                beginAtZero: true,
                                ticks: {
                                    stepSize: 1
                                }
                            }
                        }
                    }
                });
            }
            
            // Initialize impact chart with empty data
            updateImpactChart();
            
            $("#add-cost").click(function(e) {
                e.preventDefault();
                // Add cost item functionality
                var costContainer = $("#cost-items-container");
                // Clone the existing cost item template and add to container
                var newCostItem = costContainer.find('.cost-item:first').clone();
                newCostItem.find('input').val(''); // Clear input values
                costContainer.append(newCostItem);
                updateCostCharts(); // Update cost charts
            });
            
            $("#add-training").click(function(e) {
                e.preventDefault();
                // Add training item functionality  
                var trainingContainer = $("#training-items-container");
                // Clone the existing training item template and add to container
                var newTrainingItem = trainingContainer.find('.training-item:first').clone();
                newTrainingItem.find('input').val(''); // Clear input values
                newTrainingItem.find('select').prop('selectedIndex', 0); // Reset select
                trainingContainer.append(newTrainingItem);
            });
            
            // Handle remove buttons using event delegation
            $(document).on('click', '.remove-cost', function(e) {
                e.preventDefault();
                var costItem = $(this).closest('.cost-item');
                if ($("#cost-items-container .cost-item").length > 1) {
                    costItem.remove();
                    updateCostCharts(); // Update cost charts after removal
                } else {
                    abp.notify.warn('At least one cost item is required');
                }
            });
            
            $(document).on('click', '.remove-training', function(e) {
                e.preventDefault();
                var trainingItem = $(this).closest('.training-item');
                if ($("#training-items-container .training-item").length > 1) {
                    trainingItem.remove();
                } else {
                    abp.notify.warn('At least one training item is required');
                }
            });
            
            // Update cost charts when cost amounts change
            $(document).on('input', '.cost-item input[type="number"]', function() {
                updateCostCharts();
            });
            
            // Update cost charts function
            function updateCostCharts() {
                var costs = [];
                var labels = [];
                var totalCost = 0;
                
                $('.cost-item').each(function(index) {
                    var description = $(this).find('input[type="text"]').first().val() || `Cost Item ${index + 1}`;
                    var amount = parseFloat($(this).find('input[type="number"]').val()) || 0;
                    
                    costs.push(amount);
                    labels.push(description);
                    totalCost += amount;
                });
                
                // Update bar chart
                const costCtx = document.getElementById('costChart');
                if (costCtx) {
                    if (window.costChart && typeof window.costChart.destroy === 'function') {
                        window.costChart.destroy();
                    }
                    
                    window.costChart = new Chart(costCtx, {
                        type: 'bar',
                        data: {
                            labels: labels,
                            datasets: [{
                                label: 'Cost Amount',
                                data: costs,
                                backgroundColor: [
                                    '#3498db', '#e74c3c', '#2ecc71', '#f39c12', 
                                    '#9b59b6', '#1abc9c', '#34495e', '#e67e22'
                                ],
                                borderWidth: 1
                            }]
                        },
                        options: {
                            responsive: true,
                            scales: {
                                y: {
                                    beginAtZero: true,
                                    ticks: {
                                        callback: function(value) {
                                            return '$' + value.toLocaleString();
                                        }
                                    }
                                }
                            },
                            plugins: {
                                title: {
                                    display: true,
                                    text: `Total Cost: $${totalCost.toLocaleString()}`
                                }
                            }
                        }
                    });
                }
                
                // Update pie chart
                const costPieCtx = document.getElementById('costPieChart');
                if (costPieCtx) {
                    if (window.costPieChart && typeof window.costPieChart.destroy === 'function') {
                        window.costPieChart.destroy();
                    }
                    
                    window.costPieChart = new Chart(costPieCtx, {
                        type: 'pie',
                        data: {
                            labels: labels,
                            datasets: [{
                                data: costs,
                                backgroundColor: [
                                    '#3498db', '#e74c3c', '#2ecc71', '#f39c12', 
                                    '#9b59b6', '#1abc9c', '#34495e', '#e67e22'
                                ],
                                borderWidth: 2
                            }]
                        },
                        options: {
                            responsive: true,
                            plugins: {
                                legend: {
                                    position: 'bottom'
                                },
                                tooltip: {
                                    callbacks: {
                                        label: function(context) {
                                            const percentage = ((context.parsed / totalCost) * 100).toFixed(1);
                                            return `${context.label}: $${context.parsed.toLocaleString()} (${percentage}%)`;
                                        }
                                    }
                                }
                            }
                        }
                    });
                }
            }
            
            // Initialize cost charts
            updateCostCharts();
            
            // Handle file upload attachment box
            $("#attachment-box").click(function() {
                $("#attachments").click();
            });
            
            $("#attachments").change(function() {
                var files = this.files;
                var attachmentList = $("#attachment-list");
                
                for (var i = 0; i < files.length; i++) {
                    var file = files[i];
                    var fileItem = $('<div class="file-item mb-2">' +
                        '<span class="file-name">' + file.name + '</span>' +
                        '<span class="file-size ml-2">(' + (file.size / 1024).toFixed(2) + ' KB)</span>' +
                        '<button type="button" class="btn btn-sm btn-outline-danger ml-2 remove-file">Remove</button>' +
                        '</div>');
                    attachmentList.append(fileItem);
                }
            });
            
            // Handle remove file button
            $(document).on('click', '.remove-file', function(e) {
                e.preventDefault();
                $(this).closest('.file-item').remove();
            });
            
            // MOC Documents Vault functionality
            $("#moc-file-upload").click(function(e) {
                e.preventDefault();
                // Trigger file input or open upload modal
                if ($("#ManagementOfChangeInformationsForm input[name='id']").val()) {
                    // MOC is saved, can upload files
                    openMOCFileUploadModal();
                } else {
                    abp.notify.warn('Please save the MOC first before uploading documents');
                }
            });
            
            // Load MOC documents if in edit mode
            if ($("#ManagementOfChangeInformationsForm input[name='id']").val()) {
                loadMOCDocuments();
            }
            
            function openMOCFileUploadModal() {
                // Create a simple file input for now
                var fileInput = $('<input type="file" multiple accept=".pdf,.doc,.docx,.xls,.xlsx,.ppt,.pptx,.jpg,.jpeg,.png,.gif">');
                fileInput.on('change', function() {
                    var files = this.files;
                    if (files.length > 0) {
                        uploadMOCFiles(files);
                    }
                });
                fileInput.click();
            }
            
            function uploadMOCFiles(files) {
                var formData = new FormData();
                var mocId = $("#ManagementOfChangeInformationsForm input[name='id']").val();
                
                formData.append('id', mocId);
                
                for (var i = 0; i < files.length; i++) {
                    formData.append('files', files[i]);
                }
                
                $.ajax({
                    url: abp.appPath + 'App/ManagementOfChanges/UploadFiles',
                    type: 'POST',
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function(response) {
                        abp.notify.success('Files uploaded successfully');
                        loadMOCDocuments(); // Refresh document list
                    },
                    error: function() {
                        abp.notify.error('Error uploading files');
                    }
                });
            }
            
            function loadMOCDocuments() {
                var mocId = $("#ManagementOfChangeInformationsForm input[name='id']").val();
                if (!mocId) return;
                
                $.ajax({
                    url: abp.appPath + 'App/ManagementOfChanges/GetDocuments',
                    type: 'GET',
                    data: { id: mocId },
                    success: function(response) {
                        renderMOCDocuments(response.result || []);
                    },
                    error: function() {
                        console.log('Error loading documents');
                    }
                });
            }
            
            function renderMOCDocuments(documents) {
                var container = $("#moc-file-list");
                var countBadge = $("#documents-count");
                
                container.empty();
                countBadge.text(documents.length);
                
                if (documents.length === 0) {
                    container.html('<div class="text-center text-muted py-4"><i class="fas fa-folder-open fa-2x mb-2"></i><p>No documents uploaded</p></div>');
                    return;
                }
                
                documents.forEach(function(doc) {
                    var fileIcon = getFileIcon(doc.fileExtension);
                    var fileItem = $(`
                        <div class="file-item" data-file-id="${doc.id}">
                            <div class="file-preview">
                                <i class="${fileIcon}"></i>
                            </div>
                            <div class="file-name" title="${doc.fileName}">${doc.fileName}</div>
                            <div class="dropdown">
                                <button class="btn btn-icon btn-sm dropdown-toggle" type="button" data-toggle="dropdown">
                                    <i class="fas fa-ellipsis-v"></i>
                                </button>
                                <div class="dropdown-menu">
                                    <a class="dropdown-item view-file" href="#" data-url="${doc.url}">
                                        <i class="fas fa-eye mr-2"></i>View
                                    </a>
                                    <a class="dropdown-item download-file" href="#" data-url="${doc.url}" data-name="${doc.fileName}">
                                        <i class="fas fa-download mr-2"></i>Download
                                    </a>
                                    <div class="dropdown-divider"></div>
                                    <a class="dropdown-item text-danger delete-file" href="#" data-id="${doc.id}">
                                        <i class="fas fa-trash mr-2"></i>Delete
                                    </a>
                                </div>
                            </div>
                        </div>
                    `);
                    container.append(fileItem);
                });
            }
            
            function getFileIcon(extension) {
                var icons = {
                    '.pdf': 'fas fa-file-pdf text-danger',
                    '.doc': 'fas fa-file-word text-primary',
                    '.docx': 'fas fa-file-word text-primary',
                    '.xls': 'fas fa-file-excel text-success',
                    '.xlsx': 'fas fa-file-excel text-success',
                    '.ppt': 'fas fa-file-powerpoint text-warning',
                    '.pptx': 'fas fa-file-powerpoint text-warning',
                    '.jpg': 'fas fa-file-image text-info',
                    '.jpeg': 'fas fa-file-image text-info',
                    '.png': 'fas fa-file-image text-info',
                    '.gif': 'fas fa-file-image text-info'
                };
                return icons[extension?.toLowerCase()] || 'fas fa-file text-secondary';
            }
            
            // Handle document actions
            $(document).on('click', '.view-file', function(e) {
                e.preventDefault();
                var url = $(this).data('url');
                window.open(url, '_blank');
            });
            
            $(document).on('click', '.download-file', function(e) {
                e.preventDefault();
                var url = $(this).data('url');
                var fileName = $(this).data('name');
                
                var link = document.createElement('a');
                link.href = url;
                link.download = fileName;
                link.click();
            });
            
            $(document).on('click', '.delete-file', function(e) {
                e.preventDefault();
                var fileId = $(this).data('id');
                var fileItem = $(this).closest('.file-item');
                
                abp.message.confirm('Are you sure you want to delete this document?', 'Confirm Delete', function(result) {
                    if (result) {
                        $.ajax({
                            url: abp.appPath + 'App/ManagementOfChanges/DeleteFile',
                            type: 'POST',
                            data: { id: fileId },
                            success: function() {
                                fileItem.remove();
                                var currentCount = parseInt($("#documents-count").text());
                                $("#documents-count").text(currentCount - 1);
                                abp.notify.success('Document deleted successfully');
                            },
                            error: function() {
                                abp.notify.error('Error deleting document');
                            }
                        });
                    }
                });
            });
            
            if(moduleId == "6") {
                debugger
                $("#typeOfChangeId").text("Document Change").trigger('change');
                $("#typeOfChangeId").prop("disabled", true);
            }
            // Initialize AuditReportScroll
            $('#AuditReportScroll').slimScroll({
                position: 'right',
                height: '550px',
                railVisible: true,
                alwaysVisible: true
            });
            
            // Initialize DropDownTree for communicatedTo
            var dropDownTreeElement = document.getElementById('communicatedTo');
            if (dropDownTreeElement) {
                var dropDownTreeInstance = ej.base.getComponent(dropDownTreeElement, 'dropdowntree');
                if (dropDownTreeInstance && managementOfChangeCommunicated != null && managementOfChangeCommunicated.length > 0) {
                    var str_array = managementOfChangeCommunicated.map(String);

                    var selectedIds = projectFileUserList.filter(item => str_array.includes(item.userId))
                        .map(item => item.id);

                    if (selectedIds && selectedIds.length > 0) {
                        dropDownTreeInstance.value = selectedIds;
                    }
                }
            }
            
            $(document).on('change', 'input:radio[name="isRisk"]', function (e) {
                
                if (this.value == 1) {
                    $("#kt_repeater_3").hide()
                }
                else {
                    $("#kt_repeater_3").show()

                }


            });

            $('[data-toggle="tooltip"]').tooltip()

            var sortable = modal.find(".sortable").sortable();

            modal.find('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
                //      isFirstItemUndeletable: true,
                show: function () {
                    $(this).slideDown();
                    //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");
                    $(this).find(".appwId").attr("id", "")
                    $(this).find(".aprrover").attr("id", "ApproverId" + modal.find('.aprrover').length)
                    /*var cnt = modal.find('.aprrover').length;*/
                    debugger;
                    //modal.find('.aprrover').each(function (index) {
                    //    debugger
                    //    //var instance = this.ej2_instances.length;
                    //    //var instance1 = ej.base.getComponent(this, 'ej.dropdowns.DropDownTree');

                    //    //console.log(instance);
                    //    //var instance = $(this).data('ej2_instances') && $(this).data('ej2_instances')[0];
                    //  //  if (cnt ==1) {

                    //    initializeDropDownTree($(this).find(".aprrover").attr("id").val());

                    // //   }
                    // //   cnt = cnt - 1;
                    //});  
                    initializeDropDownTree(document.getElementById($(this).find(".aprrover").attr("id")));

                    //  initializeDropDownTree($(this).find('.aprrover')[0]);
                    //modal.find('.aprrover').each(function (index) {
                    //    $(this).removeAttr('id');
                    //    if ($(this).attr("type") != "hidden") {
                    //        $(this).select2({
                    //            placeholder: "select user",
                    //            allowClear: true,
                    //            dropdownParent: $('#' + modalId),
                    //            templateResult: formatState,
                    //            templateSelection: formatState
                    //        });
                    //    }


                    //});
                    //$(this).find('.select2').removeClass('select2-hidden-accessible');
                    //$(this).find('.select2-container').remove();
                    //var name = $(this).find('select')[0].name;
                    //$("select[name='" + name + "']").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});


                },

                hide: function (deleteElement) {
                    var params = [this];
                    debugger
                    var id = $(this).find(".appwId")[0].id;

                    if (id != "") {

                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _projectFileWorkflowsService.delete({
                                        id: id
                                    }).done(function (response) {
                                        if (response) {
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                                        }
                                        else
                                            abp.notify.success(app.localize('Youcannotdelete'));

                                    });
                                }
                            }
                        );
                    }
                    else {

                        $(this).slideUp(deleteElement);

                    }
                },
                ready: function (setIndexes) {
                    sortable.on("sortchange", setIndexes);

                    //modal.find('.aprrover').each(function (index) {
                    //    debugger;
                    //    initializeDropDownTree(this);
                    //});  
                    debugger;
                    initializeDropDownTree(modal.find('.aprrover')[0]);
                    //modal.find('.aprrover').each(function (index) {
                    //    $(this).removeAttr('id');
                    //    if ($(this).attr("type") != "hidden") {
                    //        $(this).select2({
                    //            placeholder: "select user",
                    //            allowClear: true,
                    //            dropdownParent: $('#' + modalId),
                    //            templateResult: formatState,
                    //            templateSelection: formatState
                    //        });
                    //    }

                    //});


                }
            });


            $('#kt_repeater_3').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    $(this).find("div[id='ion'").hide();
                    debugger;
                    var repeaterItems = $('span[id="incrementH"]').length;
                    var el = $(this).prev().find(".S").children().children("input").attr("id");
                    el = Math.random();//parseInt(el);
                    $(this).find(".input-group-append").children().attr("id", "");

                    $(this).find(".custom-checkbox").find("input[class='custom-control-input'").attr('id', "checkmeout" + el);
                    $(this).find(".custom-checkbox").find("label[class='custom-control-label'").attr('for', "checkmeout" + el);
                    $(this).find(".custom-checkbox").find("input[class='custom-control-input'").prop('disabled', false);

                    $(this).find("input*[id*='customRadio4']").attr('id', "customRadio4" + (el + repeaterItems));
                    $(this).find("label*[for*='customRadio4']").attr('for', "customRadio4" + (el + repeaterItems));
                    $(this).find("input*[id*='customRadio5']").attr('id', "customRadio5" + (el + repeaterItems));
                    $(this).find("label*[for*='customRadio5']").attr('for', "customRadio5" + (el + repeaterItems));
                    $(this).find("input*[id*='customRadio6']").attr('id', "customRadio6" + (el + repeaterItems));
                    $(this).find("label*[for*='customRadio6']").attr('for', "customRadio6" + (el + repeaterItems));
                    ////}
                    //debugger;
                    //if ($(this).find("a").length != 0) {
                    //    var id = $(this).find("a")[0].id;
                    //    $(this).find("a[id='" + id + "'").attr('id', "");
                    //    $(this).find("div[class='input-group-append'").attr('id', "");

                    //    $(this).find("div")[6].innerHTML = "";

                    //}
                    $(this).find(".input-group-append").attr("id", "");


                    $(this).slideDown();

                    //var ctlrscore = 0;
                    //var Totalctlrscore = 0;
                    //var dataId = @itm.Id;
                    //// var id = $("#" + dataId+":checked ")[0].id.substring(12);
                    //debugger;
                    //var rVal = ($("input[type=radio][data-id=" + dataId + "]").length / 3)
                    //for (i = 0; i < rVal; i++) {

                    //    if ($(":checked[data-id=" + dataId + "]")[i] != undefined) {
                    //        if ($(":checked[data-id=" + dataId + "]")[i].value == 1) {
                    //            ctlrscore += 100
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 2) {
                    //            ctlrscore += 66
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 3) {
                    //            ctlrscore += 33
                    //        }
                    //    }
                    //}
                    //if (ctlrscore != 0) {
                    //    Totalctlrscore = parseInt((ctlrscore / rVal));
                    //}
                    //else {
                    //    Totalctlrscore = 0;

                    //}
                    //$("#CT" + dataId).text(Totalctlrscore + "%");
                },

                hide: function (deleteElement) {
                    debugger
                    //var params = @itm.Id;
                    var id = $(this).find(".input-group-append").children()[0].id;
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    abp.ui.setBusy();

                                    _riskMitigationsService.delete({
                                        id: id
                                    }).done(function () {
                                        abp.ui.clearBusy();
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                        for (let i = 0; i < repeaterItems; i++) {
                                            if ((parseInt(this.innerText) - 1) == i) {
                                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                            }
                                            else if ((parseInt(this.innerText) - 1) < i) {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                            }
                                            else {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                            }
                                            // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        }
                                    });
                                }
                            }
                        );
                    }
                    else {
                        $(this).slideUp(deleteElement);
                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                        for (let i = 0; i < repeaterItems; i++) {
                            if ((parseInt(this.innerText) - 1) == i) {
                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                            }
                            else if ((parseInt(this.innerText) - 1) < i) {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                            }
                            else {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                            }
                        }
                    }

                    deleteElement();

                    //var ctlrscore = 0;
                    //var Totalctlrscore = 0;
                    //var dataId = params
                    //// var id = $("#" + dataId+":checked ")[0].id.substring(12);
                    //debugger;
                    //var rVal = ($("input[type=radio][data-id=" + dataId + "]").length / 3)
                    //for (i = 0; i < rVal; i++) {

                    //    if ($(":checked[data-id=" + dataId + "]")[i] != undefined) {
                    //        if ($(":checked[data-id=" + dataId + "]")[i].value == 1) {
                    //            ctlrscore += 100
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 2) {
                    //            ctlrscore += 66
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 3) {
                    //            ctlrscore += 33
                    //        }
                    //    }

                    //}
                    //if (ctlrscore != 0) {
                    //    Totalctlrscore = parseInt((ctlrscore / rVal));
                    //}
                    //else {
                    //    Totalctlrscore = 0;

                    //}
                    //$("#CT" + dataId).text(Totalctlrscore + "%");
                }
            });


        };
        debugger
       
                      
        function initializeDropDownTree(element) {
            console.log('Initializing DropDownTree for element:', element);
            var dropDownTreeObj = new ej.dropdowns.DropDownTree({
                width: '100%',
                popupHeight: '350px',
                allowFiltering: true,
                cssClass: 'ddt-template',
                placeholder: 'Select an employee',
                headerTemplate: '<div class="head">Employee List</div>',
                itemTemplate: '${conditionalTemplate(data)}',
                valueTemplate: '${valueTemplate(data)}',
                fields: {
                    dataSource: projectFileUserList,
                    value: 'id',
                    parentValue: 'parentId',
                    text: 'fullname',
                    hasChildren: 'hasTeam',
                    expanded: 'expanded',
                    selectable: 'selectable'
                },
                //created: function () {
                //    // Use the create event to dynamically set the item template  
                //    this.itemTemplate = function (data) {
                //        if (data.UserId != null) {
                //            return `
                //           <div>
                //               <img class='profile-image-sm eimage' src='/Profile/GetProfilePictureByUser?userId=${data.UserId}' alt='${data.Fullname}'/>
                //               <div>
                //                   <div class='ename'>${data.Fullname}</div>
                //                   <div class='ejob'>${data.DesignationTitle}</div>
                //               </div>
                //           </div>
                //       `;
                //        }
                //        else if (data.ParentId != null) {
                //            return `
                //                   <div>
                //                               <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1204/1204098.png' alt='${data.Fullname}'/>
                //                           <div>
                //                           <div class='ename'>${data.Fullname}</div>
                //                       </div>
                //                   </div>
                //               `;
                //        }
                //        else {
                //            return `
                //               <div>
                //                           <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1570/1570970.png' alt='${data.Fullname}'/>
                //                       <div>
                //                       <div class='ename'>${data.Fullname}</div>
                //                   </div>
                //               </div>
                //           `;
                //        }

                //    };
                //}  
            });
            debugger
            dropDownTreeObj.appendTo(element);

        }

        $('[data-toggle="tooltip"]').tooltip()

        var myDropzone = $("#myDropzone").dropzone({
            url: "/App/DocumentManagements/AddFile",
            autoProcessQueue: false,
            autoDiscover: false,
            uploadMultiple: false,
            parallelUploads: 1,
            maxFiles: 1,
            paramName: name,
            addRemoveLinks: true,
            chunking: true,
            retryChunks: true,
            parallelChunkUploads: true,
            acceptedFiles: ".png,.jpg,.gif,.bmp,.jpeg,.pdf, .docx, .xlsx,pptx",// use this to restrict file type


        });


	    $('#OpenUserLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeuserLookupTableModal.open({ id: managementOfChange.assignedToId, displayName: managementOfChange.userName }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=assignedToId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=userName]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=assignedToId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeuserLookupTableModal.open({ id: managementOfChange.implementedById, displayName: managementOfChange.userName2 }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=implementedById]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$managementOfChangeInformationForm.find('input[name=userName2]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=implementedById]').val(''); 
        });
		
        $('#OpenTypeOfChangeLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangetypeOfChangeLookupTableModal.open({ id: managementOfChange.typeOfChangeId, displayName: managementOfChange.typeOfChangeTitle }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeTitle]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeId]').val(data.id); 
            });
        });
		
		$('#ClearTypeOfChangeTitleButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeTitle]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeorganizationUnitLookupTableModal.open({ id: managementOfChange.organizationUnitId, displayName: managementOfChange.organizationUnitDisplayName }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=organizationUnitId]').val(''); 
        });

        //$('.save-button').click(function () {
        //    $("#target").submit();
        //});

            $("#ManagementOfChangeInformationsForm").submit(function (e) {
            e.preventDefault();
                e.stopImmediatePropagation();
                $("#typeOfChangeId").prop("disabled", false);

            //    _modalManager.setBusy(true);

            debugger;
            if (!_$managementOfChangeInformationForm.valid()) {
                return;
            }
            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            var Approvers = [];
                var elements = document.getElementsByClassName('aprrover');

                // Initialize an array to hold the DropDownTree instances  

                // Iterate through the elements and get each DropDownTree instance  
                for (var i = 0; i < elements.length; i++) {
                    var instance = ej.base.getComponent(elements[i], 'dropdowntree');
                    var selectedItem = instance.value[0].split("-");
                    Approvers.push(selectedItem[1]);
                }

                var Communicated = [];
                var elements = document.getElementById('communicatedTo');
                if (elements) {
                    var dropDownTreeInstance = ej.base.getComponent(document.getElementById('communicatedTo'), 'dropdowntree');
                    if (dropDownTreeInstance.value != null) {
                        var selectedIds = dropDownTreeInstance.value;
                        var transformedValues = selectedIds.map(function (val) {
                            var parts = val.split('-');
                            return parts.length > 1 ? parts[1] : null;
                        }).filter(function (val) {
                            return val !== null;
                        });
                        managementOfChange.Communicated = transformedValues;

                    }
                }
                // Initialize an array to hold the DropDownTree instances  

                // Iterate through the elements and get each DropDownTree instance  
                //for (var i = 0; i < elements.length; i++) {
                //    var instance = ej.base.getComponent(elements[i], 'dropdowntree');
                //    var selectedItem = instance.value[0].split("-");
                //    Communicated.push(selectedItem[1]);
                //}

                //$("#communicatedTo :selected").each(function () {
                  
                //    Communicated.push(this.value);
                //});

            Control = [];
            for (i in managementOfChange.Repeated) {
                var json = {};
                json["Id"] = managementOfChange.Repeated[i].RiskIdentificationId || '0';
                json["RiskCategoryId"] = managementOfChange.Repeated[i].riskCategoryId || '0';
                json["ControlLimit"] = managementOfChange.Repeated[i].controlLimit || '0';
                json["Remarks"] = managementOfChange.Repeated[i].remarks || '';
                //if (riskHazard.Repeated1[i].description != "")
                   Control.push(json);
                }
            //    managementOfChange.ImplementedById = managementOfChange["ManagementOfChange.ImplementedById"];
                managementOfChange.Approvers = Approvers;
                managementOfChange.RiskIdentification = Control;
                var options = {
                    initialFormData: new FormData(),
                    showLeafArrayIndexes: true,
                    includeNullValues: true,
                    mapping: function (value) {
                        if (typeof value === 'boolean') {
                            return +value ? '1' : '0';
                        }
                        return value;
                    }
                };

                var Form = window.jsonToFormData(managementOfChange, options);
            //let Form = new FormData($('form[name=ManagementOfChangeInformationsForm]')[0]);

           
            //    //  myDropzone.processQueue();
            //    //myDropzone[0].dropzone.files.forEach((file, i) => {
            //    //    //let { paramName } = myDropzone[0].dropzone.options;
            //    //    debugger
            //    //    Form.append("MyFile", file);
            //    //});
            
            //    Form.append("RiskIdentification", JSON.stringify(Control));

            //    $.each(managementOfChange.Repeated1, function (i, val) {

            //    console.log(val.Approvees);
            //        Form.append("Approvers", val.Approvees);
            //   });

                myDropzone[0].dropzone.files.forEach((file, i) => {
                    //let { paramName } = myDropzone[0].dropzone.options;
                    debugger
                    Form.append("MyFile", file);
                });
               // myDropzone.processQueue();

                debugger
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ManagementOfChanges/AddFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,
                success: function (response) {
                    _modalManager.setBusy(false);
                    debugger;
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');

                }
            });

  
            return false;
        });


        this.save = function () {

            $("#ManagementOfChangeInformationsForm").submit();
   //         if (!_$managementOfChangeInformationForm.valid()) {
   //             return;
   //         }
   //         //if ($('#ManagementOfChange_AssignedToId').prop('required') && $('#ManagementOfChange_AssignedToId').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
   //         //    return;
   //         //}
   //         //if ($('#ManagementOfChange_ImplementedById').prop('required') && $('#ManagementOfChange_ImplementedById').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
   //         //    return;
   //         //}
   //         //if ($('#ManagementOfChange_TypeOfChangeId').prop('required') && $('#ManagementOfChange_TypeOfChangeId').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('TypeOfChange')));
   //         //    return;
   //         //}
   //         //if ($('#ManagementOfChange_OrganizationUnitId').prop('required') && $('#ManagementOfChange_OrganizationUnitId').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
   //         //    return;
   //         //}

            

   //         var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();
            
            
            
			
			// _modalManager.setBusy(true);
			// _managementOfChangesService.createOrEdit(
			//	managementOfChange
			// ).done(function () {
   //            abp.notify.info(app.localize('SavedSuccessfully'));
   //            _modalManager.close();
   //            abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');
			// }).always(function () {
   //            _modalManager.setBusy(false);
			//});
        };
        
        
    };
})(jQuery);