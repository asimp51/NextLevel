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
                        var formData = $("#FormBuilder_JsonData").val();
             const survey = new Survey.Model(formData);
                    $("#surveyContainer").Survey({ model: survey });
                        survey.fromJSON(formData);

                    survey.onComplete.add(surveyComplete);

                    function surveyComplete (survey) {
                                    debugger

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
                        required: "required"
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
                      
                     

                        $("#FormEntry_JsonData").val(JSON.stringify(survey.data));
                      var formEntry = _$formEntryInformationForm.serializeFormToObject();
                     

                        _modalManager.setBusy(true);
                        _formEntriesService.createOrEdit(
                            formEntry
                        ).done(function (data) {
                            debugger;
                            $("#id").val(data);
                            abp.notify.info(app.localize('SavedSuccessfully'));
                                                      
                            _modalManager.close();
                            abp.event.trigger('app.createOrEditFormBuilderModalSaved');

                        }).always(function () {
                            _modalManager.setBusy(false);
                        });
                    }
                })
   
}
           // var formRenderOptions = { formData };
            // formBuilder = $('#fb-editor').formRender({
             //    dataType: 'json',
             //    formData: formData,
           //      controlConfig: {
         //            'file.fineuploader': {
       //                  handler: '/App/FormBuilders/AddFile',
     //                    validation: {
   //                          sizeLimit: 100000000,
 //                            allowedExtensions: ['jpeg', 'jpg', 'gif', 'png', 'xlsx', 'docx', 'pptx', 'pdf']

     //                    },
    //                     autoUpload: false,
   //                      debug: true,
   //                    camera: {
   //                        ios: true
  //                     }
  //                      // other fine uploader configuration options here
  //                 }
 //               }
 //       });
            //var options = {
            //    disableFields: ['autocomplete', 'button', 'hidden'],
            //    disabledActionButtons: ['clear', 'data', 'save'],
            //    fieldRemoveWarn: true,
            //    controlConfig: {
            //        'file.fineuploader': {
            //            handler: '/App/FormBuilders/AddFile',
            //            validation: {
            //                sizeLimit: 100000000,
            //                allowedExtensions: ['jpeg', 'jpg', 'gif', 'png', 'xlsx', 'docx', 'pptx', 'pdf']

            //            },
            //            autoUpload: false,
            //            debug: true,
            //            camera: {
            //                ios: true
            //            }
            //            // other fine uploader configuration options here
            //        }
            //    }

            //};
            //debugger;
            //var formBuilder1 = $('.fb-editor').formBuilder(options);
            //formBuilder1.promise.then(formBuilder => {
            //    // after the builder loads, do you stuff here
            //    //var formData = $("#FormBuilder_JsonData").val();

            //    //formBuilder1.actions.setData(formData);
            //    $('#fb-editor').formBuilder('setData', $('#fb-editor').formRender(formRenderOptions));
            //});
          //  $('#fb-editor').formBuilder('setData', $('#fb-editor').formRender(formRenderOptions));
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



        //this.save = function () {
        //    debugger;
        //    if (!_$formEntryInformationForm.valid()) {
        //        return;
        //    }
        //    //if ($('#FormEntry_FormBuilderId').prop('required') && $('#FormEntry_FormBuilderId').val() == '') {
        //    //    abp.message.error(app.localize('{0}IsRequired', app.localize('FormBuilder')));
        //    //    return;
        //    //}



        //    var formEntry = _$formEntryInformationForm.serializeFormToObject();
        //    formEntry.JsonData = JSON.stringify($('#fb-editor').formRender("userData"))




        //    _modalManager.setBusy(true);
        //    _formEntriesService.createOrEdit(
        //        formEntry
        //    ).done(function () {
        //        abp.notify.info(app.localize('SavedSuccessfully'));
        //        _modalManager.close();
        //        abp.event.trigger('app.createOrEditFormEntryModalSaved');
        //    }).always(function () {
        //        _modalManager.setBusy(false);
        //    });
        //};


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
                        required: "required"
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
                      
                     

                        $("#FormEntry_JsonData").val(JSON.stringify());
                      var formEntry = _$formEntryInformationForm.serializeFormToObject();
                     

                        _modalManager.setBusy(true);
                        _formEntriesService.createOrEdit(
                            formEntry
                        ).done(function (data) {
                            debugger;
                            $("#id").val(data);
                            abp.notify.info(app.localize('SavedSuccessfully'));
                                                      
                            _modalManager.close();
                            abp.event.trigger('app.createOrEditFormEntryModalSaved');

                        }).always(function () {
                            _modalManager.setBusy(false);
                        });
                    }
                })

        };

    };
})(jQuery);