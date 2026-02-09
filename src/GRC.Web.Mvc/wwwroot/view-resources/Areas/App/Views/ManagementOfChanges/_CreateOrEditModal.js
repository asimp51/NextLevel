(function ($) {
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

        // MOC Task Management Setup
        var _todolistsService = abp.services.app.todolists;
        var _$mocTasksTable = null;
        var mocTasksDataTable = null;
        var _permissions = {
            create: abp.auth.hasPermission('Pages.Todolists.Create'),
            edit: abp.auth.hasPermission('Pages.Todolists.Edit'),
            'delete': abp.auth.hasPermission('Pages.Todolists.Delete')
        };

        var _createOrEditMOCTaskModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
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
        var mocAllFiles = []; // For file uploads
        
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
            console.log('ProjectFileUserList loaded:', projectFileUserList.length, 'users');
        };
        
        // Expose initializeDropDownTree function
        this.initializeDropDownTree = initializeDropDownTree;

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

            // Initialize Select2 on all dropdowns with .select2 class
            _modalManager.getModal().find('.select2').select2({
                dropdownParent: _modalManager.getModal(),
                width: '100%'
            });

            // Initialize Select2 multiselect for MOC SubCategory
            _modalManager.getModal().find('.select2-multiple').select2({
                dropdownParent: _modalManager.getModal(),
                width: '100%',
                multiple: true,
                placeholder: app.localize('SelectSubCategories')
            });

            // MOC Task Management Event Handlers
            $(document).on('click', ".addMOCTask", function (e) {
                e.stopImmediatePropagation();
                
                _createOrEditMOCTaskModal.open({ 
                    Title: $("#ManagementOfChange_AutoCode").val() || "MOC Task", 
                    Description: window.location.href, 
                    MasterRecordId: this.id, 
                    ModuleId: 13 
                });
            });

            abp.event.on('app.createOrEditTodolist', function () {
                getMOCTasks();
            });

            function getMOCTasks() {
                if (mocTasksDataTable) {
                    mocTasksDataTable.ajax.reload();
                }
            }

            // Initialize MOC Tasks DataTable only in edit mode (when MOC ID exists and is valid)
            var mocId = $('#ManagementOfChange_Id').val();
            var isEditMode = mocId && mocId !== '' && mocId !== '0' && parseInt(mocId) > 0;
            _$mocTasksTable = _modalManager.getModal().find('#mocTasksTable');

            if (isEditMode && _$mocTasksTable.length > 0) {
                mocTasksDataTable = _$mocTasksTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,
                listAction: {
                    ajaxFunction: _todolistsService.getAllModule,
                    inputFilter: function () {
                        return {
                            filter: $('#MOCTasksTableFilter').val() || '',
                            titleFilter: $('#MOCTitleFilterId').val() || '',
                            descriptionFilter: $('#MOCDescriptionFilterId').val() || '',
                            maxMasterRecordIdFilter: $('#ManagementOfChange_Id').val(),
                            maxModuleIdFilter: 13
                        };
                    }
                },
                columnDefs: [
                    {
                        targets: 5,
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
                                    visible: function () {
                                        return _permissions.edit;
                                    },
                                    action: function (data) {
                                        _createOrEditMOCTaskModal.open({ 
                                            id: data.record.todolist.id, 
                                            MasterRecordId: data.record.todolist.masterRecordId, 
                                            ModuleId: 13 
                                        });
                                    }
                                },
                                {
                                    text: app.localize('Delete'),
                                    visible: function () {
                                        return _permissions.delete;
                                    },
                                    action: function (data) {
                                        deleteMOCTask(data.record.todolist.id);
                                    }
                                }
                            ]
                        }
                    },
                    {
                        targets: 0,
                        data: "todolist.title",
                        name: "title"
                    },
                    {
                        targets: 1,
                        data: "assignees",
                        name: "assignees",
                        render: function (assignees, type, row, meta) {
                            var html = "<div class='dropdown fs-sm d-flex align-items-center'>";
                            if (assignees && assignees.length > 0) {
                                for (i = 0; i < Math.min(assignees.length, 3); i++) {
                                    var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;
                                    html += '<a href="#" class="btn-m-s" title="' + assignees[i].fullName + '"><img src = "' + profilePicture + '" class="profile-image-sm rounded-circle">  </a >';
                                }
                                if (assignees.length > 3) {
                                    html += '<span class="badge badge-secondary">+' + (assignees.length - 3) + '</span>';
                                }
                            }
                            html += '</div>';
                            return html;
                        }
                    },
                    {
                        targets: 2,
                        data: "todolist.dueDate",
                        name: "dueDate",
                        render: function (dueDate) {
                            if (dueDate) {
                                return moment(dueDate).format('L');
                            }
                            return "";
                        }
                    },
                    {
                        targets: 3,
                        data: "todolist.status",
                        name: "Status",
                        render: function (Status) {
                            if (Status == 1) {
                                return '<span>ðŸ†• New</span>';
                            }
                            if (Status == 2) {
                                return '<span>ðŸƒâ€ In Progress</span>';
                            }
                            if (Status == 3) {
                                return '<span>ðŸš© On Hold</span>';
                            }
                            if (Status == 4) {
                                return '<span>âœ…  Completed</span>';
                            }
                            else {
                                return '<span>â°  Overdue</span>';
                            }
                        }
                    },
                    {
                        targets: 4,
                        data: "todolist.priority",
                        name: "Priority",
                        render: function (Priority) {
                            if (Priority == 1) {
                                return '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> Low</span>';
                            }
                            if (Priority == 2) {
                                return '<span> <i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i> Medium</span>';
                            }
                            if (Priority == 3) {
                                return '<span> <i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i>High</span>';
                            }
                            if (Priority == 4) {
                                return '<span> <i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i>Urgent</span>';
                            }
                            else {
                                return "";
                            }
                        }
                    }
                ]
                });
            } // End of DataTable initialization condition

            function deleteMOCTask(id) {
                abp.message.confirm(
                    app.localize('DeleteWarningMessage'),
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _todolistsService.delete({
                                id: id
                            }).done(function () {
                                getMOCTasks();
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }

            // MOC File Upload Setup - Simple handler
            var $attachmentBox = $("#attachment-box");
            var $attachmentsInput = $("#attachments");
            var $attachmentList = $("#attachment-list");

            // Function to add files to the list
            function addFilesToList(files) {
                for (var i = 0; i < files.length; i++) {
                    var file = files[i];
                    var fileItem = $('<div class="file-item mb-2">' +
                        '<span class="file-name">' + file.name + '</span>' +
                        '<span class="file-size ml-auto">(' + (file.size / 1024).toFixed(2) + ' KB)</span>' +
                        '<button type="button" class="btn btn-sm btn-outline-danger ml-2 remove-file">' + (app.localize('Remove') || 'Remove') + '</button>' +
                        '</div>');
                    $attachmentList.append(fileItem);
                    mocAllFiles.push(file);
                }
            }

            // Click to open file dialog
            $attachmentBox.on('click', function(e) {
                e.preventDefault();
                $attachmentsInput.trigger('click');
            });

            // Prevent click bubbling from input
            $attachmentsInput.on('click', function(e) {
                e.stopPropagation();
            });

            // File input change handler
            $attachmentsInput.on('change', function() {
                addFilesToList(this.files);
            });

            // Drag and drop handlers
            $attachmentBox.on('dragover', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).addClass('highlight');
            });

            $attachmentBox.on('dragleave', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).removeClass('highlight');
            });

            $attachmentBox.on('drop', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).removeClass('highlight');
                var files = e.originalEvent.dataTransfer.files;
                addFilesToList(files);
            });

            // Handle remove file button
            $(document).on('click', '.remove-file', function(e) {
                e.preventDefault();
                var $fileItem = $(this).closest('.file-item');
                var fileName = $fileItem.find('.file-name').text();

                // Remove from mocAllFiles array
                mocAllFiles = mocAllFiles.filter(function(f) {
                    return f.name !== fileName;
                });

                $fileItem.remove();
            });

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
            // Function to toggle all conditional fields based on Type of Change
            function toggleConditionalFields() {
                var selectedText = $("#ManagementOfChange_TypeOfChangeId").find('option:selected').text().toLowerCase();

                // Get all conditional containers
                var documentContainer = $("#document-container");
                var vendorContainer = $("#vendor-container");
                var softwareContainer = $("#software-container");
                var personnelContainer = $("#personnel-container");

                // Hide all conditional fields first
                documentContainer.hide();
                vendorContainer.hide();
                softwareContainer.hide();
                personnelContainer.hide();

                // Clear values when hiding (optional - prevents stale data)
                // Only clear if not editing existing record
                var isNewRecord = !$("#ManagementOfChange_Id").val();

                // Show specific fields based on Type of Change
                if (selectedText) {
                    // Document Change → Show Document dropdown
                    if (selectedText.includes('document')) {
                        documentContainer.show();
                        loadApprovedAndCurrentDocuments();
                    } else if (isNewRecord) {
                        $("#ManagementOfChange_DocumentManagementId").val('').trigger('change');
                    }

                    // Vendor/Supplier Change → Show Vendor dropdown
                    if (selectedText.includes('vendor') || selectedText.includes('supplier')) {
                        vendorContainer.show();
                    } else if (isNewRecord) {
                        $("#ManagementOfChange_VendorId").val('').trigger('change');
                    }

                    // Software/IT Change → Show Software dropdown
                    if (selectedText.includes('software') || selectedText.includes('it change')) {
                        softwareContainer.show();
                    } else if (isNewRecord) {
                        $("#ManagementOfChange_SoftwareId").val('').trigger('change');
                    }

                    // Personnel Change → Show Personnel User dropdown
                    if (selectedText.includes('personnel')) {
                        personnelContainer.show();
                    } else if (isNewRecord) {
                        // Clear ejs-dropdowntree value
                        var personnelDropdown = ej.base.getComponent(document.getElementById('ManagementOfChange_PersonnelUserId'), 'dropdowntree');
                        if (personnelDropdown) {
                            personnelDropdown.value = null;
                        }
                    }
                }

                // Special case: If opened from DMS (moduleId == 6), always show document
                if (moduleId == "6") {
                    documentContainer.show();
                }
            }

            // Legacy function name for backward compatibility
            function toggleDocumentManagementVisibility() {
                toggleConditionalFields();
            }

            // Note: loadApprovedAndCurrentDocuments() is now defined in outer scope

            // Auto-select "Document Change" if coming from DMS (RecordId has value)
            var recordId = $("#ManagementOfChange_RecordId").val();
            if (recordId && recordId !== '' && !$("#ManagementOfChange_Id").val()) {
                // Find and select the option containing "document" text
                $("#ManagementOfChange_TypeOfChangeId option").each(function() {
                    if ($(this).text().toLowerCase().includes('document')) {
                        $("#ManagementOfChange_TypeOfChangeId").val($(this).val()).trigger('change');
                        return false; // break the loop
                    }
                });
            }

            // Note: Conditional field visibility is handled by initializeTypeOfChangeConditional() in initializeNewMOCFunctionality()

            // Initialize MOC multiselect functionality
            initializeMOCMultiselect();

            // Disable SubCategory by default if no Category is selected
            var initialCategoryVal = $("#ManagementOfChange_MOCCategoryId").val();
            if (!initialCategoryVal || initialCategoryVal === '') {
                $("#ManagementOfChange_MOCSubCategoryId").prop('disabled', true).trigger('change');
            }

            // Handle MOCCategory change to filter MOCSubCategory (use namespaced event to not interfere with Select2)
            $("#ManagementOfChange_MOCCategoryId").off('change.subcategory').on('change.subcategory', function() {
                var selectedMOCCategoryId = $(this).val();
                var mocSubCategoryDropdown = $("#ManagementOfChange_MOCSubCategoryId");

                // Destroy Select2 before modifying options
                if (mocSubCategoryDropdown.hasClass('select2-hidden-accessible')) {
                    mocSubCategoryDropdown.select2('destroy');
                }

                // Clear current options
                mocSubCategoryDropdown.empty();

                if (selectedMOCCategoryId && selectedMOCCategoryId !== '') {
                    // Disable while loading
                    mocSubCategoryDropdown.prop('disabled', true);

                    // Make AJAX call to get filtered subcategories
                    $.ajax({
                        url: abp.appPath + 'App/ManagementOfChanges/GetMOCSubCategoriesByMOCCategory',
                        type: 'GET',
                        data: { mocCategoryId: selectedMOCCategoryId },
                        success: function(result) {
                            // Clear again to be sure (prevent duplicates)
                            mocSubCategoryDropdown.empty();

                            // Add filtered options
                            if (result.result && result.result.length > 0) {
                                $.each(result.result, function(index, item) {
                                    mocSubCategoryDropdown.append(
                                        $('<option></option>').val(item.id).text(item.displayName)
                                    );
                                });
                            }

                            // Enable dropdown
                            mocSubCategoryDropdown.prop('disabled', false);

                            // Re-initialize Select2 multiselect
                            mocSubCategoryDropdown.select2({
                                dropdownParent: _modalManager.getModal(),
                                width: '100%',
                                multiple: true,
                                placeholder: app.localize('SelectSubCategories') || 'Select Sub Categories'
                            });
                        },
                        error: function() {
                            mocSubCategoryDropdown.prop('disabled', true);
                            // Re-initialize Select2 even on error
                            mocSubCategoryDropdown.select2({
                                dropdownParent: _modalManager.getModal(),
                                width: '100%',
                                multiple: true,
                                placeholder: app.localize('SelectSubCategories') || 'Select Sub Categories'
                            });
                            abp.notify.error('Error loading MOC Sub Categories');
                        }
                    });
                } else {
                    // If no MOCCategory selected, disable MOCSubCategory and re-init Select2
                    mocSubCategoryDropdown.prop('disabled', true);
                    mocSubCategoryDropdown.select2({
                        dropdownParent: _modalManager.getModal(),
                        width: '100%',
                        multiple: true,
                        placeholder: app.localize('SelectSubCategories') || 'Select Sub Categories'
                    });
                }
            });
            
            // Handle OrganizationUnit change to filter BIProcess
            $("#ManagementOfChange_OrganizationUnitId").change(function() {
                var selectedOrganizationUnitId = $(this).val();
                var processDropdown = $("#ManagementOfChange_ProcessId");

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
            $("#ManagementOfChange_ChangeDuration").change(function() {
                var selectedDuration = $(this).val();
                var temporaryDateContainer = $("#temporary-date-container");

                if (selectedDuration === '2') { // 2 = Temporary
                    temporaryDateContainer.show();
                    temporaryDateContainer.find('#ManagementOfChange_ImplementationDate').prop('required', true);
                } else {
                    temporaryDateContainer.hide();
                    temporaryDateContainer.find('#ManagementOfChange_ImplementationDate').prop('required', false);
                }
            });
            
            // Handle formal study radio buttons
            $('input[name="IsFormalStudy"]').change(function() {
                var studyDetailsContainer = $("#study-details");

                if ($(this).val() === '1' && $(this).is(':checked')) {
                    studyDetailsContainer.show();
                    studyDetailsContainer.find('#ManagementOfChange_StudyDetails').prop('required', true);
                } else {
                    studyDetailsContainer.hide();
                    studyDetailsContainer.find('#ManagementOfChange_StudyDetails').prop('required', false);
                }
            });

            // Handle training required radio buttons
            $('input[name="IsFormalTraining"]').change(function() {
                var trainingItemsContainer = $("#training-items-container");

                if ($(this).val() === '1' && $(this).is(':checked')) {
                    trainingItemsContainer.show();
                } else {
                    trainingItemsContainer.hide();
                }
            });
            
            // Add impact items - supports multiselect subcategories
            $(document).on('click', '#add-impact', function () {
                const category = $('#ManagementOfChange_MOCCategoryId').val();
                const subcategories = $('#ManagementOfChange_MOCSubCategoryId').val(); // Array for multiselect

                if (!category || category === '') {
                    abp.message.warn(app.localize('PleaseSelectCategoryFirst'));
                    return;
                }

                if (!subcategories || subcategories.length === 0) {
                    abp.message.warn(app.localize('PleaseSelectSubCategoryFirst'));
                    return;
                }

                const categoryText = $('#ManagementOfChange_MOCCategoryId option:selected').text();

                // Loop through each selected subcategory
                subcategories.forEach(function(subcatId) {
                    // Check if already added
                    if ($(`.impact-item-card[data-subcategory="${subcatId}"]`).length > 0) {
                        return; // Skip if already exists
                    }

                    const subcatText = $(`#ManagementOfChange_MOCSubCategoryId option[value="${subcatId}"]`).text();
                    const itemIndex = $('.impact-item-card').length;

                    // Add to impactItems array for JSON serialization
                    impactItems.push({
                        categoryId: category,
                        categoryName: categoryText,
                        subCategoryId: subcatId,
                        subCategoryName: subcatText,
                        impactLevel: '0',
                        comments: ''
                    });

                    const newItem = `
                        <div class="impact-item-card" data-category="${category}" data-subcategory="${subcatId}" data-index="${itemIndex}">
                            <div class="impact-item-header">
                                <h5 class="impact-item-title">${subcatText}</h5>
                                <button type="button" class="btn btn-outline-danger btn-sm btn-remove-impact">
                                    <i class="fa fa-trash"></i> ${app.localize('Remove')}
                                </button>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>${app.localize('Category')}</label>
                                        <select class="form-control impact-category" disabled>
                                            <option value="${category}" selected>${categoryText}</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>${app.localize('SubCategory')}</label>
                                        <select class="form-control impact-subcategory" disabled>
                                            <option value="${subcatId}" selected>${subcatText}</option>
                                        </select>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>${app.localize('ImpactLevel')}</label>
                                        <select class="form-control impact-level" data-index="${itemIndex}">
                                            <option value="0">${app.localize('NoImpact')}</option>
                                            <option value="1">${app.localize('Low')}</option>
                                            <option value="2">${app.localize('Medium')}</option>
                                            <option value="3">${app.localize('High')}</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>${app.localize('Comments')}</label>
                                        <input type="text" class="form-control impact-comments" data-index="${itemIndex}" placeholder="${app.localize('EnterComments')}">
                                    </div>
                                </div>
                            </div>
                        </div>
                    `;

                    $('#impact-items-container').append(newItem);
                });

                // Reset subcategory dropdown
                $('#ManagementOfChange_MOCSubCategoryId').val(null).trigger('change');

                // Update the hidden JSON field
                updateImpactItemsJson();
                updateImpactChart();
            });

            // Update impactItems array when impact level changes
            $(document).on('change', '.impact-level', function() {
                var index = $(this).data('index');
                if (index !== undefined && impactItems[index]) {
                    impactItems[index].impactLevel = $(this).val();
                    updateImpactItemsJson();
                    updateImpactChart();
                }
            });

            // Update impactItems array when comments change
            $(document).on('change blur', '.impact-comments', function() {
                var index = $(this).data('index');
                if (index !== undefined && impactItems[index]) {
                    impactItems[index].comments = $(this).val();
                    updateImpactItemsJson();
                }
            });

            // Legacy code below - keeping for backwards compatibility
            $(document).on('click', '#add-impact-legacy', function () {
                const category = $('#mocCategoryId').val();
                const subcategories = $('#mocSubCategoryId').val();

                if (!category || category === '' || category === 'Select MOC Category') {
                    alert('Please select a MOC category first');
                    return;
                }

                if (!subcategories || subcategories.length === 0 || (Array.isArray(subcategories) && subcategories.every(val => val === '' || val === 'Select MOC Category first'))) {
                    alert('Please select at least one sub-category');
                    return;
                }

                const categoryText = $('#mocCategoryId option:selected').text();

                subcategories.forEach(function (subcatVal) {
                    const subcategoryText = $(`#mocSubCategoryId option[value="${subcatVal}"]`).text();

                    if ($(`.impact-item[data-subcategory="${subcatVal}"]`).length > 0) {
                        return;
                    }

                    const newItem = `
                        <div class="impact-item" data-category="${category}" data-subcategory="${subcatVal}">
                            <div class="impact-item-header">
                                <div class="impact-item-title">${subcategoryText}</div>
                                <button class="btn btn-sm btn-outline-danger remove-impact">Remove</button>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <label class="form-label">Category</label>
                                    <select class="form-control impact-category" name="impactItems[].categoryId" disabled>
                                        <option value="${category}">${categoryText}</option>
                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Sub-category</label>
                                    <select class="form-control impact-subcategory" name="impactItems[].subCategoryId" disabled>
                                        <option value="${subcatVal}">${subcategoryText}</option>
                                    </select>
                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="col-md-6">
                                    <label class="form-label">Impact Level</label>
                                    <select class="form-control impact-level" name="impactItems[].impactLevel">
                                        <option value="none">No Impact</option>
                                        <option value="low">Low Impact</option>
                                        <option value="medium">Medium Impact</option>
                                        <option value="high">High Impact</option>
                                    </select>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Comments</label>
                                    <input type="text" class="form-control impact-comment" name="impactItems[].comments" placeholder="Enter comments">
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
          
            // Remove impact item (supports both old .impact-item and new .impact-item-card)
            $(document).on('click', '.remove-impact, .btn-remove-impact', function() {
                var $card = $(this).closest('.impact-item, .impact-item-card');
                var index = $card.data('index');

                // Remove from impactItems array
                if (index !== undefined && impactItems[index]) {
                    impactItems.splice(index, 1);
                    // Rebuild UI to fix indices
                    rebuildImpactItemCards();
                } else {
                    $card.remove();
                }

                updateImpactItemsJson();
                updateImpactChart();
            });

            // Update impact level selection (for legacy items with dropdowns)
            $(document).on('change', '.impact-level', function() {
                updateImpactChart();
            });

            // Update impact chart
            function updateImpactChart() {
                // Count impact items by category
                var categoryCount = {};

                // Support both old .impact-item and new .impact-item-card
                $('.impact-item, .impact-item-card').each(function() {
                    var category = $(this).data('category');
                    if (category) {
                        // Get category text from dropdown or title
                        var categoryText = $(this).find('.impact-category option:selected').text()
                            || $(this).find('.impact-item-title').text().split(' - ')[0]
                            || 'Unknown';
                        if (!categoryCount[categoryText]) {
                            categoryCount[categoryText] = 0;
                        }
                        categoryCount[categoryText]++;
                    }
                });

                var labels = Object.keys(categoryCount);
                var data = Object.values(categoryCount);

                // If no items, show empty chart message
                if (labels.length === 0) {
                    labels = ['No Items'];
                    data = [0];
                }

                // Update chart
                var ctx = document.getElementById('impactChart');
                if (!ctx) return;

                ctx = ctx.getContext('2d');

                if (window.impactChart && typeof window.impactChart.destroy === 'function') {
                    window.impactChart.destroy();
                }

                window.impactChart = new Chart(ctx, {
                    type: 'doughnut',
                    data: {
                        labels: labels,
                        datasets: [{
                            label: 'Impact Categories',
                            data: data,
                            backgroundColor: [
                                '#341F97',
                                '#5D3FD3',
                                '#2ecc71',
                                '#f39c12',
                                '#e74c3c',
                                '#3498db',
                                '#9b59b6'
                            ],
                            borderWidth: 1
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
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
                // Initialize existing impact item dropdowns
                initializeExistingImpactItems();
                // Update charts for existing data
                updateImpactChart();
                updateCostCharts();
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
            
            //$(document).on('change', 'input:radio[name="isRisk"]', function (e) {
                
            //    if (this.value == 1) {
            //        $("#kt_repeater_3").hide()
            //    }
            //    else {
            //        $("#kt_repeater_3").show()

            //    }


            //});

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


            //$('#kt_repeater_3').repeater({
            //    initEmpty: false,

            //    defaultValues: {
            //        'text-input': 'foo'
            //    },

            //    show: function () {
            //        $(this).find("div[id='ion'").hide();
            //        debugger;
            //        var repeaterItems = $('span[id="incrementH"]').length;
            //        var el = $(this).prev().find(".S").children().children("input").attr("id");
            //        el = Math.random();//parseInt(el);
            //        $(this).find(".input-group-append").children().attr("id", "");

            //        $(this).find(".custom-checkbox").find("input[class='custom-control-input'").attr('id', "checkmeout" + el);
            //        $(this).find(".custom-checkbox").find("label[class='custom-control-label'").attr('for', "checkmeout" + el);
            //        $(this).find(".custom-checkbox").find("input[class='custom-control-input'").prop('disabled', false);

            //        $(this).find("input*[id*='customRadio4']").attr('id', "customRadio4" + (el + repeaterItems));
            //        $(this).find("label*[for*='customRadio4']").attr('for', "customRadio4" + (el + repeaterItems));
            //        $(this).find("input*[id*='customRadio5']").attr('id', "customRadio5" + (el + repeaterItems));
            //        $(this).find("label*[for*='customRadio5']").attr('for', "customRadio5" + (el + repeaterItems));
            //        $(this).find("input*[id*='customRadio6']").attr('id', "customRadio6" + (el + repeaterItems));
            //        $(this).find("label*[for*='customRadio6']").attr('for', "customRadio6" + (el + repeaterItems));
            //        ////}
            //        //debugger;
            //        //if ($(this).find("a").length != 0) {
            //        //    var id = $(this).find("a")[0].id;
            //        //    $(this).find("a[id='" + id + "'").attr('id', "");
            //        //    $(this).find("div[class='input-group-append'").attr('id', "");

            //        //    $(this).find("div")[6].innerHTML = "";

            //        //}
            //        $(this).find(".input-group-append").attr("id", "");


            //        $(this).slideDown();

            //        //var ctlrscore = 0;
            //        //var Totalctlrscore = 0;
            //        //var dataId = @itm.Id;
            //        //// var id = $("#" + dataId+":checked ")[0].id.substring(12);
            //        //debugger;
            //        //var rVal = ($("input[type=radio][data-id=" + dataId + "]").length / 3)
            //        //for (i = 0; i < rVal; i++) {

            //        //    if ($(":checked[data-id=" + dataId + "]")[i] != undefined) {
            //        //        if ($(":checked[data-id=" + dataId + "]")[i].value == 1) {
            //        //            ctlrscore += 100
            //        //        }
            //        //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 2) {
            //        //            ctlrscore += 66
            //        //        }
            //        //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 3) {
            //        //            ctlrscore += 33
            //        //        }
            //        //    }
            //        //}
            //        //if (ctlrscore != 0) {
            //        //    Totalctlrscore = parseInt((ctlrscore / rVal));
            //        //}
            //        //else {
            //        //    Totalctlrscore = 0;

            //        //}
            //        //$("#CT" + dataId).text(Totalctlrscore + "%");
            //    },

            //    hide: function (deleteElement) {
            //        debugger
            //        //var params = @itm.Id;
            //        var id = $(this).find(".input-group-append").children()[0].id;
            //        if (id != "") {
            //            abp.message.confirm(
            //                '',
            //                app.localize('AreYouSure'),
            //                function (isConfirmed) {
            //                    if (isConfirmed) {
            //                        abp.ui.setBusy();

            //                        _riskMitigationsService.delete({
            //                            id: id
            //                        }).done(function () {
            //                            abp.ui.clearBusy();
            //                            $(this).slideUp(deleteElement);
            //                            abp.notify.success(app.localize('SuccessfullyDeleted'));
            //                            var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

            //                            for (let i = 0; i < repeaterItems; i++) {
            //                                if ((parseInt(this.innerText) - 1) == i) {
            //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

            //                                }
            //                                else if ((parseInt(this.innerText) - 1) < i) {
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

            //                                }
            //                                else {
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

            //                                }
            //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
            //                            }
            //                        });
            //                    }
            //                }
            //            );
            //        }
            //        else {
            //            $(this).slideUp(deleteElement);
            //            var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

            //            for (let i = 0; i < repeaterItems; i++) {
            //                if ((parseInt(this.innerText) - 1) == i) {
            //                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

            //                }
            //                else if ((parseInt(this.innerText) - 1) < i) {
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

            //                }
            //                else {
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

            //                }
            //            }
            //        }

            //        deleteElement();

            //        //var ctlrscore = 0;
            //        //var Totalctlrscore = 0;
            //        //var dataId = params
            //        //// var id = $("#" + dataId+":checked ")[0].id.substring(12);
            //        //debugger;
            //        //var rVal = ($("input[type=radio][data-id=" + dataId + "]").length / 3)
            //        //for (i = 0; i < rVal; i++) {

            //        //    if ($(":checked[data-id=" + dataId + "]")[i] != undefined) {
            //        //        if ($(":checked[data-id=" + dataId + "]")[i].value == 1) {
            //        //            ctlrscore += 100
            //        //        }
            //        //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 2) {
            //        //            ctlrscore += 66
            //        //        }
            //        //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 3) {
            //        //            ctlrscore += 33
            //        //        }
            //        //    }

            //        //}
            //        //if (ctlrscore != 0) {
            //        //    Totalctlrscore = parseInt((ctlrscore / rVal));
            //        //}
            //        //else {
            //        //    Totalctlrscore = 0;

            //        //}
            //        //$("#CT" + dataId).text(Totalctlrscore + "%");
            //    }
            //});


        };
        debugger
       
                      
        function initializeDropDownTree(element) {
            debugger
            console.log('Initializing DropDownTree for element:', element);
            var dropDownTreeObj = new ej.dropdowns.DropDownTree({
                // showCheckBox: true,
                width: '100%',
                popupHeight: '350px',
                allowFiltering: true,
                cssClass: 'ddt-template',
                placeholder: 'Select an employee',
                headerTemplate: '<div class="head">Employee List</div>',
                itemTemplate: '${conditionalTemplate1(data) }',
                valueTemplate: '${valueTemplate1(data) }',
                fields: {
                    dataSource: data, // Replace with your data source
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

        //var myDropzone = $("#myDropzone").dropzone({
        //    url: "/App/DocumentManagements/AddFile",
        //    autoProcessQueue: false,
        //    autoDiscover: false,
        //    uploadMultiple: false,
        //    parallelUploads: 1,
        //    maxFiles: 1,
        //    paramName: name,
        //    addRemoveLinks: true,
        //    chunking: true,
        //    retryChunks: true,
        //    parallelChunkUploads: true,
        //    acceptedFiles: ".png,.jpg,.gif,.bmp,.jpeg,.pdf, .docx, .xlsx,pptx",// use this to restrict file type


        //});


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

        // Impact Assessment functionality
        var impactChart = null;
        
        
        // Remove impact item
        $(document).on('click', '.remove-impact', function() {
            $(this).closest('.impact-item').remove();
            updateImpactChart();
        });
        
        // Update impact chart when impact level changes
        $(document).on('change', '.impact-level', function() {
            updateImpactChart();
        });
        
        // Handle category change for existing impact items
        $(document).on('change', '.impact-category', function() {
            var $categoryDropdown = $(this);
            var $subcategoryDropdown = $categoryDropdown.closest('.impact-item').find('.impact-subcategory');
            var selectedCategoryId = $categoryDropdown.val();
            
            // Clear subcategory dropdown
            $subcategoryDropdown.empty().append('<option value="">Select MOC Sub-Category</option>');
            
            if (selectedCategoryId && selectedCategoryId !== '') {
                // Disable subcategory dropdown while loading
                $subcategoryDropdown.prop('disabled', true);
                
                // Make AJAX call to get filtered subcategories
                $.ajax({
                    url: abp.appPath + 'App/ManagementOfChanges/GetMOCSubCategoryByMOCCategoryId',
                    type: 'GET',
                    data: { mocCategoryId: selectedCategoryId },
                    success: function(result) {
                        // Enable dropdown
                        $subcategoryDropdown.prop('disabled', false);
                        
                        // Add filtered options
                        $.each(result.result, function(index, item) {
                            $subcategoryDropdown.append(
                                $('<option></option>').val(item.id).text(item.displayName)
                            );
                        });
                    },
                    error: function() {
                        $subcategoryDropdown.prop('disabled', false);
                        abp.notify.error('Error loading MOC Sub Categories');
                    }
                });
            } else {
                // If no category selected, disable subcategory
                $subcategoryDropdown.prop('disabled', true);
            }
        });
        
        // Update impact chart
        function updateImpactChart() {
            var impactData = { none: 0, low: 0, medium: 0, high: 0 };
            
            $('.impact-item').each(function() {
                var level = $(this).find('.impact-level').val();
                if (impactData.hasOwnProperty(level)) {
                    impactData[level]++;
                }
            });
            
            var ctx = document.getElementById('impactChart');
            if (!ctx) return;
            
            if (impactChart) {
                impactChart.destroy();
            }
            
            impactChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: ['No Impact', 'Low Impact', 'Medium Impact', 'High Impact'],
                    datasets: [{
                        label: 'Number of Items',
                        data: [impactData.none, impactData.low, impactData.medium, impactData.high],
                        backgroundColor: [
                            'rgba(108, 117, 125, 0.6)',
                            'rgba(40, 167, 69, 0.6)',
                            'rgba(255, 193, 7, 0.6)',
                            'rgba(220, 53, 69, 0.6)'
                        ],
                        borderColor: [
                            'rgba(108, 117, 125, 1)',
                            'rgba(40, 167, 69, 1)',
                            'rgba(255, 193, 7, 1)',
                            'rgba(220, 53, 69, 1)'
                        ],
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        title: {
                            display: true,
                            text: 'Impact Assessment Overview'
                        }
                    },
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
        
        // Initialize existing impact items dropdowns in edit mode
        function initializeExistingImpactItems() {
            $('.impact-item').each(function() {
                var $impactItem = $(this);
                var categoryId = $impactItem.find('.impact-category').data('categoryid');
                var selectedSubCat = $impactItem.find('.impact-subcategory').data('selectedsubcat');
                var $subcategoryDropdown = $impactItem.find('.impact-subcategory');
                
                if (categoryId) {
                    // Make AJAX call to get subcategories for this category
                    $.ajax({
                        url: abp.appPath + 'App/ManagementOfChanges/GetMOCSubCategoryByMOCCategoryId',
                        type: 'GET',
                        data: { mocCategoryId: categoryId },
                        success: function(result) {
                            // Clear current options
                            $subcategoryDropdown.empty().append('<option value="">Select MOC Sub-Category</option>');
                            
                            // Add filtered options
                            $.each(result.result, function(index, item) {
                                var selected = item.id == selectedSubCat ? 'selected' : '';
                                $subcategoryDropdown.append(
                                    $('<option></option>').val(item.id).text(item.displayName).prop('selected', item.id == selectedSubCat)
                                );
                            });
                        },
                        error: function() {
                            console.log('Error loading subcategories for existing impact item');
                        }
                    });
                }
            });
        }

        // Cost management functionality
        var costChart = null;
        var costPieChart = null;
        
        // NOTE: Add cost button handler is defined in initializeCostItems() function below
        // This ensures proper JSON tracking of cost items
        
        // Update cost charts
        function updateCostCharts() {
            var costItemsData = [];
            var totalCost = 0;

            $('#cost-items-container .cost-item').each(function() {
                var description = $(this).find('.cost-description').val() || 'Unnamed Item';
                // Support both old (.cost-amount) and new (.cost-estimated) field classes
                var amount = parseFloat($(this).find('.cost-estimated').val()) || parseFloat($(this).find('.cost-amount').val()) || 0;

                if (description && amount > 0) {
                    costItemsData.push({ description: description, amount: amount });
                    totalCost += amount;
                }
            });

            updateCostBarChart(costItemsData);
            updateCostPieChart(costItemsData, totalCost);
        }
        
        // Update cost bar chart
        function updateCostBarChart(costItems) {
            var ctx = document.getElementById('costChart');
            if (!ctx) return;
            
            if (costChart) {
                costChart.destroy();
            }
            
            costChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: costItems.map(item => item.description.substring(0, 20) + (item.description.length > 20 ? '...' : '')),
                    datasets: [{
                        label: 'Cost Amount',
                        data: costItems.map(item => item.amount),
                        backgroundColor: 'rgba(52, 31, 151, 0.6)',
                        borderColor: 'rgba(52, 31, 151, 1)',
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        title: {
                            display: true,
                            text: 'Cost Breakdown'
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: function(value) {
                                    return '$' + value.toLocaleString();
                                }
                            }
                        }
                    }
                }
            });
        }
        
        // Update cost pie chart
        function updateCostPieChart(costItems, totalCost) {
            var ctx = document.getElementById('costPieChart');
            if (!ctx) return;
            
            if (costPieChart) {
                costPieChart.destroy();
            }
            
            var colors = [
                'rgba(52, 31, 151, 0.8)',
                'rgba(255, 99, 132, 0.8)',
                'rgba(54, 162, 235, 0.8)',
                'rgba(255, 205, 86, 0.8)',
                'rgba(75, 192, 192, 0.8)',
                'rgba(153, 102, 255, 0.8)',
                'rgba(255, 159, 64, 0.8)'
            ];
            
            costPieChart = new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: costItems.map(item => item.description),
                    datasets: [{
                        data: costItems.map(item => item.amount),
                        backgroundColor: colors.slice(0, costItems.length),
                        borderWidth: 2,
                        borderColor: '#fff'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        title: {
                            display: true,
                            text: 'Cost Distribution'
                        },
                        legend: {
                            display: costItems.length > 0,
                            position: 'bottom'
                        },
                        tooltip: {
                            callbacks: {
                                label: function(context) {
                                    var percentage = ((context.parsed / totalCost) * 100).toFixed(1);
                                    return context.label + ': $' + context.parsed.toLocaleString() + ' (' + percentage + '%)';
                                }
                            }
                        }
                    }
                }
            });
        }
        // Note: Do NOT add a separate .save-button click handler here.
        // The ModalManager calls this.save() which triggers form submit.
        // Having both causes double-save.

            $("#ManagementOfChangeInformationsForm").submit(function (e) {
            e.preventDefault();
                e.stopImmediatePropagation();
                $("#typeOfChangeId").prop("disabled", false);

            if (!_$managementOfChangeInformationForm.valid()) {
                return;
                }

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

                // Get PersonnelUserId from ejs-dropdowntree
                var personnelElement = document.getElementById('ManagementOfChange_PersonnelUserId');
                if (personnelElement) {
                    var personnelDropdown = ej.base.getComponent(personnelElement, 'dropdowntree');
                    if (personnelDropdown && personnelDropdown.value != null && personnelDropdown.value.length > 0) {
                        var selectedPersonnel = personnelDropdown.value[0];
                        var parts = selectedPersonnel.split('-');
                        managementOfChange.PersonnelUserId = parts.length > 1 ? parseInt(parts[1]) : parseInt(selectedPersonnel);
                    } else {
                        managementOfChange.PersonnelUserId = null;
                    }
                }

                // Use JSON values from hidden inputs
                managementOfChange.CostItemsJson = $('#ManagementOfChange_CostItemsJson').val() || '[]';
                managementOfChange.TrainingItemsJson = $('#ManagementOfChange_TrainingItemsJson').val() || '[]';
                managementOfChange.ImpactItemsJson = $('#ManagementOfChange_ImpactItemsJson').val() || '[]';

                _modalManager.setBusy(true);

                // Step 1: Save MOC data via AppService
                _managementOfChangesService.createOrEdit(managementOfChange)
                    .done(function (mocId) {
                        if (mocId) {
                            $('#ManagementOfChange_Id').val(mocId);
                            managementOfChange.Id = mocId;
                        }

                        // Step 2: If there are files, upload them separately
                        if (mocAllFiles.length > 0 && mocId) {
                            uploadMOCFiles(mocId);
                        } else {
                            onSaveComplete(mocId);
                        }
                    })
                    .fail(function (error) {
                        _modalManager.setBusy(false);
                        abp.notify.error(app.localize('SaveFailed') || 'Save failed');
                    });

            // Function to upload files after MOC is saved
            function uploadMOCFiles(mocId) {
                var formData = new FormData();
                formData.append('mocId', mocId);

                mocAllFiles.forEach(function (file) {
                    formData.append('files', file);
                });

                $.ajax({
                    method: 'POST',
                    url: abp.appPath + 'App/ManagementOfChanges/UploadMOCDocuments',
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function (response) {
                        onSaveComplete(mocId);
                    },
                    error: function () {
                        abp.notify.warn(app.localize('MOCSavedButFileUploadFailed') || 'MOC saved but file upload failed');
                        onSaveComplete(mocId);
                    }
                });
            }

            // Function called when save is complete
            function onSaveComplete(mocId) {
                _modalManager.setBusy(false);
                abp.notify.info(app.localize('SavedSuccessfully'));

                // Show tabs that appear after first save (Approval + Documents Vault)
                $('#approval-tab-item').show();
                $('#documents-tab-item').show();

                // Update edit mode flag
                $('#ManagementOfChange_IsEditMode').val('true');

                // Show QR code container and regenerate QR code
                $('.qrcode-container').parent().show();
                generateQRCode();

                // Clear the files array after successful upload
                mocAllFiles = [];
                $('#attachment-list').empty();

                abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');
            }

            // Function to show Implementation and Tasks tabs after approval
            function showPostApprovalTabs() {
                $('#implementation-tab-item').show();
                $('#tasks-tab-item').show();
            }

            // Listen for MOC approval event to show post-approval tabs
            abp.event.on('app.moc.approved', function () {
                showPostApprovalTabs();
                $('#ManagementOfChange_IsApproved').val('1');
            });

            return false;
        });


        // MOC File Upload Functions
        function setupMOCAttachmentPanel(areaSelector, inputSelector, previewSelector, filesArray) {
            var $area = $(areaSelector);
            var $input = $(inputSelector);
            var $preview = $(previewSelector);

            // Prevent click bubbling from input to area
            $input.on('click', function (e) {
                e.stopPropagation();
            });

            // Click to open file dialog
            $area.on('click', function () { $input.click(); });

            // Drag and drop handlers
            $area.on('dragover', function (e) {
                e.preventDefault();
                $area.addClass('highlight');
            });

            $area.on('dragleave', function () {
                $area.removeClass('highlight');
            });

            $area.on('drop', function (e) {
                e.preventDefault();
                $area.removeClass('highlight');
                var newFiles = Array.from(e.originalEvent.dataTransfer.files);
                addMOCFiles(newFiles);
            });

            $input.on('change', function () {
                var newFiles = Array.from(this.files);
                addMOCFiles(newFiles);
            });

            function addMOCFiles(newFiles) {
                newFiles.forEach(function (file) {
                    if (isValidMOCFileType(file)) {
                        // Check for duplicates
                        var isDuplicate = filesArray.some(function (existingFile) {
                            return existingFile.name === file.name && existingFile.size === file.size;
                        });

                        if (!isDuplicate) {
                            filesArray.push(file);
                            displayMOCFile(file, $preview);
                        } else {
                            abp.notify.warn('File already added: ' + file.name);
                        }
                    }
                });
                
                updateMOCInputFiles(inputSelector, filesArray);
            }
        }

        function displayMOCFile(file, $preview) {
            var fileId = 'file_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
            var iconClass = getMOCFileIcon(file.name);
            var isImage = file.type.startsWith('image/');

            var fileHtml = `
                <div class="file-item" id="${fileId}">
                    <div class="file-preview">
                        ${isImage ? 
                            `<img src="${URL.createObjectURL(file)}" alt="${file.name}" class="preview-img" />` : 
                            `<i class="${iconClass}"></i>`
                        }
                    </div>
                    <span class="file-name" title="${file.name}">
                        ${file.name.length > 20 ? file.name.substring(0, 17) + '...' : file.name}
                    </span>
                    <button type="button" class="btn btn-sm btn-danger delete-cross" onclick="removeMOCFile('${fileId}', '${file.name}')">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
            `;

            $preview.append(fileHtml);
        }

        function getMOCFileIcon(fileName) {
            var extension = fileName.toLowerCase().split('.').pop();
            switch (extension) {
                case 'pdf': return 'fas fa-file-pdf text-danger';
                case 'doc':
                case 'docx': return 'fas fa-file-word text-primary';
                case 'xls':
                case 'xlsx': return 'fas fa-file-excel text-success';
                case 'ppt':
                case 'pptx': return 'fas fa-file-powerpoint text-warning';
                case 'jpg':
                case 'jpeg':
                case 'png':
                case 'gif':
                case 'bmp':
                case 'webp': return 'fas fa-file-image text-info';
                default: return 'fas fa-file text-secondary';
            }
        }

        function isValidMOCFileType(file) {
            const allowedTypes = {
                'image/jpeg': true, 'image/png': true, 'image/gif': true,
                'application/pdf': true,
                'application/msword': true,
                'application/vnd.openxmlformats-officedocument.wordprocessingml.document': true,
                'application/vnd.ms-excel': true,
                'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': true,
                'application/vnd.ms-powerpoint': true,
                'application/vnd.openxmlformats-officedocument.presentationml.presentation': true
            };

            const extension = file.name.toLowerCase().split('.').pop();
            const allowedExtensions = {
                'jpg': true, 'jpeg': true, 'png': true, 'gif': true,
                'pdf': true, 'doc': true, 'docx': true,
                'xls': true, 'xlsx': true, 'ppt': true, 'pptx': true
            };

            if (!allowedTypes[file.type] && !allowedExtensions[extension]) {
                abp.notify.warn('File type not allowed: ' + file.name + '\nOnly images, PDF, Word, Excel, and PowerPoint files are allowed.');
                return false;
            }

            const maxSize = 20 * 1024 * 1024; // 20MB
            if (file.size > maxSize) {
                abp.notify.warn('File too large (max 20MB): ' + file.name);
                return false;
            }

            return true;
        }

        function updateMOCInputFiles(inputSelector, filesArray) {
            var input = document.querySelector(inputSelector);
            if (!input) return;
            var dt = new DataTransfer();
            filesArray.forEach(function (file) {
                dt.items.add(file);
            });
            input.files = dt.files;
        }

        // Global function for removing files
        window.removeMOCFile = function(fileId, fileName) {
            // Remove from visual display
            $('#' + fileId).remove();
            
            // Remove from filesArray
            var index = mocAllFiles.findIndex(function(file) {
                return file.name === fileName;
            });
            if (index > -1) {
                mocAllFiles.splice(index, 1);
                updateMOCInputFiles('#MOCFiles', mocAllFiles);
            }
        };

        // Global function for copying URL
        window.copyURL = function(url) {
            const fullURL = location.origin + url;
            navigator.clipboard.writeText(fullURL)
                .then(() => abp.notify.success('URL copied to clipboard!'))
                .catch(() => abp.notify.error('Failed to copy URL.'));
        };

        // Global function for deleting existing files
        window.deleteMOCFile = function(link) {
            var $item = $(link).closest('.file-item');
            var url = $item.data('url');
            abp.message.confirm(
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy();
                        $.ajax({
                            url: abp.appPath + 'App/ManagementOfChanges/DeleteFile',
                            type: 'POST',
                            data: { url: url },
                            success: function (result) {
                                if (result) {
                                    $item.remove();
                                }
                            },
                            complete: function () {
                                abp.ui.clearBusy();
                            }
                        });
                    }
                }
            );
        };

        this.save = function () {
            // Update file inputs before saving
            updateMOCInputFiles('#MOCFiles', mocAllFiles);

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

        // ============= MOC MULTISELECT FUNCTIONALITY =============
        
        function initializeMOCMultiselect() {
            // Initialize Select2 dropdowns for multiselect
            initializeMOCSelect2Dropdowns();
            
            // Initialize event handlers
            initializeMOCEventHandlers();
        }

        function initializeMOCSelect2Dropdowns() {
            // Initialize Select2 for department dropdown (multiselect)
            $('#mocDepartments').select2({
                placeholder: 'Select Departments',
                allowClear: true,
                width: '100%',
                dropdownParent: _modalManager.getModal()
            });
            
            // Initialize Select2 for process dropdown (multiselect)
            $('#mocProcesses').select2({
                placeholder: 'Select Processes',
                allowClear: true,
                width: '100%',
                dropdownParent: _modalManager.getModal()
            });

            // Update hidden ProcessIds field when mocProcesses changes
            $('#mocProcesses').on('change', function() {
                var selectedValues = $(this).val() || [];
                $('#ManagementOfChange_ProcessIds').val(selectedValues.join(','));
            });
        }

        function initializeMOCEventHandlers() {
            // Handle department changes
            $('#mocDepartments').on('change', function() {
                loadMOCProcessesForDepartments($(this).val());
            });
        }

        function loadMOCProcessesForDepartments(departmentIds) {
            if (!departmentIds || departmentIds.length === 0) {
                $('#mocProcesses').prop('disabled', true);
                $('#mocProcesses').empty().append('<option value="">Select Departments First</option>');
                $('#mocProcesses').trigger('change');
                return;
            }

            // Store currently selected process values to preserve them
            var currentSelectedProcesses = $('#mocProcesses').val() || [];

            // Show loading state
            $('#mocProcesses').prop('disabled', true);
            $('#mocProcesses').empty().append('<option value="">Loading processes...</option>');
            $('#mocProcesses').trigger('change');

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ManagementOfChanges/GetBIProcessesByOrganizationUnits',
                contentType: 'application/json',
                data: JSON.stringify({ DepartmentIds: departmentIds }),
                success: function (result) {
                    if (result.success) {
                        debugger;
                        populateMOCProcessDropdown(result.result.result, currentSelectedProcesses);
                    } else {
                        console.error('Error from server:', result.message);
                        $('#mocProcesses').empty().append('<option value="">Error loading processes</option>');
                        $('#mocProcesses').prop('disabled', true);
                        abp.notify.error('Error loading processes: ' + result.message);
                    }
                },
                error: function () {
                    console.error('Error loading processes for departments');
                    $('#mocProcesses').empty().append('<option value="">Error loading processes</option>');
                    $('#mocProcesses').prop('disabled', true);
                    abp.notify.error('Error loading processes for selected departments');
                }
            });
        }

        function populateMOCProcessDropdown(processes, previouslySelectedProcesses) {
            $('#mocProcesses').empty();
            $('#mocProcesses').prop('disabled', false);
            
            // Add default option
            $('#mocProcesses').append('<option value="">Select Processes</option>');
            
            // Group processes by department
            var groupedProcesses = {};
            var availableProcessIds = [];
            $.each(processes, function (index, process) {
                debugger;
                var deptName = process.organizationUnitDisplayName || 'Unknown Department';
                
                if (!groupedProcesses[deptName]) {
                    groupedProcesses[deptName] = [];
                }
                groupedProcesses[deptName].push(process);
                availableProcessIds.push(process.id.toString());
            });
            
            // Create optgroups
            $.each(groupedProcesses, function (deptName, deptProcesses) {
                debugger;
                var optgroup = $('<optgroup label="' + deptName + '"></optgroup>');
                
                $.each(deptProcesses, function (index, process) {
                    debugger;
                    optgroup.append('<option value="' + process.id + '">' + process.displayName + '</option>');
                });
                
                $('#mocProcesses').append(optgroup);
            });
            
            // Restore previously selected processes that are still available
            if (previouslySelectedProcesses && previouslySelectedProcesses.length > 0) {
                var processesToSelect = previouslySelectedProcesses.filter(function(processId) {
                    return availableProcessIds.includes(processId.toString());
                });
                
                if (processesToSelect.length > 0) {
                    $('#mocProcesses').val(processesToSelect);
                }
            }
            
            // Refresh Select2
            $('#mocProcesses').trigger('change');
        }

        // ============= NEW MOC ACCORDION DESIGN FUNCTIONALITY =============

        // QR Code Generation
        function generateQRCode() {
            var mocCode = $('#ManagementOfChange_AutoCode').val() || 'MOC-New';
            var mocId = $('#ManagementOfChange_Id').val();
            var qrContainer = document.getElementById('qrcode-container');

            if (!qrContainer) return;

            // Clear existing QR code
            qrContainer.innerHTML = '';

            // Generate QR code with MOC URL or code
            var qrUrl = window.location.origin + '/App/ManagementOfChanges/View/' + (mocId || 'new');

            if (typeof qrcode !== 'undefined') {
                var qr = qrcode(0, 'M');
                qr.addData(qrUrl);
                qr.make();
                qrContainer.innerHTML = qr.createImgTag(3, 4);
            }
        }

        // Function to load approved and current documents (moved to outer scope)
        function loadApprovedAndCurrentDocuments() {
            var documentDropdown = $("#ManagementOfChange_DocumentManagementId");
            var preSelectedDocumentId = $("#ManagementOfChange_RecordId").val();

            // Disable while loading
            documentDropdown.prop('disabled', true);

            $.ajax({
                url: abp.appPath + 'App/ManagementOfChanges/GetApprovedAndCurrentDocuments',
                type: 'GET',
                success: function(response) {
                    // Clear current options
                    documentDropdown.empty();
                    documentDropdown.append('<option value="">' + (app.localize('SelectDocument') || 'Select Document') + '</option>');

                    // Add approved documents
                    if (response.result && response.result.length > 0) {
                        $.each(response.result, function(index, item) {
                            documentDropdown.append(
                                $('<option></option>').val(item.id).text(item.displayName)
                            );
                        });
                    }

                    // Enable dropdown
                    documentDropdown.prop('disabled', false);

                    // Pre-select document if coming from DMS
                    if (preSelectedDocumentId && preSelectedDocumentId !== '') {
                        documentDropdown.val(preSelectedDocumentId).trigger('change');
                    }
                },
                error: function() {
                    documentDropdown.prop('disabled', false);
                    abp.notify.error('Error loading documents');
                }
            });
        }

        // TypeOfChange conditional field handling
        function initializeTypeOfChangeConditional() {
            $('#ManagementOfChange_TypeOfChangeId').on('change', function() {
                var selectedText = $(this).find('option:selected').text().toLowerCase();

                // Default: hide all conditional fields (Document, Vendor, Software, Personnel)
                var showDepartment = true;
                var showProcess = true;
                var showDocument = false;
                var showVendor = false;
                var showSoftware = false;
                var showPersonnel = false;

                // Apply rules based on TypeOfChange
                // Document Change → Only show Document dropdown
                if (selectedText.includes('document')) {
                    showDocument = true;
                    loadApprovedAndCurrentDocuments();
                }
                // Vendor/Supplier Change → Only show Vendor dropdown
                else if (selectedText.includes('vendor') || selectedText.includes('supplier')) {
                    showVendor = true;
                }
                // Software/IT Change → Only show Software dropdown
                else if (selectedText.includes('software') || selectedText.includes('it change')) {
                    showSoftware = true;
                }
                // Personnel Change → Only show Personnel dropdown
                else if (selectedText.includes('personnel')) {
                    showPersonnel = true;
                }

                // Apply visibility with animation
                if (showDepartment) {
                    $('#department-container').slideDown();
                } else {
                    $('#department-container').slideUp();
                    $('#ManagementOfChange_OrganizationUnitId').val('').trigger('change');
                }

                if (showProcess) {
                    $('#process-container').slideDown();
                } else {
                    $('#process-container').slideUp();
                    $('#mocProcesses').val(null).trigger('change');
                    $('#ManagementOfChange_ProcessIds').val('');
                }

                if (showDocument) {
                    $('#document-container').slideDown();
                } else {
                    $('#document-container').slideUp();
                    $('#ManagementOfChange_DocumentManagementId').val('').trigger('change');
                }

                if (showVendor) {
                    $('#vendor-container').slideDown();
                } else {
                    $('#vendor-container').slideUp();
                    $('#ManagementOfChange_VendorId').val('').trigger('change');
                }

                if (showSoftware) {
                    $('#software-container').slideDown();
                } else {
                    $('#software-container').slideUp();
                    $('#ManagementOfChange_SoftwareId').val('').trigger('change');
                }

                if (showPersonnel) {
                    $('#personnel-container').slideDown();
                } else {
                    $('#personnel-container').slideUp();
                    // Clear ejs-dropdowntree value
                    var personnelDropdown = ej.base.getComponent(document.getElementById('ManagementOfChange_PersonnelUserId'), 'dropdowntree');
                    if (personnelDropdown) {
                        personnelDropdown.value = null;
                        personnelDropdown.dataBind();
                    }
                }

                // Special case: If opened from DMS (moduleId == 6), always show document
                var moduleId = $('#ManagementOfChange_ModuleId').val();
                if (moduleId == "6") {
                    $('#document-container').slideDown();
                    loadApprovedAndCurrentDocuments();
                }
            });

            // Trigger change on page load to set initial state
            $('#ManagementOfChange_TypeOfChangeId').trigger('change');
        }

        // Duration toggle for temporary date
        function initializeDurationToggle() {
            $('#ManagementOfChange_ChangeDuration').on('change', function() {
                var value = $(this).val();
                if (value == '2') { // Temporary
                    $('#temporary-date-container').slideDown();
                } else {
                    $('#temporary-date-container').slideUp();
                    $('#ManagementOfChange_ImplementationDate').val('');
                }
            });
        }

        // Formal study toggle
        function initializeFormalStudyToggle() {
            $('input[name="IsFormalStudy"]').on('change', function() {
                if ($(this).val() == '1') {
                    $('#study-details').slideDown();
                } else {
                    $('#study-details').slideUp();
                    $('#ManagementOfChange_StudyDetails').val('');
                }
            });
        }

        // Training toggle
        function initializeTrainingToggle() {
            $('input[name="IsFormalTraining"]').on('change', function() {
                if ($(this).val() == '1') {
                    $('#training-items-container').slideDown();
                } else {
                    $('#training-items-container').slideUp();
                }
            });
        }

        // ============= IMPACT ITEMS MANAGEMENT =============
        var impactItemCounter = 0;
        var impactItems = [];

        function initializeImpactItems() {
            // Load existing impact items from JSON
            var existingJson = $('#ManagementOfChange_ImpactItemsJson').val();
            if (existingJson) {
                try {
                    impactItems = JSON.parse(existingJson);
                    impactItems.forEach(function(item, index) {
                        renderImpactItem(item, index);
                    });
                    updateImpactChart();
                } catch(e) {
                    console.error('Error parsing impact items:', e);
                }
            }

            // Note: Add impact button handler is defined earlier using $(document).on('click', '#add-impact', ...)
        }

        function renderImpactItem(item, index) {
            var displayText = item.categoryName;
            if (item.subCategoryName) {
                displayText += ' - ' + item.subCategoryName;
            }

            var html = '<div class="impact-item" data-index="' + index + '">';
            html += '<span class="impact-item-title">' + displayText + '</span>';
            html += '<button type="button" class="btn-remove-impact" data-index="' + index + '" title="Remove">';
            html += '<i class="fa fa-times"></i>';
            html += '</button>';
            html += '</div>';

            $('#impact-items-container').append(html);

            // Bind remove event
            $('.btn-remove-impact[data-index="' + index + '"]').on('click', function() {
                var idx = $(this).data('index');
                impactItems.splice(idx, 1);
                rebuildImpactItems();
            });
        }

        function rebuildImpactItems() {
            $('#impact-items-container').empty();
            impactItems.forEach(function(item, index) {
                renderImpactItem(item, index);
            });
            updateImpactItemsJson();
            updateImpactChart();
        }

        function updateImpactItemsJson() {
            $('#ManagementOfChange_ImpactItemsJson').val(JSON.stringify(impactItems));
        }

        // Rebuild impact item cards after removal (to fix indices)
        function rebuildImpactItemCards() {
            $('#impact-items-container').empty();
            impactItems.forEach(function(item, index) {
                var categoryText = item.categoryName || '';
                var subcatText = item.subCategoryName || '';
                var impactLevel = item.impactLevel || '0';
                var comments = item.comments || '';

                var newItem = `
                    <div class="impact-item-card" data-category="${item.categoryId}" data-subcategory="${item.subCategoryId}" data-index="${index}">
                        <div class="impact-item-header">
                            <h5 class="impact-item-title">${subcatText}</h5>
                            <button type="button" class="btn btn-outline-danger btn-sm btn-remove-impact">
                                <i class="fa fa-trash"></i> ${app.localize('Remove')}
                            </button>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label>${app.localize('Category')}</label>
                                    <select class="form-control impact-category" disabled>
                                        <option value="${item.categoryId}" selected>${categoryText}</option>
                                    </select>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label>${app.localize('SubCategory')}</label>
                                    <select class="form-control impact-subcategory" disabled>
                                        <option value="${item.subCategoryId}" selected>${subcatText}</option>
                                    </select>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label>${app.localize('ImpactLevel')}</label>
                                    <select class="form-control impact-level" data-index="${index}">
                                        <option value="0" ${impactLevel == '0' ? 'selected' : ''}>${app.localize('NoImpact')}</option>
                                        <option value="1" ${impactLevel == '1' ? 'selected' : ''}>${app.localize('Low')}</option>
                                        <option value="2" ${impactLevel == '2' ? 'selected' : ''}>${app.localize('Medium')}</option>
                                        <option value="3" ${impactLevel == '3' ? 'selected' : ''}>${app.localize('High')}</option>
                                    </select>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label>${app.localize('Comments')}</label>
                                    <input type="text" class="form-control impact-comments" data-index="${index}" value="${comments}" placeholder="${app.localize('EnterComments')}">
                                </div>
                            </div>
                        </div>
                    </div>
                `;

                $('#impact-items-container').append(newItem);
            });
        }

        // ============= COST ITEMS MANAGEMENT =============
        var costItemCounter = 0;
        var costItems = [];

        function initializeCostItems() {
            // Load existing cost items from JSON
            var existingJson = $('#ManagementOfChange_CostItemsJson').val();
            if (existingJson) {
                try {
                    costItems = JSON.parse(existingJson);
                    costItems.forEach(function(item, index) {
                        renderCostItem(item, index);
                    });
                    updateCostCharts();
                } catch(e) {
                    console.error('Error parsing cost items:', e);
                }
            }

            // Add cost button handler
            $('#add-cost').on('click', function() {
                costItemCounter++;
                var item = {
                    id: costItemCounter,
                    description: '',
                    estimatedCost: 0,
                    comments: ''
                };
                costItems.push(item);
                renderCostItem(item, costItems.length - 1);
                updateCostItemsJson();
            });
        }

        function renderCostItem(item, index) {
            var html = '<div class="cost-item" data-index="' + index + '">';
            html += '<div class="row">';
            html += '<div class="col-md-5">';
            html += '<label class="form-label">' + (app.localize('ItemDescription') || 'Item Description') + '</label>';
            html += '<input type="text" class="form-control cost-description" placeholder="' + (app.localize('DescribeTheCostItem') || 'Describe the cost item') + '" value="' + (item.description || '') + '" />';
            html += '</div>';
            html += '<div class="col-md-3">';
            html += '<label class="form-label">' + (app.localize('ApproxCost') || 'Approx. Cost') + '</label>';
            html += '<input type="number" class="form-control cost-estimated" placeholder="' + (app.localize('Amount') || 'Amount') + '" value="' + (item.estimatedCost || '') + '" min="0" step="0.01" />';
            html += '</div>';
            html += '<div class="col-md-4">';
            html += '<label class="form-label">' + (app.localize('Comments') || 'Comments') + '</label>';
            html += '<input type="text" class="form-control cost-comments" placeholder="' + (app.localize('AnyComments') || 'Any comments') + '" value="' + (item.comments || '') + '" />';
            html += '</div>';
            html += '</div>';
            html += '<button type="button" class="btn btn-outline-danger btn-sm btn-remove-cost mt-2" data-index="' + index + '">';
            html += '<i class="fa fa-trash"></i> ' + (app.localize('RemoveItem') || 'Remove Item');
            html += '</button>';
            html += '</div>';

            $('#cost-items-container').append(html);

            // Bind events
            var $item = $('.cost-item[data-index="' + index + '"]');

            $item.find('.cost-description').on('change', function() {
                costItems[index].description = $(this).val();
                updateCostItemsJson();
                updateCostCharts();
            });

            $item.find('.cost-estimated').on('change', function() {
                costItems[index].estimatedCost = parseFloat($(this).val()) || 0;
                updateCostItemsJson();
                updateCostCharts();
            });

            $item.find('.cost-comments').on('change', function() {
                costItems[index].comments = $(this).val();
                updateCostItemsJson();
            });

            $item.find('.btn-remove-cost').on('click', function() {
                var idx = $(this).data('index');
                costItems.splice(idx, 1);
                rebuildCostItems();
            });
        }

        function rebuildCostItems() {
            $('#cost-items-container').empty();
            costItems.forEach(function(item, index) {
                renderCostItem(item, index);
            });
            updateCostItemsJson();
            updateCostCharts();
        }

        function updateCostItemsJson() {
            $('#ManagementOfChange_CostItemsJson').val(JSON.stringify(costItems));
        }

        // ============= TRAINING ITEMS MANAGEMENT =============
        var trainingItemCounter = 0;
        var trainingItems = [];

        function initializeTrainingItems() {
            // Load existing training items from JSON
            var existingJson = $('#ManagementOfChange_TrainingItemsJson').val();
            if (existingJson) {
                try {
                    trainingItems = JSON.parse(existingJson);
                    trainingItems.forEach(function(item, index) {
                        renderTrainingItem(item, index);
                    });
                } catch(e) {
                    console.error('Error parsing training items:', e);
                }
            }

            // Add training button handler
            $('#add-training').on('click', function() {
                trainingItemCounter++;
                var item = {
                    id: trainingItemCounter,
                    description: '',
                    duration: '',
                    trainingType: 'Inhouse',
                    numberOfTrainees: '',
                    notes: ''
                };
                trainingItems.push(item);
                renderTrainingItem(item, trainingItems.length - 1);
                updateTrainingItemsJson();
            });
        }

        function renderTrainingItem(item, index) {
            var html = '<div class="training-item" data-index="' + index + '">';
            html += '<div class="row">';
            html += '<div class="col-md-5">';
            html += '<label class="form-label">' + (app.localize('TrainingDescription') || 'Training Description') + '</label>';
            html += '<input type="text" class="form-control training-description" placeholder="' + (app.localize('DescribeTheTraining') || 'Describe the training') + '" value="' + (item.description || '') + '" />';
            html += '</div>';
            html += '<div class="col-md-3">';
            html += '<label class="form-label">' + (app.localize('EstimatedDuration') || 'Estimated Duration') + '</label>';
            html += '<input type="text" class="form-control training-duration" placeholder="' + (app.localize('EgTwoHours') || 'e.g. 2 hours') + '" value="' + (item.duration || '') + '" />';
            html += '</div>';
            html += '<div class="col-md-4">';
            html += '<label class="form-label">' + (app.localize('TrainingType') || 'Training Type') + '</label>';
            html += '<select class="form-control training-type">';
            html += '<option value="Inhouse"' + (item.trainingType === 'Inhouse' ? ' selected' : '') + '>' + (app.localize('Inhouse') || 'Inhouse') + '</option>';
            html += '<option value="External"' + (item.trainingType === 'External' ? ' selected' : '') + '>' + (app.localize('External') || 'External') + '</option>';
            html += '<option value="OJT"' + (item.trainingType === 'OJT' ? ' selected' : '') + '>' + (app.localize('OJT') || 'OJT') + '</option>';
            html += '<option value="Online"' + (item.trainingType === 'Online' ? ' selected' : '') + '>' + (app.localize('Online') || 'Online') + '</option>';
            html += '<option value="Classroom"' + (item.trainingType === 'Classroom' ? ' selected' : '') + '>' + (app.localize('Classroom') || 'Classroom') + '</option>';
            html += '<option value="Workshop"' + (item.trainingType === 'Workshop' ? ' selected' : '') + '>' + (app.localize('Workshop') || 'Workshop') + '</option>';
            html += '</select>';
            html += '</div>';
            html += '</div>';
            html += '<div class="row mt-2">';
            html += '<div class="col-md-3">';
            html += '<label class="form-label">' + (app.localize('ApproxNumberOfTrainees') || 'Approx. Number of Trainees') + '</label>';
            html += '<input type="number" class="form-control training-trainees" placeholder="' + (app.localize('EgTwelve') || 'e.g. 12') + '" value="' + (item.numberOfTrainees || '') + '" min="1" />';
            html += '</div>';
            html += '<div class="col-md-9">';
            html += '<label class="form-label">' + (app.localize('AdditionalNotes') || 'Additional Notes') + '</label>';
            html += '<input type="text" class="form-control training-notes" placeholder="' + (app.localize('AnyAdditionalNotes') || 'Any additional notes') + '" value="' + (item.notes || '') + '" />';
            html += '</div>';
            html += '</div>';
            html += '<button type="button" class="btn btn-outline-danger btn-sm btn-remove-training mt-2" data-index="' + index + '">';
            html += '<i class="fa fa-trash"></i> ' + (app.localize('RemoveTraining') || 'Remove Training');
            html += '</button>';
            html += '</div>';

            $('#training-items-container').append(html);

            // Bind events
            var $item = $('.training-item[data-index="' + index + '"]');

            $item.find('.training-description').on('change', function() {
                trainingItems[index].description = $(this).val();
                updateTrainingItemsJson();
            });

            $item.find('.training-duration').on('change', function() {
                trainingItems[index].duration = $(this).val();
                updateTrainingItemsJson();
            });

            $item.find('.training-type').on('change', function() {
                trainingItems[index].trainingType = $(this).val();
                updateTrainingItemsJson();
            });

            $item.find('.training-trainees').on('change', function() {
                trainingItems[index].numberOfTrainees = $(this).val();
                updateTrainingItemsJson();
            });

            $item.find('.training-notes').on('change', function() {
                trainingItems[index].notes = $(this).val();
                updateTrainingItemsJson();
            });

            $item.find('.btn-remove-training').on('click', function() {
                var idx = $(this).data('index');
                trainingItems.splice(idx, 1);
                rebuildTrainingItems();
            });
        }

        function rebuildTrainingItems() {
            $('#training-items-container').empty();
            trainingItems.forEach(function(item, index) {
                renderTrainingItem(item, index);
            });
            updateTrainingItemsJson();
        }

        function updateTrainingItemsJson() {
            $('#ManagementOfChange_TrainingItemsJson').val(JSON.stringify(trainingItems));
        }

        // ============= CHARTS INITIALIZATION (ApexCharts) =============
        var impactChart = null;
        var costChart = null;
        var costPieChart = null;

        function initializeCharts() {
            // Initialize Impact Chart (Bar)
            var impactChartEl = document.getElementById('impactChart');
            if (impactChartEl) {
                var impactOptions = {
                    series: [{
                        name: app.localize('ImpactAreas') || 'Impact Areas',
                        data: []
                    }],
                    chart: {
                        type: 'bar',
                        height: 250,
                        toolbar: {
                            show: false
                        }
                    },
                    plotOptions: {
                        bar: {
                            borderRadius: 4,
                            horizontal: false,
                            columnWidth: '55%',
                        }
                    },
                    dataLabels: {
                        enabled: false
                    },
                    colors: ['#341F97', '#5D3FD3', '#9C88FF', '#C8B6FF'],
                    title: {
                        text: app.localize('ImpactByCategory') || 'Impact by Category',
                        align: 'center',
                        style: {
                            fontSize: '14px',
                            fontWeight: 600,
                            color: '#341F97'
                        }
                    },
                    xaxis: {
                        categories: [],
                        labels: {
                            style: {
                                fontSize: '11px'
                            }
                        }
                    },
                    yaxis: {
                        min: 0,
                        forceNiceScale: true,
                        labels: {
                            formatter: function(val) {
                                return Math.floor(val);
                            }
                        }
                    },
                    fill: {
                        opacity: 0.8
                    },
                    tooltip: {
                        y: {
                            formatter: function(val) {
                                return val + ' items';
                            }
                        }
                    }
                };

                impactChart = new ApexCharts(impactChartEl, impactOptions);
                impactChart.render();
            }

            // Initialize Cost Bar Chart
            var costChartEl = document.getElementById('costChart');
            if (costChartEl) {
                var costOptions = {
                    series: [
                        {
                            name: app.localize('Estimated') || 'Estimated',
                            data: []
                        },
                        {
                            name: app.localize('Actual') || 'Actual',
                            data: []
                        }
                    ],
                    chart: {
                        type: 'bar',
                        height: 250,
                        toolbar: {
                            show: false
                        }
                    },
                    plotOptions: {
                        bar: {
                            borderRadius: 4,
                            horizontal: false,
                            columnWidth: '55%',
                        }
                    },
                    dataLabels: {
                        enabled: false
                    },
                    colors: ['#341F97', '#198754'],
                    title: {
                        text: app.localize('CostComparison') || 'Cost Comparison',
                        align: 'center',
                        style: {
                            fontSize: '14px',
                            fontWeight: 600,
                            color: '#341F97'
                        }
                    },
                    xaxis: {
                        categories: [],
                        labels: {
                            style: {
                                fontSize: '11px'
                            }
                        }
                    },
                    yaxis: {
                        min: 0,
                        labels: {
                            formatter: function(val) {
                                return '$' + val.toLocaleString();
                            }
                        }
                    },
                    fill: {
                        opacity: 0.8
                    },
                    tooltip: {
                        y: {
                            formatter: function(val) {
                                return '$' + val.toLocaleString();
                            }
                        }
                    },
                    legend: {
                        position: 'top'
                    }
                };

                costChart = new ApexCharts(costChartEl, costOptions);
                costChart.render();
            }

            // Initialize Cost Pie Chart (Donut)
            var costPieChartEl = document.getElementById('costPieChart');
            if (costPieChartEl) {
                var costPieOptions = {
                    series: [0, 0],
                    chart: {
                        type: 'donut',
                        height: 250
                    },
                    labels: [app.localize('Estimated') || 'Estimated', app.localize('Actual') || 'Actual'],
                    colors: ['#341F97', '#198754'],
                    title: {
                        text: app.localize('CostDistribution') || 'Cost Distribution',
                        align: 'center',
                        style: {
                            fontSize: '14px',
                            fontWeight: 600,
                            color: '#341F97'
                        }
                    },
                    plotOptions: {
                        pie: {
                            donut: {
                                size: '65%',
                                labels: {
                                    show: true,
                                    total: {
                                        show: true,
                                        label: app.localize('Total') || 'Total',
                                        formatter: function(w) {
                                            return '$' + w.globals.seriesTotals.reduce((a, b) => a + b, 0).toLocaleString();
                                        }
                                    }
                                }
                            }
                        }
                    },
                    dataLabels: {
                        enabled: true,
                        formatter: function(val) {
                            return val.toFixed(1) + '%';
                        }
                    },
                    legend: {
                        position: 'bottom'
                    },
                    tooltip: {
                        y: {
                            formatter: function(val) {
                                return '$' + val.toLocaleString();
                            }
                        }
                    }
                };

                costPieChart = new ApexCharts(costPieChartEl, costPieOptions);
                costPieChart.render();
            }
        }

        function updateImpactChart() {
            if (!impactChart) return;

            // Group impact items by category
            var categoryCount = {};
            impactItems.forEach(function(item) {
                if (item.categoryName) {
                    categoryCount[item.categoryName] = (categoryCount[item.categoryName] || 0) + 1;
                }
            });

            var categories = Object.keys(categoryCount);
            var data = Object.values(categoryCount);

            impactChart.updateOptions({
                xaxis: {
                    categories: categories
                }
            });
            impactChart.updateSeries([{
                name: app.localize('ImpactAreas') || 'Impact Areas',
                data: data
            }]);
        }

        function updateCostCharts() {
            var categories = [];
            var estimatedData = [];
            var actualData = [];
            var totalEstimated = 0;
            var totalActual = 0;

            costItems.forEach(function(item, index) {
                categories.push(item.description || ('Item ' + (index + 1)));
                estimatedData.push(item.estimatedCost || 0);
                actualData.push(item.actualCost || 0);
                totalEstimated += (item.estimatedCost || 0);
                totalActual += (item.actualCost || 0);
            });

            // Update bar chart
            if (costChart) {
                costChart.updateOptions({
                    xaxis: {
                        categories: categories
                    }
                });
                costChart.updateSeries([
                    {
                        name: app.localize('Estimated') || 'Estimated',
                        data: estimatedData
                    },
                    {
                        name: app.localize('Actual') || 'Actual',
                        data: actualData
                    }
                ]);
            }

            // Update pie chart
            if (costPieChart) {
                costPieChart.updateSeries([totalEstimated, totalActual]);
            }
        }

        // ============= SEND FOR APPROVAL INTEGRATION =============
        var _sendForApprovalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/SendForApprovalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_SendForApprovalModal.js',
            modalClass: 'SendMOCForApprovalModal'
        });

        function initializeSendForApproval() {
            $('#btnSendForApproval').on('click', function() {
                var mocId = $('#ManagementOfChange_Id').val();

                if (!mocId || mocId === '0') {
                    abp.message.warn(app.localize('PleaseSaveTheMOCFirst') || 'Please save the MOC first before sending for approval.');
                    return;
                }

                _sendForApprovalModal.open({ id: mocId });
            });

            // Refresh when approval is sent
            abp.event.on('app.moc.approvalSent', function() {
                abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');
            });
        }

        // ============= MOC SUB CATEGORY CASCADING =============
        function initializeMOCCategoryCascading() {
            $('#ManagementOfChange_MOCCategoryId').on('change', function() {
                var categoryId = $(this).val();

                if (!categoryId) {
                    $('#ManagementOfChange_MOCSubCategoryId').empty().append('<option value="">' + (app.localize('SelectSubCategory') || 'Select Sub-Category') + '</option>');
                    return;
                }

                // Load sub-categories
                _managementOfChangesService.getMOCSubCategoryByMOCCategoryId(parseInt(categoryId))
                    .done(function(result) {
                        var $select = $('#ManagementOfChange_MOCSubCategoryId');
                        $select.empty().append('<option value="">' + (app.localize('SelectSubCategory') || 'Select Sub-Category') + '</option>');

                        result.forEach(function(item) {
                            $select.append('<option value="' + item.id + '">' + item.displayName + '</option>');
                        });
                    });
            });
        }

        // ============= DOCUMENTS VAULT FUNCTIONALITY =============
        var documentsLoaded = false;

        function initializeDocumentsTab() {
            // Load documents when tab is shown
            $('a[data-toggle="tab"]').on('shown.bs.tab', function(e) {
                if ($(e.target).attr('href') === '#documents' && !documentsLoaded) {
                    loadMOCDocuments();
                }
            });
        }

        function loadMOCDocuments() {
            var mocId = $('#ManagementOfChange_Id').val();
            if (!mocId || mocId === '0') {
                $('#moc-documents-container').html('<div class="text-center py-5"><i class="fas fa-folder-open fa-3x text-muted mb-3"></i><h6 class="text-muted">' + (app.localize('NoDocumentsFound') || 'No documents found') + '</h6><p class="text-muted">' + (app.localize('SaveMOCFirstToUploadDocuments') || 'Save MOC first to upload documents') + '</p></div>');
                return;
            }

            $.ajax({
                url: abp.appPath + 'App/ManagementOfChanges/GetMOCDocuments',
                data: { mocId: mocId },
                type: 'GET',
                success: function(result) {
                    $('#moc-documents-container').html(result);
                    documentsLoaded = true;
                    initializeDocumentViewToggle();
                    initializeDocumentUpload();
                    initializeDocumentDelete();
                },
                error: function() {
                    $('#moc-documents-container').html('<div class="alert alert-danger">' + (app.localize('ErrorLoadingDocuments') || 'Error loading documents') + '</div>');
                }
            });
        }

        function initializeDocumentViewToggle() {
            $('#mocGridView').on('click', function() {
                $(this).addClass('active').siblings().removeClass('active');
                $('#mocDocumentsContainer').removeClass('moc-documents-list').addClass('moc-documents-grid');
            });

            $('#mocListView').on('click', function() {
                $(this).addClass('active').siblings().removeClass('active');
                $('#mocDocumentsContainer').removeClass('moc-documents-grid').addClass('moc-documents-list');
            });
        }

        function initializeDocumentUpload() {
            $('#mocFileUpload').on('change', function() {
                var files = this.files;
                if (files.length === 0) return;

                var mocId = $('#ManagementOfChange_Id').val();
                if (!mocId || mocId === '0') {
                    abp.message.warn(app.localize('PleaseSaveTheMOCFirst') || 'Please save the MOC first before uploading documents.');
                    return;
                }

                var formData = new FormData();
                for (var i = 0; i < files.length; i++) {
                    formData.append('files', files[i]);
                }
                formData.append('mocId', mocId);

                abp.ui.setBusy('#moc-documents-container');

                $.ajax({
                    url: abp.appPath + 'App/ManagementOfChanges/UploadMOCDocuments',
                    type: 'POST',
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function(result) {
                        abp.ui.clearBusy('#moc-documents-container');
                        abp.notify.success(app.localize('FilesUploadedSuccessfully') || 'Files uploaded successfully');
                        documentsLoaded = false;
                        loadMOCDocuments();
                    },
                    error: function() {
                        abp.ui.clearBusy('#moc-documents-container');
                        abp.notify.error(app.localize('ErrorUploadingFiles') || 'Error uploading files');
                    }
                });

                // Clear the file input
                $(this).val('');
            });
        }

        function initializeDocumentDelete() {
            $(document).on('click', '.delMocFile', function(e) {
                e.preventDefault();
                var $this = $(this);
                var url = $this.data('url');
                var fileId = $this.data('id');

                abp.message.confirm(
                    app.localize('AreYouSureYouWantToDeleteThisFile') || 'Are you sure you want to delete this file?',
                    app.localize('Delete'),
                    function(isConfirmed) {
                        if (isConfirmed) {
                            abp.ui.setBusy('#moc-documents-container');

                            $.ajax({
                                url: abp.appPath + 'App/ManagementOfChanges/DeleteMOCDocument',
                                type: 'POST',
                                data: { fileUrl: url },
                                success: function(result) {
                                    abp.ui.clearBusy('#moc-documents-container');
                                    abp.notify.success(app.localize('FileDeletedSuccessfully') || 'File deleted successfully');
                                    documentsLoaded = false;
                                    loadMOCDocuments();
                                },
                                error: function() {
                                    abp.ui.clearBusy('#moc-documents-container');
                                    abp.notify.error(app.localize('ErrorDeletingFile') || 'Error deleting file');
                                }
                            });
                        }
                    }
                );
            });
        }


        // ============= INITIALIZE ALL NEW FUNCTIONALITY =============
        function initializeNewMOCFunctionality() {
            // Generate QR code
            generateQRCode();

            // Initialize conditional field handlers
            initializeTypeOfChangeConditional();
            initializeDurationToggle();
            initializeFormalStudyToggle();
            initializeTrainingToggle();

            // Initialize dynamic items
            initializeImpactItems();
            initializeCostItems();
            initializeTrainingItems();

            // Initialize charts
            initializeCharts();

            // Initialize Send for Approval
            initializeSendForApproval();

            // Initialize MOC category cascading
            initializeMOCCategoryCascading();

            // Initialize Documents tab
            initializeDocumentsTab();
        }

        // Call initialization when modal is ready
        // This will be called from the init function
        setTimeout(function() {
            initializeNewMOCFunctionality();
        }, 100);


    };
})(jQuery);