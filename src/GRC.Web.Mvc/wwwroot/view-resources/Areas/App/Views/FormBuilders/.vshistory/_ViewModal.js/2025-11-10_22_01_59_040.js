ï»¿(function ($) {
    app.modals.ViewFormBuilderModal = function () {

        var _formEntriesService = abp.services.app.formEntries;

        var _modalManager;
        var _$formEntryInformationForm = null;

        var _FormEntryformBuilderLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormEntries/FormBuilderLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormEntries/_FormEntryFormBuilderLookupTableModal.js',
            modalClass: 'FormBuilderLookupTableModal'
        });


        var formBuilder;
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
           

            var formData = $("#FormBuilder_JsonData").val();

            const survey = new Survey.Model(formData);
            $("#surveyContainer").Survey({ model: survey });
            survey.mode = "display";
        }


        

    };
})(jQuery);