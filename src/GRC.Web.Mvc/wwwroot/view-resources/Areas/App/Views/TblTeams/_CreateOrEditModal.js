ï»¿(function ($) {
    app.modals.CreateOrEditTblTeamModal = function () {

        var _tblTeamsService = abp.services.app.tblTeams;

        var _modalManager;
        var _$tblTeamInformationForm = null;
        var _transferComponent = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            // Initialize Transfer Component
            this.initializeTransfer(modal);
            //// Dual Listbox
            //var listBoxes = modal.find(".dual-listbox");
            //listBoxes.each(function () {
            //    var $this = $(this);
            //    // get titles
            //    var availableTitle = ($this.attr("data-available-title") != null) ? $this.attr("data-available-title") : "Available options";
            //    var selectedTitle = ($this.attr("data-selected-title") != null) ? $this.attr("data-selected-title") : "Selected options";

            //    // get button labels
            //    var addLabel = ($this.attr("data-add") != null) ? $this.attr("data-add") : "Add";
            //    var removeLabel = ($this.attr("data-remove") != null) ? $this.attr("data-remove") : "Remove";
            //    var addAllLabel = ($this.attr("data-add-all") != null) ? $this.attr("data-add-all") : "Add All";
            //    var removeAllLabel = ($this.attr("data-remove-all") != null) ? $this.attr("data-remove-all") : "Remove All";

            //    // get options
            //    //var options = [];
            //    //$this.children("option").each(function () {
            //    //    var value = $(this).val();
            //    //    var label = $(this).text();
            //    //    options.push({
            //    //        text: label,
            //    //        value: value
            //    //    });
            //    //});

            //    // get search option
            //    var search = "false"; //($this.attr("data-search") != null) ? $this.attr("data-search") : "";

            //    // init dual listbox
            //    var dualListBox = new DualListbox($this.get(0), {
            //        addEvent: function (value) {
            //            console.log(value);
            //        },
            //        removeEvent: function (value) {
            //            console.log(value);
            //        },
            //        availableTitle: availableTitle,
            //        selectedTitle: selectedTitle,
            //        addButtonText: addLabel,
            //        removeButtonText: removeLabel,
            //        addAllButtonText: addAllLabel,
            //        removeAllButtonText: removeAllLabel,
            //        //  options: options,
            //    });
            //    debugger;
            //    if (search == "false") {
            //        dualListBox.search.classList.add("dual-listbox__search--hidden");
            //    }


            //});

            _$tblTeamInformationForm = _modalManager.getModal().find('form[name=TblTeamInformationsForm]');
            _$tblTeamInformationForm.validate();
        };

        this.initializeTransfer = function (modal) {
            // Get data from global variables set in the view
            debugger
            if (typeof managerData === 'undefined' || typeof selectedMembers === 'undefined') {
                return;
            }
            ;
            // 2-Level Filtering System for Transfer Component

            // STEP 1: Get only TOP-LEVEL DEPARTMENTS (parentId == null)
            var topLevelDepartments = managerData.filter(function(item) {
                return item.parentId == null && !item.selectable;
            });

            // STEP 2: Function to check if an employee belongs to a valid top-level department
            function belongsToTopLevelDepartment(employee) {
                var currentDeptId = employee.parentId;

                // Trace up the hierarchy to find the root department
                while (currentDeptId != null) {
                    // Check if this is a top-level department
                    var isTopLevel = topLevelDepartments.some(function(dept) {
                        return dept.id == currentDeptId;
                    });

                    if (isTopLevel) {
                        return currentDeptId; // Return the top-level department ID
                    }

                    // Move up one level
                    var parentDept = managerData.find(function(item) {
                        return item.id == currentDeptId;
                    });

                    currentDeptId = parentDept ? parentDept.parentId : null;
                }

                return null; // No valid top-level parent found
            }

            // STEP 3: Filter employees - only those with valid top-level department hierarchy
            var validEmployees = managerData.filter(function(item) {
                return item.selectable && item.parentId != null && belongsToTopLevelDepartment(item);
            });

            // STEP 4: Group valid employees under their top-level departments
            var departmentGroups = {};

            validEmployees.forEach(function(employee) {
                var topDeptId = belongsToTopLevelDepartment(employee);
                var topDepartment = topLevelDepartments.find(function(dept) {
                    return dept.id == topDeptId;
                });

                var deptName = topDepartment ? topDepartment.fullname : 'No Department';

                if (!departmentGroups[deptName]) {
                    departmentGroups[deptName] = [];
                }
                debugger;
                // Check if user is selected (for edit mode)
                var isSelected = false;
                if (typeof isEditMode !== 'undefined' && isEditMode && selectedMembers && selectedMembers.length > 0) {
                    isSelected = selectedMembers.includes(parseInt(employee.userId));
                }

                departmentGroups[deptName].push({
                    item: '<img src="/Profile/GetProfilePictureByUser?userId=' + employee.userId + '" class="profile-image-sm rounded-circle me-2" style="width: 24px; height: 24px; margin-right: 8px;" onerror="this.style.display=\'none\'">' + employee.fullname,
                    value: employee.userId,
                    selected: isSelected
                });
            });

            // Prepare data for transfer component - both grouped and non-grouped
            var groupDataArray = [];
            var simpleDataArray = [];

            // Create grouped data structure
            Object.keys(departmentGroups).forEach(function(deptName) {
                groupDataArray.push({
                    groupName: deptName,
                    groupData: departmentGroups[deptName]
                });

                // Also add items to simple data array (non-grouped)
                departmentGroups[deptName].forEach(function(employee) {
                    simpleDataArray.push({
                        item: employee.item,
                        value: employee.value,
                        selected: employee.selected
                    });
                });
            });

            // Debug: Log both data structures
            console.log("Group Data Array:", groupDataArray);
            console.log("Simple Data Array:", simpleDataArray);
            console.log("Department Groups:", departmentGroups);

            // Initialize Transfer with complete settings
            var transferSettings = {
                // Data item property names
                itemName: "item",
                valueName: "value",

                // Group data property names
                groupItemName: "groupName",
                groupArrayName: "groupData",

                // UI Text
                tabNameText: "Available Employees",
                rightTabNameText: "Selected Team Members",
                searchPlaceholderText: "Search employees...",

                // Data sources
                dataArray: simpleDataArray, // For simple non-grouped data
                groupDataArray: groupDataArray, // For grouped data
                  // Callback function
                   callable: function (selectedItems) {
                    // Update hidden field with selected member IDs
                    var selectedIds = selectedItems.map(function (item) { return item.value; });
                    modal.find('#selected-members').val(selectedIds.join(','));
                }

                // Removed callback function to avoid performance issues on every checkbox click
            };

            _transferComponent = modal.find("#employee-transfer").transfer(transferSettings);

            // Set initial selected members value for form submission
            if (typeof isEditMode !== 'undefined' && isEditMode && selectedMembers && selectedMembers.length > 0) {
                modal.find('#selected-members').val(selectedMembers.join(','));
            }
        };

        abp.event.on('app.UpdateTeamddl', function (id) {
            debugger;
            UpdateTeamddl();
        });
        //abp.event.on('app.GetTeamPic', function (id) {
        //    debugger;
        //    GetTeamPic();
        //});

        function UpdateTeamddl() {
            debugger;

            $.ajax({
                url: abp.appPath + "App/TblTeams/GetTeam",
                type: 'POST',
                datatype: 'json',
               // data: { id: id },
                success: function (data) {
                    if (data.result.length > 0) {
                        $('#teamId').html('');
                        var options = '';
                        options += '<option value="Select">Select</option>';
                        for (var i = 0; i < data.result.length; i++) {
                            options += '<option value="' + data.result[i].id + '">' + data.result[i].teamName + '</option>';
                        }
                        $('#teamId').append(options);
                    }  
                                     
                }

            });


        }

        this.save = function () {
            if (!_$tblTeamInformationForm.valid()) {
                return;
            }

            // Get selected members directly from transfer component
            var MemberedTeam = [];
            debugger;
            var selectedMembersValue = _modalManager.getModal().find('#selected-members').val();
            if (selectedMembersValue) {
                MemberedTeam = selectedMembersValue.split(',').map(function (id) { return parseInt(id); });
            }

            var tblTeam = _$tblTeamInformationForm.serializeFormToObject();

            // Get ManagerId from dropdown tree (similar to Users module)
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('managerId'), 'dropdowntree');
            if (dropDownTreeInstance && dropDownTreeInstance.value != null) {
                var selectedItem = managerData.find(item => item.id == dropDownTreeInstance.value[0]);
                if (selectedItem && selectedItem.userId) {
                    tblTeam.managerId = selectedItem.userId;
                }
            }

            tblTeam.MemberedTeam = MemberedTeam;

			 _modalManager.setBusy(true);
			 _tblTeamsService.createOrEdit(
				tblTeam
			 ).done(function (data) {
                 abp.notify.info(app.localize('SavedSuccessfully'));
                 $("#TeamIdsave").val(data)
               _modalManager.close();
                 abp.event.trigger('app.UpdateTeamddl');
               //  abp.event.trigger('app.GetTeamPic');

			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);