(function ($) {
    app.modals.SendToInternalModal = function () {

        var _inspectionsService = abp.services.app.inspections;
        var _modalManager;
        var _$form = null;
        var _dropDownTreeObj = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            _$form = _modalManager.getModal().find('form[id=SendToInternalForm]');
            _$form.validate();

            // Initialize Syncfusion EJS DropDownTree for user selection
            initializeDropDownTree();

            // Initialize date picker
            _modalManager.getModal().find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
                minDate: moment().startOf('day')
            });

            // Handle modal shown event for focusin fix
            var modalId = _modalManager.getModalId();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
        };

        function initializeDropDownTree() {
            var element = document.getElementById('AssignedUsers');
            if (!element) {
                console.error('AssignedUsers element not found');
                return;
            }

            // Check if data is available
            if (typeof sendToInternalEmployeeData === 'undefined' || !sendToInternalEmployeeData) {
                console.error('Employee data not loaded');
                return;
            }

            console.log('Initializing DropDownTree with', sendToInternalEmployeeData.length, 'employees');

            _dropDownTreeObj = new ej.dropdowns.DropDownTree({
                showCheckBox: true,
                width: '100%',
                popupHeight: '350px',
                allowFiltering: true,
                filterBarPlaceholder: app.localize('SearchUser'),
                cssClass: 'ddt-template',
                placeholder: app.localize('SelectUsers'),
                headerTemplate: '<div class="head">' + app.localize('EmployeeList') + '</div>',
                itemTemplate: '${conditionalTemplateInternal(data)}',
                valueTemplate: '${valueTemplateInternal(data)}',
                mode: 'Box',
                showSelectAll: true,
                selectAllText: app.localize('SelectAll'),
                unSelectAllText: app.localize('UnSelectAll'),
                fields: {
                    dataSource: sendToInternalEmployeeData,
                    value: 'id',
                    parentValue: 'parentId',
                    text: 'fullname',
                    hasChildren: 'hasTeam',
                    expanded: 'expanded',
                    selectable: 'selectable'
                }
            });

            _dropDownTreeObj.appendTo(element);
        }

        this.save = function () {
            if (!_$form.valid()) {
                return;
            }

            // Get selected users from DropDownTree
            var selectedValues = _dropDownTreeObj ? _dropDownTreeObj.value : [];
            if (!selectedValues || selectedValues.length === 0) {
                abp.message.warn(app.localize('PleaseSelectAtLeastOneUser'));
                return;
            }

            // Collect user IDs and names
            var assignedUserIds = [];
            var assignedUserNames = [];

            if (_dropDownTreeObj) {
                var selectedData = _dropDownTreeObj.getAllCheckedNodes();
                selectedData.forEach(function (nodeId) {
                    // Find the employee in the data
                    var employee = findEmployeeById(sendToInternalEmployeeData, nodeId);
                    if (employee && employee.userId) {
                        assignedUserIds.push(employee.userId);
                        assignedUserNames.push(employee.fullname);
                    }
                });
            }

            if (assignedUserIds.length === 0) {
                abp.message.warn(app.localize('PleaseSelectAtLeastOneUser'));
                return;
            }

            var dueDateVal = $('#DueDate').val();
            var dueDate = null;
            if (dueDateVal) {
                dueDate = moment(dueDateVal, 'L').format('YYYY-MM-DD');
            }

            var input = {
                inspectionId: parseInt($('#SendInternal_InspectionId').val()) || window._inspectionId || 0,
                ncId: $('#SendInternal_NcId').val(),
                assignedUserIds: assignedUserIds,
                assignedUserNames: assignedUserNames,
                message: $('#Message').val(),
                dueDate: dueDate,
                requiresRootCause: $('#RequiresRootCause').is(':checked')
            };

            _modalManager.setBusy(true);

            _inspectionsService.sendToInternal(input).done(function () {
                abp.notify.success(app.localize('SuccessfullySent'));
                _modalManager.close();
                abp.event.trigger('app.sendToInternalSaved', {
                    inspectionId: input.inspectionId
                });
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };

        // Helper function to find employee by ID in hierarchical data
        function findEmployeeById(employees, id) {
            for (var i = 0; i < employees.length; i++) {
                if (employees[i].id === id) {
                    return employees[i];
                }
            }
            return null;
        }
    };
})(jQuery);
