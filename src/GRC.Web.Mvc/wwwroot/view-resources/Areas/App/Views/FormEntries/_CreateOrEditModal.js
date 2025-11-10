ï»¿(function ($) {
    app.modals.CreateOrEditFormEntryModal = function () {

        var _formEntriesService = abp.services.app.formEntries;

        var _modalManager;
        var _$formEntryInformationForm = null;

        var _FormEntryformBuilderLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormEntries/FormBuilderLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormEntries/_FormEntryFormBuilderLookupTableModal.js',
            modalClass: 'FormBuilderLookupTableModal'
        });
        debugger
        var $initScope = $('#js-lightgallery');
        if ($initScope.length) {
           
                $initScope.lightGallery({
                    thumbnail: true,
                    animateThumb: true,
                    showThumbByDefault: true,
                });
        };
        $initScope.on('onAfterOpen.lg', function (event) {
            $('body').addClass("overflow-hidden");
        });
        $initScope.on('onCloseAfter.lg', function (event) {
            $('body').removeClass("overflow-hidden");
        });
       

        var formBuilder;
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$formEntryInformationForm = _modalManager.getModal().find('form[name=FormEntryInformationsForm]');
            _$formEntryInformationForm.validate();
            debugger
            var formData = $("#FormEntry_JsonData").val();
            var formBuilderData = $("#FormBuilder_JsonData").val();

            
            const survey = new Survey.Model(formBuilderData);
                    $("#surveyContainer").Survey({ model: survey });
                  survey.data = JSON.parse(formData);;
                              if ($("#IsView").val() == "1")
                              {
                                                          survey.mode = "display";
                                                          const pdfDocOptions = {
    fontSize: 12
};

const savePdf = function (surveyData) {
    const surveyPdf = new SurveyPDF.SurveyPDF(formBuilderData, pdfDocOptions);
    surveyPdf.data = surveyData;
    surveyPdf.save();
};

survey.addNavigationItem({
    id: "pdf-export",
    title: "Save as PDF",
    action: () => savePdf(survey.data)
});

                              }

        //    var formRenderOptions = { formData };
        //    formBuilder = $('#fb-editor').formRender({
         //       dataType: 'json',
         //       formData: formData,
         //       controlConfig: {
          //          'file.fineuploader': {
          //              handler: '/App/FormBuilders/AddFile',
        //                validation: {
      //                      sizeLimit: 100000000,
    //                        allowedExtensions: ['jpeg', 'jpg', 'gif', 'png', 'xlsx', 'docx', 'pptx', 'pdf']

      //                  },
      //                  autoUpload: false,
       //                 debug: true,
      //                  camera: {
     //                       ios: true
    //                    }
   //                     // other fine uploader configuration options here
   //                 }
   //             }
   //         });

            // $('#fb-editor').formBuilder('setData', $('#fb-editor').formRender(formRenderOptions));
        };
       
        $('#OpenFormBuilderLookupTableButton').click(function () {

            var formEntry = _$formEntryInformationForm.serializeFormToObject();

            _FormEntryformBuilderLookupTableModal.open({ id: formEntry.formBuilderId, displayName: formEntry.formBuilderFormName }, function (data) {
                _$formEntryInformationForm.find('input[name=formBuilderFormName]').val(data.displayName);
                _$formEntryInformationForm.find('input[name=formBuilderId]').val(data.id);
            });
        });

        $('#ClearFormBuilderFormNameButton').click(function () {
            _$formEntryInformationForm.find('input[name=formBuilderFormName]').val('');
            _$formEntryInformationForm.find('input[name=formBuilderId]').val('');
        });



        this.save = function () {
            debugger;
            if (!_$formEntryInformationForm.valid()) {
                return;
            }
            $(document).off('focusin.modal');

            swal({
                title: app.localize('SaveRecordAs'),
                content: {
                    element: "input",
                    attributes: {
                        placeholder: "Save record as...",
                        type: "text",
                        id: "reason",
                        required: "required",
                        value: $("#FormEntry_Name").val(),
                    }
                }, button: {
                    text: "Submit",
                    closeModal: true,
                    closeOnClickOutside: false,
                },
            })
                .then(reason => {
                    debugger;
                    if (!reason) {
                        return swal(app.localize('NameIsRequired'));
                    }
                    else {
                        $('#FormEntry_Name').val(reason);

                        //if ($('#FormEntry_FormBuilderId').prop('required') && $('#FormEntry_FormBuilderId').val() == '') {
                        //    abp.message.error(app.localize('{0}IsRequired', app.localize('FormBuilder')));
                        //    return;
                        //}


                        $("#FormEntry_JsonData").val(JSON.stringify($('#fb-editor').formRender("userData")));
                        var formEntry = _$formEntryInformationForm.serializeFormToObject();
                        //  formEntry.JsonData = JSON.stringify($('#fb-editor').formRender("userData"));

                        //  $("#qq-form").ajaxSubmit()

                        // });

                        _modalManager.setBusy(true);
                        _formEntriesService.createOrEdit(
                            formEntry
                        ).done(function (data) {
                            debugger;
                            $("#id").val(data);
                            abp.notify.info(app.localize('SavedSuccessfully'));
                            var id = $(".qq-uploader-selector").parent().attr('id');
                            if (id != undefined) {
                                $("#isFineUploader").val("true")
                                $("#" + id).fineUploader('uploadStoredFiles');
                            }
                            else {

                                //var form = $("#qq-form");
                                //var button = document.createElement('input');
                                ////make sure it can't be seen/disrupts layout (even momentarily)
                                //button.style.display = 'none';
                                ////make it such that it will invoke submit if clicked
                                //button.type = 'submit';
                                ////append it and click it
                                //form[0].appendChild(button).click();
                                ////if it was prevented, make sure we don't get a build up of buttons
                                //form[0].removeChild(button);
                                ////var submitInput = $("<input type='submit' />");
                                $("#qq-form")[0].submit();
                                //submitInput.trigger("click");
                                //    window.location = "/App/FormBuilders";

                            }


                            _modalManager.close();
                            abp.event.trigger('app.createOrEditFormBuilderModalSaved');

                        }).always(function () {
                            _modalManager.setBusy(false);
                        });
                    }
                })

        };
        debugger
        Promise.resolve(1).then(function resolve() {
            if ($("#IsView").val() == "1")
                $(".formbuilder-file").hide();
        });
       
    };
})(jQuery);