(function ($) {
    app.modals.CreateOrEditTrainingRegisterModal = function () {

        var _trainingRegistersService = abp.services.app.trainingRegisters;

        var _modalManager;
        var _$trainingRegisterInformationForm = null;

		        var _TrainingRegistertrainingLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TrainingRegisters/TrainingLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_TrainingRegisterTrainingLookupTableModal.js',
            modalClass: 'TrainingLookupTableModal'
        });
        function formatState(item) {
            if (typeof item.children != 'undefined') {

                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function () {
                    // Select all optgroup child if there aren't, else deselect all
                    $('#UserID').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#UserID').change();
                    $('#UserID').select2('close');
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

		
        $("#UserID").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$trainingRegisterInformationForm = _modalManager.getModal().find('form[name=TrainingRegisterInformationsForm]');
            _$trainingRegisterInformationForm.validate();
        };

		          $('#OpenTrainingLookupTableButton').click(function () {

            var trainingRegister = _$trainingRegisterInformationForm.serializeFormToObject();

            _TrainingRegistertrainingLookupTableModal.open({ id: trainingRegister.trainingId, displayName: trainingRegister.trainingTitle }, function (data) {
                _$trainingRegisterInformationForm.find('input[name=trainingTitle]').val(data.displayName); 
                _$trainingRegisterInformationForm.find('input[name=trainingId]').val(data.id); 
            });
        });
		
		$('#ClearTrainingTitleButton').click(function () {
                _$trainingRegisterInformationForm.find('input[name=trainingTitle]').val(''); 
                _$trainingRegisterInformationForm.find('input[name=trainingId]').val(''); 
        });
		


        this.save = function () {
            if (!_$trainingRegisterInformationForm.valid()) {
                return;
            }
            if ($('#TrainingRegister_TrainingId').prop('required') && $('#TrainingRegister_TrainingId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Training')));
                return;
            }

            

            var trainingRegister = _$trainingRegisterInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _trainingRegistersService.createOrEdit(
				trainingRegister
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTrainingRegisterModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);