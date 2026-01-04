(function ($) {
    app.modals.RetentionFileModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;

        var _modalManager;
        var _$projectFileInformationForm = null;


      

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var modalId = _modalManager.getModalId();


            _$projectFileInformationForm = _modalManager.getModal().find('form[name=ProjectFileInformationsForm]');
            _$projectFileInformationForm.validate();
        };

        $('input:radio[name="retentionType"]').on('change', function (e) {
            var id = this.value;
            if (id == 2) {
                $("#rTypediv").show();
            }
            else {
                $("#rTypediv").hide();
            }


        });

        this.save = function () {
            if (!_$projectFileInformationForm.valid()) {
                return;
            }
            debugger;


            var projectFile = _$projectFileInformationForm.serializeFormToObject();
            _modalManager.setBusy(true);
            _projectFilesService.update(
                projectFile
            ).done(function (response) {
                debugger
                abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: response });
                 _modalManager.close();
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };


    };
})(jQuery);