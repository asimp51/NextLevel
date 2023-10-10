(function ($) {
    Dropzone.autoDiscover = false;
    Dropzone.options.myDropzone = false;
    app.modals.CreateOrEditManagementOfChangeModal = function () {
     
        var _managementOfChangesService = abp.services.app.managementOfChanges;

        var _modalManager;
        var _$managementOfChangeInformationForm = null;

		        var _ManagementOfChangeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _ManagementOfChangetypeOfChangeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/TypeOfChangeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeTypeOfChangeLookupTableModal.js',
            modalClass: 'TypeOfChangeLookupTableModal'
        });        var _ManagementOfChangeorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_ManagementOfChangeOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
		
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

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var modalId = _modalManager.getModalId();
            var moduleId = $("#ManagementOfChange_ModuleId").val();

            _$managementOfChangeInformationForm = _modalManager.getModal().find('form[name=ManagementOfChangeInformationsForm]');
            _$managementOfChangeInformationForm.validate();
            $("#communicatedTo").select2({
                placeholder: "select users",
              //  dropdownParent: $('#' + modalId),
                templateResult: formatState,
                templateSelection: formatState
            });
            $("#ImplementedById").select2({
              //  dropdownParent: $('#' + modalId),
                templateResult: formatState,
                templateSelection: formatState
            });
            $("#typeOfChangeId").select2({
                dropdownParent: $('#' + modalId),
            });
            $("#organizationUnitId").select2({
                dropdownParent: $('#' + modalId),
            });
            if(moduleId == "6") {
                debugger
                $("#typeOfChangeId").val(2).trigger('change');

                $("#typeOfChangeId").prop("disabled", true);
            }
            
            $(document).on('change', 'input:radio[name="isRisk"]', function (e) {
                debugger;
                
                if (this.value == 1) {
                    $("#kt_repeater_3").hide()
                }
                else {
                    $("#kt_repeater_3").show()

                }


            });

            $('[data-toggle="tooltip"]').tooltip()


            modal.find('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {

                    $(this).slideDown();
                    //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");

                    debugger;
                    modal.find('.aprrover').each(function (index) {
                        $(this).removeAttr('id');
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                allowClear: true,
                              //  dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }

                    });
                    //modal.find('.aprrover').removeClass('select2-hidden-accessible');
                    //modal.find('.select2-container').remove();
                    //var name = $(this).find('select')[0].name;
                    // modal.find(".aprrover").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});
                    //modal.find(".aprrover[name='" + name + "']").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});

                    modal.find('[data-toggle="tooltip"]').tooltip()

                },

                hide: function (deleteElement) {
                    var params = [this];
                    debugger
                    var id = "";
                    if ($(this).find("input").length != 0) {
                        id = $(this).find("input").val();
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    //_meetingAgendasService.delete({
                                    //    id: id
                                    //}).done(function () {
                                    //    $(this).slideUp(deleteElement);
                                    //    abp.event.trigger('app.createOrEditMeetingAgendaModalSaved');

                                    //    abp.notify.success(app.localize('SuccessfullyDeleted'));

                                    //});
                                }
                            }
                        );
                    }
                    else {
                        $(this).slideUp(deleteElement);

                    }
                },
                ready: function (setIndexes) {
                    modal.find('.aprrover').each(function (index) {
                        $(this).removeAttr('id');
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                allowClear: true,
                                dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }

                    });
                }
            });


            $('#kt_repeater_3').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    $(this).find("div[id='ion'").hide();
                    debugger;
                    var repeaterItems = $('span[id="incrementH"]').length;
                    var el = $(this).prev().find(".S").children().children("input").attr("id");
                    el = Math.random();//parseInt(el);
                    $(this).find(".input-group-append").children().attr("id", "");

                    $(this).find(".custom-checkbox").find("input[class='custom-control-input'").attr('id', "checkmeout" + el);
                    $(this).find(".custom-checkbox").find("label[class='custom-control-label'").attr('for', "checkmeout" + el);
                    $(this).find(".custom-checkbox").find("input[class='custom-control-input'").prop('disabled', false);

                    $(this).find("input*[id*='customRadio4']").attr('id', "customRadio4" + (el + repeaterItems));
                    $(this).find("label*[for*='customRadio4']").attr('for', "customRadio4" + (el + repeaterItems));
                    $(this).find("input*[id*='customRadio5']").attr('id', "customRadio5" + (el + repeaterItems));
                    $(this).find("label*[for*='customRadio5']").attr('for', "customRadio5" + (el + repeaterItems));
                    $(this).find("input*[id*='customRadio6']").attr('id', "customRadio6" + (el + repeaterItems));
                    $(this).find("label*[for*='customRadio6']").attr('for', "customRadio6" + (el + repeaterItems));
                    ////}
                    //debugger;
                    //if ($(this).find("a").length != 0) {
                    //    var id = $(this).find("a")[0].id;
                    //    $(this).find("a[id='" + id + "'").attr('id', "");
                    //    $(this).find("div[class='input-group-append'").attr('id', "");

                    //    $(this).find("div")[6].innerHTML = "";

                    //}
                    $(this).find(".input-group-append").attr("id", "");


                    $(this).slideDown();

                    //var ctlrscore = 0;
                    //var Totalctlrscore = 0;
                    //var dataId = @itm.Id;
                    //// var id = $("#" + dataId+":checked ")[0].id.substring(12);
                    //debugger;
                    //var rVal = ($("input[type=radio][data-id=" + dataId + "]").length / 3)
                    //for (i = 0; i < rVal; i++) {

                    //    if ($(":checked[data-id=" + dataId + "]")[i] != undefined) {
                    //        if ($(":checked[data-id=" + dataId + "]")[i].value == 1) {
                    //            ctlrscore += 100
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 2) {
                    //            ctlrscore += 66
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 3) {
                    //            ctlrscore += 33
                    //        }
                    //    }
                    //}
                    //if (ctlrscore != 0) {
                    //    Totalctlrscore = parseInt((ctlrscore / rVal));
                    //}
                    //else {
                    //    Totalctlrscore = 0;

                    //}
                    //$("#CT" + dataId).text(Totalctlrscore + "%");
                },

                hide: function (deleteElement) {
                    debugger
                    //var params = @itm.Id;
                    var id = $(this).find(".input-group-append").children()[0].id;
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    abp.ui.setBusy();

                                    _riskMitigationsService.delete({
                                        id: id
                                    }).done(function () {
                                        abp.ui.clearBusy();
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                        for (let i = 0; i < repeaterItems; i++) {
                                            if ((parseInt(this.innerText) - 1) == i) {
                                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                            }
                                            else if ((parseInt(this.innerText) - 1) < i) {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                            }
                                            else {
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                            }
                                            // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        }
                                    });
                                }
                            }
                        );
                    }
                    else {
                        $(this).slideUp(deleteElement);
                        var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                        for (let i = 0; i < repeaterItems; i++) {
                            if ((parseInt(this.innerText) - 1) == i) {
                                //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                            }
                            else if ((parseInt(this.innerText) - 1) < i) {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                            }
                            else {
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                            }
                        }
                    }

                    deleteElement();

                    //var ctlrscore = 0;
                    //var Totalctlrscore = 0;
                    //var dataId = params
                    //// var id = $("#" + dataId+":checked ")[0].id.substring(12);
                    //debugger;
                    //var rVal = ($("input[type=radio][data-id=" + dataId + "]").length / 3)
                    //for (i = 0; i < rVal; i++) {

                    //    if ($(":checked[data-id=" + dataId + "]")[i] != undefined) {
                    //        if ($(":checked[data-id=" + dataId + "]")[i].value == 1) {
                    //            ctlrscore += 100
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 2) {
                    //            ctlrscore += 66
                    //        }
                    //        else if ($(":checked[data-id=" + dataId + "]")[i].value == 3) {
                    //            ctlrscore += 33
                    //        }
                    //    }

                    //}
                    //if (ctlrscore != 0) {
                    //    Totalctlrscore = parseInt((ctlrscore / rVal));
                    //}
                    //else {
                    //    Totalctlrscore = 0;

                    //}
                    //$("#CT" + dataId).text(Totalctlrscore + "%");
                }
            });


        };

        $('[data-toggle="tooltip"]').tooltip()

        var myDropzone = $("#myDropzone").dropzone({
            url: "/App/DocumentManagements/AddFile",
            autoProcessQueue: false,
            autoDiscover: false,
            uploadMultiple: false,
            parallelUploads: 1,
            maxFiles: 1,
            paramName: name,
            addRemoveLinks: true,
            chunking: true,
            retryChunks: true,
            parallelChunkUploads: true,
            acceptedFiles: ".png,.jpg,.gif,.bmp,.jpeg,.pdf, .docx, .xlsx,pptx",// use this to restrict file type


        });


	    $('#OpenUserLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeuserLookupTableModal.open({ id: managementOfChange.assignedToId, displayName: managementOfChange.userName }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=assignedToId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=userName]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=assignedToId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeuserLookupTableModal.open({ id: managementOfChange.implementedById, displayName: managementOfChange.userName2 }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=implementedById]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$managementOfChangeInformationForm.find('input[name=userName2]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=implementedById]').val(''); 
        });
		
        $('#OpenTypeOfChangeLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangetypeOfChangeLookupTableModal.open({ id: managementOfChange.typeOfChangeId, displayName: managementOfChange.typeOfChangeTitle }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeTitle]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeId]').val(data.id); 
            });
        });
		
		$('#ClearTypeOfChangeTitleButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeTitle]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=typeOfChangeId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            _ManagementOfChangeorganizationUnitLookupTableModal.open({ id: managementOfChange.organizationUnitId, displayName: managementOfChange.organizationUnitDisplayName }, function (data) {
                _$managementOfChangeInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$managementOfChangeInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$managementOfChangeInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$managementOfChangeInformationForm.find('input[name=organizationUnitId]').val(''); 
        });

        //$('.save-button').click(function () {
        //    $("#target").submit();
        //});

            $("#ManagementOfChangeInformationsForm").submit(function (e) {
            e.preventDefault();
                e.stopImmediatePropagation();
                $("#typeOfChangeId").prop("disabled", false);

            //    _modalManager.setBusy(true);

            debugger;
            if (!_$managementOfChangeInformationForm.valid()) {
                return;
            }
            var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();

            var Approvers = [];
            $.each(managementOfChange.Repeated1, function (i, val) {

                console.log(val["ManagementOfChange.Approvers"]);
                Approvers.push(val["ManagementOfChange.Approvers"]);
            });

                var Communicated = [];


                $("#communicatedTo :selected").each(function () {
                  
                    Communicated.push(this.value);
                });

            Control = [];
            for (i in managementOfChange.Repeated) {
                var json = {};
                json["Id"] = managementOfChange.Repeated[i].RiskIdentificationId || '0';
                json["RiskCategoryId"] = managementOfChange.Repeated[i].riskCategoryId || '0';
                json["ControlLimit"] = managementOfChange.Repeated[i].controlLimit || '0';
                json["Remarks"] = managementOfChange.Repeated[i].remarks || '';
                //if (riskHazard.Repeated1[i].description != "")
                   Control.push(json);
                }
                managementOfChange.Communicated = Communicated;
                managementOfChange.ImplementedById = managementOfChange["ManagementOfChange.ImplementedById"];
                managementOfChange.Approvers = Approvers;
                managementOfChange.RiskIdentification = Control;
                var options = {
                    initialFormData: new FormData(),
                    showLeafArrayIndexes: true,
                    includeNullValues: true,
                    mapping: function (value) {
                        if (typeof value === 'boolean') {
                            return +value ? '1' : '0';
                        }
                        return value;
                    }
                };

                var Form = window.jsonToFormData(managementOfChange, options);
            //let Form = new FormData($('form[name=ManagementOfChangeInformationsForm]')[0]);

           
            //    //  myDropzone.processQueue();
            //    //myDropzone[0].dropzone.files.forEach((file, i) => {
            //    //    //let { paramName } = myDropzone[0].dropzone.options;
            //    //    debugger
            //    //    Form.append("MyFile", file);
            //    //});
            
            //    Form.append("RiskIdentification", JSON.stringify(Control));

            //    $.each(managementOfChange.Repeated1, function (i, val) {

            //    console.log(val.Approvees);
            //        Form.append("Approvers", val.Approvees);
            //   });

                myDropzone[0].dropzone.files.forEach((file, i) => {
                    //let { paramName } = myDropzone[0].dropzone.options;
                    debugger
                    Form.append("MyFile", file);
                });
               // myDropzone.processQueue();

                debugger
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ManagementOfChanges/AddFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,
                success: function (response) {
                    _modalManager.setBusy(false);
                    debugger;
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');

                }
            });

  
            return false;
        });


        this.save = function () {

            $("#ManagementOfChangeInformationsForm").submit();
   //         if (!_$managementOfChangeInformationForm.valid()) {
   //             return;
   //         }
   //         //if ($('#ManagementOfChange_AssignedToId').prop('required') && $('#ManagementOfChange_AssignedToId').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
   //         //    return;
   //         //}
   //         //if ($('#ManagementOfChange_ImplementedById').prop('required') && $('#ManagementOfChange_ImplementedById').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
   //         //    return;
   //         //}
   //         //if ($('#ManagementOfChange_TypeOfChangeId').prop('required') && $('#ManagementOfChange_TypeOfChangeId').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('TypeOfChange')));
   //         //    return;
   //         //}
   //         //if ($('#ManagementOfChange_OrganizationUnitId').prop('required') && $('#ManagementOfChange_OrganizationUnitId').val() == '') {
   //         //    abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
   //         //    return;
   //         //}

            

   //         var managementOfChange = _$managementOfChangeInformationForm.serializeFormToObject();
            
            
            
			
			// _modalManager.setBusy(true);
			// _managementOfChangesService.createOrEdit(
			//	managementOfChange
			// ).done(function () {
   //            abp.notify.info(app.localize('SavedSuccessfully'));
   //            _modalManager.close();
   //            abp.event.trigger('app.createOrEditManagementOfChangeModalSaved');
			// }).always(function () {
   //            _modalManager.setBusy(false);
			//});
        };
        
        
    };
})(jQuery);