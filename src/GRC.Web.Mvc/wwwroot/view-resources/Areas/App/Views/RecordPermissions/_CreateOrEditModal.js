(function ($) {
    app.modals.CreateOrEditRecordPermissionModal = function () {

        var _recordPermissionsService = abp.services.app.recordPermissions;

        var _modalManager;
        var _$recordPermissionInformationForm = null;

		        var _RecordPermissionuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RecordPermissions/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RecordPermissions/_RecordPermissionUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		
        var modalId;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modalId = _modalManager.getModalId();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$recordPermissionInformationForm = _modalManager.getModal().find('form[name=RecordPermissionInformationsForm]');
            _$recordPermissionInformationForm.validate();

            $('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
                isFirstItemUndeletable: true,

                show: function () {

                    $(this).slideDown();
                    $(this).find(".appId").attr("id", "")

                    modal.find('.select-employee').each(function (index) {
                        debugger;
                        $(this).removeAttr('id');
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }
                    });

                },

                hide: function (deleteElement) {
                    if (confirm('Are you sure you want to delete this element?')) {
                        $(this).slideUp(deleteElement);
                    }
                },
                //  isFirstItemUndeletable: true

                ready: function (setIndexes) {
                    modal.find('.select-employee').each(function (index) {
                        $(this).removeAttr('id');
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }

                    });
                }

            });

            
        };

        function formatState(item) {
            if (typeof item.children != 'undefined') {

                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function (e) {
                    debugger
                    // Select all optgroup child if there aren't, else deselect all
                    $('#viewUsers').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#viewUsers').change();
                    $('#viewUsers').select2('close');
                });

                // Hover events to properly manage display 
                el.mouseover(function () {
                    $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
                });
                el.hover(function () {
                    el.addClass('my_select2_optgroup_hovered');
                }, function () {
                    el.removeClass('my_select2_optgroup_hovered');
                });
                return el;
            }
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }

        function formatState1(item) {
            if (typeof item.children != 'undefined') {

                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function (e) {
                    debugger
                    // Select all optgroup child if there aren't, else deselect all
                    $('#editUsers').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#editUsers').change();
                    $('#editUsers').select2('close');
                });

                // Hover events to properly manage display 
                el.mouseover(function () {
                    $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
                });
                el.hover(function () {
                    el.addClass('my_select2_optgroup_hovered');
                }, function () {
                    el.removeClass('my_select2_optgroup_hovered');
                });
                return el;
            }
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }

        function formatState2(item) {
            if (typeof item.children != 'undefined') {

                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function (e) {
                    debugger
                    // Select all optgroup child if there aren't, else deselect all
                    $('#deleteUsers').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#deleteUsers').change();
                    $('#deleteUsers').select2('close');
                });

                // Hover events to properly manage display 
                el.mouseover(function () {
                    $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
                });
                el.hover(function () {
                    el.addClass('my_select2_optgroup_hovered');
                }, function () {
                    el.removeClass('my_select2_optgroup_hovered');
                });
                return el;
            }
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }


        function formatState3(item) {
            if (typeof item.children != 'undefined') {

                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function (e) {
                    debugger
                    // Select all optgroup child if there aren't, else deselect all
                    $('#fillUsers').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#fillUsers').change();
                    $('#fillUsers').select2('close');
                });

                // Hover events to properly manage display 
                el.mouseover(function () {
                    $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
                });
                el.hover(function () {
                    el.addClass('my_select2_optgroup_hovered');
                }, function () {
                    el.removeClass('my_select2_optgroup_hovered');
                });
                return el;
            }
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }

        $("#viewUsers").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        $("#editUsers").select2({
            templateResult: formatState1,
            templateSelection: formatState1

        });
        $("#deleteUsers").select2({
            templateResult: formatState2,
            templateSelection: formatState2

        });
        $("#fillUsers").select2({
            templateResult: formatState3,
            templateSelection: formatState3

        });
        //$(".select-employee2").select2({
        //    templateResult: formatState,
        //    templateSelection: formatState,
        //    placeholder: "Notified Users"

        //});


		          $('#OpenUserLookupTableButton').click(function () {

            var recordPermission = _$recordPermissionInformationForm.serializeFormToObject();

            _RecordPermissionuserLookupTableModal.open({ id: recordPermission.userId, displayName: recordPermission.userName }, function (data) {
                _$recordPermissionInformationForm.find('input[name=userName]').val(data.displayName); 
                _$recordPermissionInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$recordPermissionInformationForm.find('input[name=userName]').val(''); 
                _$recordPermissionInformationForm.find('input[name=userId]').val(''); 
        });
		

//        var select_button_text = $('#SelectQButton option:selected')
//            .toArray().map(item => item.text);
//        Output: ["text1", "text2"]

//        var select_button_text = $('#SelectQButton option:selected')
//            .toArray().map(item => item.value);
//        Output: ["value1", "value2"]

//If you use.join()

//        var select_button_text = $('#SelectQButton option:selected')
//            .toArray().map(item => item.text).join();
//        Output: text1, text2, text3
        this.save = function () {
            if (!_$recordPermissionInformationForm.valid()) {
                return;
            }
            if ($('#RecordPermission_UserId').prop('required') && $('#RecordPermission_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var recordPermission = _$recordPermissionInformationForm.serializeFormToObject();
            //var Permissions = [];
            //$.each($("input[name='Permissions']:checked"), function () {
            //    Permissions.push($(this).attr('id'));
            //});
            //recordPermission.Permissions = Permissions
            //recordPermission.ViewUsers = $('#viewUsers option:selected').toArray().map(item => item.value).join();
            //recordPermission.EditUsers = $('#editUsers option:selected').toArray().map(item => item.value).join();
            //recordPermission.DeleteUsers = $('#deleteUsers option:selected').toArray().map(item => item.value).join();
            //recordPermission.FillUsers = $('#fillUsers option:selected').toArray().map(item => item.value).join();
            debugger;
            recordPermission.ViewUsers = $('#viewUsers option:selected').toArray().map(item => item.value).join();
            recordPermission.EditUsers = $('#editUsers option:selected').toArray().map(item => item.value).join();
            recordPermission.DeleteUsers = $('#deleteUsers option:selected').toArray().map(item => item.value).join();
            recordPermission.FillUsers = $('#fillUsers option:selected').toArray().map(item => item.value).join();

            recordPermission.Users = recordPermission.FillUsers + "," + recordPermission.ViewUsers + "," + recordPermission.EditUsers + "," + recordPermission.DeleteUsers;

			 _modalManager.setBusy(true);
			 _recordPermissionsService.createOrEdit(
				recordPermission
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRecordPermissionModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);