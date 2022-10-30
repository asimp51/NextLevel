(function ($) {
    app.modals.CreateOrEditProjectModal = function () {

        var _projectsService = abp.services.app.projects;

        var _modalManager;
        var _$projectInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            var modalId = _modalManager.getModalId();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectInformationForm = _modalManager.getModal().find('form[name=ProjectInformationsForm]');
            _$projectInformationForm.validate();
           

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

            modal.find("#AssigneesId").select2({
                dropdownParent: $('#' + modalId),
                templateResult: formatState,
                templateSelection: formatState

            });
            modal.find('#AssigneesId').on('select2:unselect', function (e) {
                debugger;
                alert("hello")
                var id = e.params.data.id;
            });
            $(document).on("change", 'input:radio[name="accessType"]', function () {
                debugger;
                if (this.value == 1)
                    $("#memberDiv").show();
                else
                    $("#memberDiv").hide();

            });
            $(document).on("change", 'input:radio[name="type"]', function () {
                debugger;
                if (this.value == 2) {
                    $("#Pname").show();
                    $("#Fname").hide();
                    modal.find('.modal-title').html("<span><b>" + app.localize('CreateProject') + "</b></span>");
                    modal.find("label[for='Project_Name']").text(app.localize('ProjectName'))

                    
                }
                else {
                    $("#Pname").hide();
                    $("#Fname").show();
                    modal.find("label[for='Project_Name']").text(app.localize('FolderName'))

                    modal.find('.modal-title').html("<span><b>" + app.localize('CreateFolder') + "</b></span>");

                }

            });

            $(document).on("click", ".geticon", function (e) {

                e.stopImmediatePropagation();
                _createOrEditModalI.open();

            });
            abp.event.on('app.closeIconModal', function () {
                _createOrEditModalI.close();
            });

            var _createOrEditModalI = new app.XLModalManager({
                viewUrl: abp.appPath + 'App/Projects/SelectIcon',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/Icon.js',
                modalClass: 'SelectIcon'
            });


            modal.find('.dropdown-multilevel a').on('click', function () {

                var theadColor = $(this).css("background-color");

                console.log(theadColor);

                $('#CIcon').css('color', theadColor);
                $('#Project_Color').val(theadColor);

                
            });
        };

       

        this.save = function () {
            if (!_$projectInformationForm.valid()) {
                return;
            }
            debugger;
            var project = _$projectInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectsService.createOrEdit(
				project
             ).done(function (result) {
                 abp.notify.info(app.localize('SavedSuccessfully'));
                 _modalManager.setResult(result);

               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);