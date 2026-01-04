(function () {
    $(function () {
        var _auditQuestionsService = abp.services.app.auditQuestions;

        var _$auditQuestionInformationForm = $('form[name=AuditQuestionInformationsForm]');
        _$auditQuestionInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
        CKEDITOR.replace('description', {
            /**
   Configure CKWebSpeech default settings, if this line is not added 
   by default starts with English-United States (en-us)
   **/
            //ckwebspeech = {
            //    'culture': 'en-us',
            //    'commandvoice': 'okay', // trigger command listener
            //    'commands': [            // action list
            //        // {'[action]': '['text to trigger action']'}
            //        { 'newline': 'new line' },
            //        { 'newparagraph': 'new paragraph' },
            //        { 'undo': 'undo' },
            //        { 'redo': 'redo' }
            //    ]
            //}
        });



        function save(successCallback) {
            if (!_$auditQuestionInformationForm.valid()) {
                return;
            }

            var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _auditQuestionsService.createOrEdit(
                auditQuestion
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditAuditQuestionModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$auditQuestionInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/AuditQuestions";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();