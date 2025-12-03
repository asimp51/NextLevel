Dropzone.autoDiscover = false;
Dropzone.options.myDropzone = false;
(function ($) {
    app.modals.CreateOrEditAuditFindingModal = function () {

        var _auditFindingsService = abp.services.app.auditFindings;

        var _modalManager;
        var _$auditFindingInformationForm = null;
        const dropzones = []
		        var _AuditFindingchecklistQuestionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/ChecklistQuestionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingChecklistQuestionLookupTableModal.js',
            modalClass: 'ChecklistQuestionLookupTableModal'
        });        var _AuditFindingorganizationProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/OrganizationProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingOrganizationProcessLookupTableModal.js',
            modalClass: 'OrganizationProcessLookupTableModal'
        });        var _AuditFindingorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
        var _createReportModal = new app.XLModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditCharts"
        });
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$auditFindingInformationForm = _modalManager.getModal().find('form[name=AuditFindingInformationsForm]');
            _$auditFindingInformationForm.validate();
        };

		          $('#OpenChecklistQuestionLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingchecklistQuestionLookupTableModal.open({ id: auditFinding.checklistQuestionId, displayName: auditFinding.checklistQuestionQuestion }, function (data) {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(data.id); 
            });
        });

        $(document).on('click focus', '.AIbutton', function (e) {
            debugger;
            //   abp.ui.setBusy();
           
            var standard = $("#standard option:selected").text(); 
            var clause = $("#AuditFinding_Requirement").val();
            var observation = $("#AuditFinding_Finding").val();
         

            startEventSource(standard, clause, observation);
      




        });

        function startEventSource(standard, clause, observation) {
            var source = new EventSource(abp.appPath + "App/AuditFindings/GetStatement?standard=" + standard + "&clause=" + clause + "&observation=" + observation);
            source.onmessage = function (event) {
                debugger;
                if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    source.close(); // stop retry  
                }
                if (event.data == ":") {
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                } else if (event.data.indexOf("Recomme") != -1) {
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                } else if ($.isNumeric(event.data)) {
                    CKEDITOR.instances['nCStatement'].insertHtml("<br>");
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                } else if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    // Do nothing, as the source will be closed  
                } else {
                    CKEDITOR.instances['nCStatement'].insertHtml(event.data);
                }
            }
        }






        $('.dropzone').each(function (i, el) {
            const name = 'g_' + el.id
            if (el.id != "kt_inbox_compose_attachments") {
                var myDropzone = new Dropzone(el, {
                    url: "/App/AuditFindings/UploadFile",
                    autoProcessQueue: false,
                    uploadMultiple: true,
                    parallelUploads: 20,
                    maxFiles: 20,
                    paramName: name,
                    addRemoveLinks: true,
                    init: function () {
                        var thisDropzone = this;
                        debugger;
                        //Call the action method to load the images from the server
                        if ($("#id").val() != "") {
                            $.getJSON(abp.appPath + "App/AuditFindings/GetAttachments/?Id=" + $("#id").val()).done(function (data) {
                                if (data.result != '') {
                                    debugger;
                                    $.each(data.result, function (index, item) {
                                        //// Create the mock file:
                                        var mockFile = {
                                            name: item.fileName,
                                            size: item.fileSize,
                                        };

                                        // Call the default addedfile event handler
                                        thisDropzone.emit("addedfile", mockFile);

                                        // And optionally show the thumbnail of the file:
                                        thisDropzone.emit("thumbnail", mockFile, item.filePath);
                                        // the following line already exists
                                        if (thisDropzone.options.addRemoveLinks) {

                                            /* NEW PART */
                                            mockFile._openLink = el.createElement("<a class=\"dz-open\" href=\"javascript:undefined;\">Open File</a>");
                                            mockFile._openLink.addEventListener("click", function (e) {
                                                e.preventDefault();
                                                e.stopPropagation();
                                                window.open(abp.appPath + item.filePath);
                                            });
                                        }
                                        /* END OF NEW PART */

                                        // the following lines already exist
                                        //        file._removeLink = Dropzone.createElement("<a class=\"dz-remove\" href=\"javascript:undefined;\">" + this.options.dictRemoveFile + "</a>");
                                        //       file._removeLink.addEventListener("click", function (e) {
                                        // If you use the maxFiles option, make sure you adjust it to the
                                        // correct amount:
                                        //var existingFileCount = 1; // The number of files already uploaded
                                        //myDropzone.options.maxFiles = myDropzone.options.maxFiles - existingFileCount;
                                    });
                                }
                            });
                        }
                    }



                })
                dropzones.push(myDropzone)
            }
        })
		$('#ClearChecklistQuestionQuestionButton').click(function () {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(''); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(''); 
        });
		
        $('#OpenOrganizationProcessLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingorganizationProcessLookupTableModal.open({ id: auditFinding.organizationProcessId, displayName: auditFinding.organizationProcessOrganizationProcessName }, function (data) {
                _$auditFindingInformationForm.find('input[name=organizationProcessOrganizationProcessName]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=organizationProcessId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationProcessOrganizationProcessNameButton').click(function () {
                _$auditFindingInformationForm.find('input[name=organizationProcessOrganizationProcessName]').val(''); 
                _$auditFindingInformationForm.find('input[name=organizationProcessId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingorganizationUnitLookupTableModal.open({ id: auditFinding.organizationUnitId, displayName: auditFinding.organizationUnitDisplayName }, function (data) {
                _$auditFindingInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$auditFindingInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$auditFindingInformationForm.find('input[name=organizationUnitId]').val(''); 
        });

        $(document).on('click', '.save-button', function (e) {
            debugger;

            e.preventDefault();
            e.stopImmediatePropagation();
            debugger;
            if (!_$auditFindingInformationForm.valid()) {
                         return;
                     }
                     if ($('#AuditFinding_ChecklistQuestionId').prop('required') && $('#AuditFinding_ChecklistQuestionId').val() == '') {
                         abp.message.error(app.localize('{0}IsRequired', app.localize('ChecklistQuestion')));
                         return;
                     }
                     if ($('#AuditFinding_OrganizationProcessId').prop('required') && $('#AuditFinding_OrganizationProcessId').val() == '') {
                         abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationProcess')));
                         return;
                     }
                     if ($('#AuditFinding_OrganizationUnitId').prop('required') && $('#AuditFinding_OrganizationUnitId').val() == '') {
                         abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                         return;
                     }

                   var isReport=  $('#isReportRefresh').val();

            _modalManager.setBusy(true);

            // IMPORTANT: Extract CKEditor content before creating FormData
            // CKEditor doesn't automatically update the textarea, so we must do it manually
            if (CKEDITOR.instances['nCStatement']) {
                var ncStatementContent = CKEDITOR.instances['nCStatement'].getData();
                $('#nCStatement').val(ncStatementContent);
            }

            let Form = new FormData($('form[name=AuditFindingInformationsForm]')[0]);

            dropzones.forEach(dropzone => {
                let { paramName } = dropzone.options
                dropzone.files.forEach((file, i) => {
                    debugger;

                    Form.append(paramName + '[' + i + ']', file)
                })
            })


            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/AuditFindings/UploadFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,

            }).done(function () {
                debugger
                abp.notify.info(app.localize('SavedSuccessfully'));
                $(".isviewFinding").show();
                $("#isviewFinding").show();

                _modalManager.close();

                abp.event.trigger('app.createOrEditAuditFindingModalSaved');
                debugger;
                //if (isReport != 3) {
                //    $.ajax({
                //        type: "POST",
                //        url: abp.appPath + "App/InternalAuditSchedules/GetReport",
                //        dataType: "html",
                //        data: {
                //            auditPlanid: $("#planIdf").val(),
                //            Ischart: 3,
                //            Type: $("#typef").val(),
                //            IsReport: 'false'
                //        },
                //        success: function (data) {
                //            abp.ui.clearBusy();
                //            $("#AuditReport").html("")
                //            $("#AuditReport").html(data)
                //            $("#generatereport").hide();
                //            $("#getsignature").show();
                //            $("#print").show();

                //        }
                //    });
                //}
            }).always(function () {
                _modalManager.setBusy(false);
            });


            
        });
        $(document).on('click', '.delFile', function () {

            var id = this.id;
            var $this = $(this);
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        debugger

                        $.ajax({
                            type: "POST",
                            dataType: 'json',
                            url: abp.appPath + 'App/AuditFindings/DeleteFile',
                            data: { url: id },
                            success: function (response) {
                                debugger;
                                abp.ui.clearBusy();
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                $this.closest('tr').remove();

                            },
                            error: function (e) {
                                abp.ui.clearBusy();

                            }
                        });

                    }
                }
            );
        });


   //     this.save = function () {
   //         if (!_$auditFindingInformationForm.valid()) {
   //             return;
   //         }
   //         if ($('#AuditFinding_ChecklistQuestionId').prop('required') && $('#AuditFinding_ChecklistQuestionId').val() == '') {
   //             abp.message.error(app.localize('{0}IsRequired', app.localize('ChecklistQuestion')));
   //             return;
   //         }
   //         if ($('#AuditFinding_OrganizationProcessId').prop('required') && $('#AuditFinding_OrganizationProcessId').val() == '') {
   //             abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationProcess')));
   //             return;
   //         }
   //         if ($('#AuditFinding_OrganizationUnitId').prop('required') && $('#AuditFinding_OrganizationUnitId').val() == '') {
   //             abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
   //             return;
   //         }
            
   //       var isReport=  $('#isReportRefresh').val();
   //         var auditFinding = _$auditFindingInformationForm.serializeFormToObject();
			
			// _modalManager.setBusy(true);
			// _auditFindingsService.createOrEdit(
			//	auditFinding
			// ).done(function () {
   //              abp.notify.info(app.localize('SavedSuccessfully'));
   //              abp.event.trigger('app.createOrEditAuditFindingModalSaved');

   //              _modalManager.close();
   //              debugger;
   //              if (isReport != 3) {
   //                  $.ajax({
   //                      type: "POST",
   //                      url: abp.appPath + "App/InternalAuditSchedules/GetReport",
   //                      dataType: "html",
   //                      data: {
   //                          auditPlanid: $("#planIdf").val(),
   //                          Ischart: 3,
   //                          Type: $("#typef").val() ,
   //                          IsReport: 'false'
   //              },
   //              success: function (data) {
   //                  abp.ui.clearBusy();
   //                  $("#AuditReport").html("")
   //                  $("#AuditReport").html(data)
   //                  $("#generatereport").hide();
   //                  $("#getsignature").show();
   //                  $("#print").show();

   //              }
   //          });
   //              }
			// }).always(function () {
   //            _modalManager.setBusy(false);
			//});
   //     };
    };
})(jQuery);