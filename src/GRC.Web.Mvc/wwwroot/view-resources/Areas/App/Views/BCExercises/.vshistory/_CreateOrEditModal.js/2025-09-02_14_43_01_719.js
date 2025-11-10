ï»¿(function ($) {
    app.modals.CreateOrEditBCExerciseModal = function () {

        var _bcExercisesService = abp.services.app.bcExercises;

        var _modalManager;
        var _$bcExerciseInformationForm = null;

		        var _BCExerciseexerciseTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCExercises/ExerciseTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCExercises/_BCExerciseExerciseTypeLookupTableModal.js',
            modalClass: 'ExerciseTypeLookupTableModal'
        });        var _BCExercisedifficultyTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCExercises/DifficultyTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCExercises/_BCExerciseDifficultyTypeLookupTableModal.js',
            modalClass: 'DifficultyTypeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcExerciseInformationForm = _modalManager.getModal().find('form[name=BCExerciseInformationsForm]');
            _$bcExerciseInformationForm.validate();
        };

		          $('#OpenExerciseTypeLookupTableButton').click(function () {

            var bcExercise = _$bcExerciseInformationForm.serializeFormToObject();

            _BCExerciseexerciseTypeLookupTableModal.open({ id: bcExercise.exerciseTypeId, displayName: bcExercise.exerciseTypeTitle }, function (data) {
                _$bcExerciseInformationForm.find('input[name=exerciseTypeTitle]').val(data.displayName); 
                _$bcExerciseInformationForm.find('input[name=exerciseTypeId]').val(data.id); 
            });
        });
		
		$('#ClearExerciseTypeTitleButton').click(function () {
                _$bcExerciseInformationForm.find('input[name=exerciseTypeTitle]').val(''); 
                _$bcExerciseInformationForm.find('input[name=exerciseTypeId]').val(''); 
        });
		
        $('#OpenDifficultyTypeLookupTableButton').click(function () {

            var bcExercise = _$bcExerciseInformationForm.serializeFormToObject();

            _BCExercisedifficultyTypeLookupTableModal.open({ id: bcExercise.difficultyTypeId, displayName: bcExercise.difficultyTypeTitle }, function (data) {
                _$bcExerciseInformationForm.find('input[name=difficultyTypeTitle]').val(data.displayName); 
                _$bcExerciseInformationForm.find('input[name=difficultyTypeId]').val(data.id); 
            });
        });
		
		$('#ClearDifficultyTypeTitleButton').click(function () {
                _$bcExerciseInformationForm.find('input[name=difficultyTypeTitle]').val(''); 
                _$bcExerciseInformationForm.find('input[name=difficultyTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$bcExerciseInformationForm.valid()) {
                return;
            }
            if ($('#BCExercise_ExerciseTypeId').prop('required') && $('#BCExercise_ExerciseTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ExerciseType')));
                return;
            }
            if ($('#BCExercise_DifficultyTypeId').prop('required') && $('#BCExercise_DifficultyTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('DifficultyType')));
                return;
            }

            

            var bcExercise = _$bcExerciseInformationForm.serializeFormToObject();
            
            // Handle DevExpress dropdown tree participants selection
            var participantsElement = document.getElementById('BCExercise_Participants');
            if (participantsElement) {
                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('BCExercise_Participants'), 'dropdowntree');
                if (dropDownTreeInstance && dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var transformedValues = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : null;
                    }).filter(function (val) {
                        return val !== null;
                    });
                    bcExercise.participants = transformedValues.join(',');
                }
            }
            
			
			 _modalManager.setBusy(true);
			 _bcExercisesService.createOrEdit(
				bcExercise
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCExerciseModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);