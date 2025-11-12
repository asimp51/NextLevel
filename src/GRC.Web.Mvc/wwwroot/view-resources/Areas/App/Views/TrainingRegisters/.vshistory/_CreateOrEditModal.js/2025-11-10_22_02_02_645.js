ï»¿(function ($) {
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

            modal.find('#TrainingRegister_StartDate').datepicker({
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            }).on('changeDate', function (e) {
                $(this).focus();
                $('#TrainingRegister_EndDate').datepicker("setStartDate", e.date);
                CalcDiff()
            });
            modal.find('#TrainingRegister_EndDate').datepicker({
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //    startDate: today //Important! See issue #1075
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            }).on('changeDate', function (e) {
                $(this).focus();
                $('#TrainingRegister_StartDate').datepicker("setEndDate", e.date);
                CalcDiff()
            });

            function CalcDiff() {
                debugger
                var a = $('#TrainingRegister_StartDate').datepicker("getDate");
                var b = $('#TrainingRegister_EndDate').datepicker("getDate");
                var timeDiff = 0
                if (b) {
                    timeDiff = moment(b, 'YYYY-MM-DD').diff(moment(a, 'YYYY-MM-DD'), 'days')// moment(b, 'YYYY-MM-DD').businessDiff(moment(a, 'YYYY-MM-DD'));

                }
                $('#TrainingRegister_Duration').val(timeDiff)
                //   $('.time-here').val(Math.ceil(timeDiff / (60 * 60)))

            }

            $('#inputGroupFile04').on('change', function () {
                debugger;
                var id = $(this).data("id");

                UploadMyEviddence(id)
            })

            $(document).on('click', '.delFile', function () {

                var id = this.id;
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            $(this).remove();

                            $.ajax({
                                type: "POST",
                                dataType: 'json',
                                url: abp.appPath + 'App/TrainingRegisters/DeleteFile',
                                data: { url: this.id },
                                success: function (response) {
                                    debugger;
                                    abp.ui.clearBusy();
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));


                                },
                                error: function (e) {
                                    abp.ui.clearBusy();

                                }
                            });

                        }
                    }
                );
            });


            function UploadMyEviddence(id) {
                abp.ui.setBusy();


                var fdata = new FormData();
                if (id != "")
                    fdata.append("id", id);

                var fileUpload = $("#inputGroupFile04").get(0);
                for (const file of fileUpload.files) {
                    fdata.append(file.name, file);

                }
                //    var files = fileUpload.files;
                //   fdata.append(files[0].name, files[0]);
                $.ajax({
                    type: "POST",
                    dataType: 'html',
                    url: abp.appPath + 'App/TrainingRegisters/UploadMyEvidence',
                    //beforeSend: function (xhr) {
                    //    xhr.setRequestHeader("XSRF-TOKEN",
                    //        $('input:hidden[name="__RequestVerificationToken"]').val());
                    //},
                    data: fdata,
                    contentType: false,
                    processData: false,
                    success: function (response) {
                        debugger;
                        abp.ui.clearBusy();
                        $("#MyEvidence").html("");
                        $("#MyEvidence").html(response);

                        //if (response)
                        //    window.location = "/App/ChecklistDetails/CreateOrEdit/";
                        //else {
                        //    alert('Some error occured while uploading');

                        //}
                    },
                    error: function (e) {
                        abp.ui.clearBusy();

                        $('#divPrint').html(e.responseText);
                    }
                });

            }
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
            MyUrl = [];

            $('#MyEvidence').find('.image-container').each(function () {
                MyUrl.push($(this).attr('id'));

            });
            trainingRegister.MyUrls = MyUrl;

            
			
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