(function ($) {
    app.modals.CreateOrEditSkillSetResultModal = function () {

        var _skillSetResultsService = abp.services.app.skillSetResults;
        var _trainingRequiredsService = abp.services.app.trainingRequireds;
        debugger
        var _modalManager;
        var _$skillSetResultInformationForm = null;

		
		
        function formatState(item) {
        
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
        function formatState2(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId;
            if (state.id == 1) {
                profileId = '<span><span style="background-color: rgb(167,166,167);color: white" class="badge1 mr-1">0</span> ' + state.text + '</span>'

            }
            else if (state.id == 2) {
                profileId = '<span> <span style="background-color: rgb(181,7,7);color: white" class="badge1 mr-1">1</span>' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span> <span style="background-color: rgb(233,144,19);color: white" class="badge1 mr-1">2</span>' + state.text + '</span>'

            }
            else if (state.id == 4) {
                profileId = '<span> <span style="background-color: rgb(98,195,46);color: white" class="badge1 mr-1">3</span>' + state.text + '</span>'

            }
            else if (state.id == 5) {
                profileId = '<span> <span style="background-color: rgb(106,50,156);color: white" class="badge1 mr-1">4</span>' + state.text + '</span>'

            }



            var $state = $(
                profileId
            );
            return $state;

        }


     

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            
            modalId = _modalManager.getModalId();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetResultInformationForm = _modalManager.getModal().find('form[name=SkillSetResultInformationsForm]');
            
            _$skillSetResultInformationForm.validate();

            $('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
               
                show: function () {
                    debugger
                    $(this).slideDown();
                    var newItem = $(this);

                    // Copy values from the last item (or any default values)
                    var lastItem = $('#kt_repeater_1 [data-repeater-item]').first();
                    newItem.find('input[id="SkillSetId"]').val(lastItem.find('input[id="SkillSetId"]').val());
                    newItem.find('input[id="UserId"]').val(lastItem.find('input[id="UserId"]').val());
                    newItem.find('input[Id="Id"]').attr("id", "");
                    $(this).find(".deletebutton").attr("id", "");



                    // Show the new item
                    newItem.show();

                 

                },

                hide: function (deleteElement) {
                    debugger
                    var id = "";
                    if ($(this).find(".deletebutton").length != 0) {
                        id = $(this).find(".deletebutton")[0].id;
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    abp.ui.setBusy();

                                    _trainingRequiredsService.delete({
                                        id: id
                                    }).done(function () {
                                        abp.ui.clearBusy();
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));

                                        

                                    });
                                }
                            }
                        );
                    }
                    else  {
                        $(this).slideUp(deleteElement);
                    }
                },
                //  isFirstItemUndeletable: true


            });

            $('#customFile').on('change', function () {
                debugger;
                var id = $(this).data("id");
                var userId = $("#userId").val();

                
                UploadMyEviddence(id, userId)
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
                                url: abp.appPath + 'App/SkillSetResults/DeleteFile',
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


            function UploadMyEviddence(id, userId) {
                abp.ui.setBusy();


                var fdata = new FormData();
                fdata.append("userId", userId);

                if (id != "")
                    fdata.append("id", id);

                var fileUpload = $("#customFile").get(0);
                for (const file of fileUpload.files) {
                    fdata.append(file.name, file);

                }
                //    var files = fileUpload.files;
                //   fdata.append(files[0].name, files[0]);
                $.ajax({
                    type: "POST",
                    dataType: 'html',
                    url: abp.appPath + 'App/SkillSetResults/UploadMyEvidence',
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
            $('#customFile1').on('change', function () {
                debugger
                var id = $(this).data("id");
                var userId = $("#userId").val();

                UploadManagerEviddence(id, userId);
            })

            function UploadManagerEviddence(id, userId)
            {
                abp.ui.setBusy();


                var fdata = new FormData();
                fdata.append("userId", userId);

                if (id != "")
                    fdata.append("id", id);
                var fileUpload = $("#customFile1").get(0);
                for (const file of fileUpload.files) {
                    fdata.append(file.name, file);

                }
                //    var files = fileUpload.files;
                //   fdata.append(files[0].name, files[0]);
                $.ajax({
                    type: "POST",
                    dataType: 'html',
                    url: abp.appPath + 'App/SkillSetResults/UploadManagerEvidence',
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
                        $("#ManagerEvidence").html("");
                        $("#ManagerEvidence").html(response);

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

            //$("#managerId").select2({
            //    templateResult: formatState,
            //    templateSelection: formatState,
            //    dropdownParent: $('#' + modalId)


            //});
            $(".assessmentList").select2({
                templateResult: formatState2,
                templateSelection: formatState2,
                dropdownParent: $('#' + modalId)


            });

            
        };

		  
        function getAllTasks(objective) {
            var Tasks = [];
            debugger;
            $.each(objective, function (i, val) {
                debugger;
                if (val.Id == "")
                    val.Id = 0;
                console.log(val);
                if (val.title!="")
                Tasks.push(val);
            });

            return Tasks;
        }
        this.save = function () {
            if (!_$skillSetResultInformationForm.valid()) {
                return;
            }

            debugger;

            var skillSetResult = _$skillSetResultInformationForm.serializeFormToObject();
            skillSetResult.TrainingRequired = getAllTasks(skillSetResult.Repeated);
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('managerId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                skillSetResult.managerId = selectedItem[1];
            }
            
            MyUrl = [];
            ManagerUrl = [];

            $('#MyEvidence').find('.image-container').each(function () {
                MyUrl.push($(this).attr('id'));

            });

            $('#ManagerEvidence').find('.image-container').each(function () {
                ManagerUrl.push($(this).attr('id'));
            });
            skillSetResult.MyUrls = MyUrl;
            skillSetResult.ManagerUrls = ManagerUrl;

			 _modalManager.setBusy(true);
			 _skillSetResultsService.createOrEdit(
				skillSetResult
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditSkillSetModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);