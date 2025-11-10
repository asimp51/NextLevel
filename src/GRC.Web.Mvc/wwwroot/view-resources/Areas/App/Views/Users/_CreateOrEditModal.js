ï»¿
(function ($) {
    app.modals.CreateOrEditUserModal = function () {

        var _userService = abp.services.app.user;

        var _modalManager;
        var _$userInformationForm = null;
        var _passwordComplexityHelper = new app.PasswordComplexityHelper();
        var _organizationTree;
      //  $('.sigPad').signaturePad({ displayOnly: true }).regenerate(sig)
        function _findAssignedRoleNames() {
            var assignedRoleNames = [];

            _modalManager.getModal()
                .find('.demo input[type=checkbox]')
                .each(function () {
                    if ($(this).is(':checked') && !$(this).is(':disabled')) {
                        assignedRoleNames.push($(this).attr('name'));
                    }
                });

            return assignedRoleNames;
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();
            modalId = _modalManager.getModalId();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
            modal.find(".select2-employee").select2({
               
                dropdownParent: $('#' + modalId)

            });
            _organizationTree = new OrganizationTree();
            _organizationTree.init(_modalManager.getModal().find('.organization-tree'), {
                cascadeSelectEnabled: false
            });

            _$userInformationForm = _modalManager.getModal().find('form[name=UserInformationsForm]');
            _$userInformationForm.validate();

            var passwordInputs = _modalManager.getModal().find('input[name=Password],input[name=PasswordRepeat]');
            var passwordInputGroups = passwordInputs.closest('.form-group');

            _passwordComplexityHelper.setPasswordComplexityRules(passwordInputs, window.passwordComplexitySetting);


           
            $('#EditUser_SetRandomPassword').change(function () {
                if ($(this).is(':checked')) {
                    passwordInputGroups.slideUp('fast');
                    if (!_modalManager.getArgs().id) {
                        passwordInputs.removeAttr('required');
                    }
                } else {
                    passwordInputGroups.slideDown('fast');
                    if (!_modalManager.getArgs().id) {
                        passwordInputs.attr('required', 'required');
                    }
                }
            });
            $('#Name,#Surname').focusout(function () {
                $('#Sign').val($('#Name').val()+ " "+ $('#Surname').val())
            });
            _modalManager.getModal()
                .find('.user-role-checkbox-list input[type=checkbox]')
                .change(function () {
                    $('#assigned-role-count').text(_findAssignedRoleNames().length);
                });

            _modalManager.getModal().find('[data-toggle=tooltip]').tooltip();
            
        };
        var selectedUserId;
        //$('#managerId').on('change', function (e) {
        //    debugger;
        //    var selectedItem = e.itemData;
        //     selectedUserId = selectedItem.userid;
        //    console.log('Selected User ID:', selectedUserId);
        //});  
        this.save = function () {
            if (!_$userInformationForm.valid()) {
                return;
            }

            var assignedRoleNames = _findAssignedRoleNames();
            debugger;
            if ($('.sigPad').signaturePad().getSignatureString().length <=20) {
                $("#Signature").val($('#Sign').val())
            }
            else {
                $("#Signature").val($('.sigPad').signaturePad().getSignatureString());

            }
            debugger;
            var user = _$userInformationForm.serializeFormToObject();

            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('managerId'), 'dropdowntree');  
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                user.managerId = selectedItem[1];
            }
            var element = document.getElementById('assigned');
            if (element) {
                var dropDownTreeInstance1 = ej.base.getComponent(document.getElementById('assigned'), 'dropdowntree');
                if (dropDownTreeInstance1.value != null) {
                    var selectedIds = dropDownTreeInstance1.value;
                    var transformedValues = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : null;
                    }).filter(function (val) {
                        return val !== null;
                    }).join(',');


                    //todolist.assignedTo = $("#assignedTo").val()
                    user.ManagerIds = transformedValues
                }
            }
            user.organizationUnitId = $("#organizationUnitId").val();
            //var dropdownTreeInstance = $('#managerId')[0].ej2_instances[0]; // Get instance using ej2_instances  
            //var selectedItems = dropdownTreeInstance.value;  

            //var selectedUserIds = selectedItems.map(function (itemId) {
            //    var item = data.find(x => x.Id === itemId);
            //    return item ? item.UserId : null;
            //}).filter(x => x !== null);  

            
            if (user.SetRandomPassword) {
                user.Password = null;
            }

            _modalManager.setBusy(true);
            _userService.createOrUpdateUser({
                user: user,
                assignedRoleNames: assignedRoleNames,
                sendActivationEmail: user.SendActivationEmail,
                SetRandomPassword: user.SetRandomPassword,
                organizationUnits: _organizationTree.getSelectedOrganizations()
            }).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditUserModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);
