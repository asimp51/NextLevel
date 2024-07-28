(function () {
    Dropzone.autoDiscover = false;
    Dropzone.options.myDropzone = false;
    $(function () {
        var _incidentsService = abp.services.app.incidents;

        var _$incidentInformationForm = $('form[name=IncidentInformationsForm]');
        _$incidentInformationForm.validate();

        var _IncidentuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _IncidentincidentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentCategoryLookupTableModal.js',
            modalClass: 'IncidentCategoryLookupTableModal'
        }); var _IncidentincidentSubCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentSubCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentSubCategoryLookupTableModal.js',
            modalClass: 'IncidentSubCategoryLookupTableModal'
        }); var _IncidentincidentAnalysisLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentAnalysisLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentAnalysisLookupTableModal.js',
            modalClass: 'IncidentAnalysisLookupTableModal'
        }); var _IncidentincidentTreatmentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentTreatmentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentTreatmentLookupTableModal.js',
            modalClass: 'IncidentTreatmentLookupTableModal'
        }); var _IncidentorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _IncidentincidentUnsafeConditionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentUnsafeConditionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentUnsafeConditionLookupTableModal.js',
            modalClass: 'IncidentUnsafeConditionLookupTableModal'
        }); var _IncidentincidentUnsafePeopleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentUnsafePeopleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentUnsafePeopleLookupTableModal.js',
            modalClass: 'IncidentUnsafePeopleLookupTableModal'
        }); var _IncidentincidentPreventionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentPreventionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentPreventionLookupTableModal.js',
            modalClass: 'IncidentPreventionLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenUserLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.assignee, displayName: incident.userName }, function (data) {
                _$incidentInformationForm.find('input[name=userName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=assignee]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$incidentInformationForm.find('input[name=userName]').val('');
            _$incidentInformationForm.find('input[name=assignee]').val('');
        });

        $('#OpenIncidentCategoryLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentCategoryLookupTableModal.open({ id: incident.incidentCategoryId, displayName: incident.incidentCategoryCategoryName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentCategoryCategoryName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentCategoryId]').val(data.id);
            });
        });

        $('#ClearIncidentCategoryCategoryNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentCategoryCategoryName]').val('');
            _$incidentInformationForm.find('input[name=incidentCategoryId]').val('');
        });

        if ($("#incidentSubCategoryId").val() == "2") {

        }

        //$("#injuryNatureId,#incidentTreatmentId,#injuryClassificationId,#sex,#userId,#userId1,#ltDesignationId,#organizationUnitId,#assaultDepartmentId,#incidentUnsafeConditionId,#incidentUnsafePeopleId,#incidentPreventionId,#incidentSubCategoryId,#classification,#weatherCondition").select2();

        $('select').select2({
            width: '100%'
            //theme: "bootstrap"
        });
        const dropzones = []

        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                //  var id = $(this).find("a")[1].id;



                //var repeaterItems = $('span[id="increment"]').length;
                //$(this).find("span[id='increment'").text(repeaterItems);
                //var id = $(this).find("a")[1].id;
                //$(this).find("a[id='" + id + "'").attr('id', "0");

                //  $(this).find("a[class='addNote'").val(0);

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                var params = [this];
                var id = $(this).find("a")[1].id;
                var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                var innettext = this.innerText;
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _managementReviewAgendasService.delete({
                                id: id
                            }).done(function () {
                                $(this).slideUp(deleteElement);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(innettext) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(innettext) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                    }
                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                }
                            });
                        }
                    }
                );

            }
        });

        $('#kt_repeater_2').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                //  var id = $(this).find("a")[1].id;



                //var repeaterItems = $('span[id="increment"]').length;
                //$(this).find("span[id='increment'").text(repeaterItems);
                //var id = $(this).find("a")[1].id;
                //$(this).find("a[id='" + id + "'").attr('id', "0");

                //  $(this).find("a[class='addNote'").val(0);

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                var params = [this];
                var id = $(this).find("a")[1].id;
                var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                var innettext = this.innerText;
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _managementReviewAgendasService.delete({
                                id: id
                            }).done(function () {
                                $(this).slideUp(deleteElement);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(innettext) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(innettext) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                    }
                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                }
                            });
                        }
                    }
                );

            }
        });

        $('#kt_repeater_3').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                //  var id = $(this).find("a")[1].id;



                //var repeaterItems = $('span[id="increment"]').length;
                //$(this).find("span[id='increment'").text(repeaterItems);
                //var id = $(this).find("a")[1].id;
                //$(this).find("a[id='" + id + "'").attr('id', "0");

                //  $(this).find("a[class='addNote'").val(0);

                $(this).slideDown();

                $(this).find('.select2-container').remove();
                $(this).find('select').select2({
                    width: '100%',
                });

                ////$(this).find('.select2').removeClass('select2-hidden-accessible');
                ////$(this).find('.select2-container').remove();
                //$(this).find('.select2').select2();
                //$(this).find('.select2-employee').select2();
            },

            hide: function (deleteElement) {

                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            $(this).slideUp(deleteElement);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        }
                    }
                );

            },
            //ready: function () {
            //    // Init select
            //    //$('.select2').select2();
            //    //$('.select2-employee').select2();

            //    // Init flatpickr

            //}
        });

        $('#OpenIncidentSubCategoryLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentSubCategoryLookupTableModal.open({ id: incident.incidentSubCategoryId, displayName: incident.incidentSubCategoryName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentSubCategoryName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentSubCategoryId]').val(data.id);
            });
        });

        $('#ClearIncidentSubCategoryNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentSubCategoryName]').val('');
            _$incidentInformationForm.find('input[name=incidentSubCategoryId]').val('');
        });

        $('#OpenUser2LookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.reportedById, displayName: incident.userName2 }, function (data) {
                _$incidentInformationForm.find('input[name=userName2]').val(data.displayName);
                _$incidentInformationForm.find('input[name=reportedById]').val(data.id);
            });
        });

        $('#ClearUserName2Button').click(function () {
            _$incidentInformationForm.find('input[name=userName2]').val('');
            _$incidentInformationForm.find('input[name=reportedById]').val('');
        });

        $('#OpenUser3LookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.employeeId, displayName: incident.userName3 }, function (data) {
                _$incidentInformationForm.find('input[name=userName3]').val(data.displayName);
                _$incidentInformationForm.find('input[name=employeeId]').val(data.id);
            });
        });

        $('#ClearUserName3Button').click(function () {
            _$incidentInformationForm.find('input[name=userName3]').val('');
            _$incidentInformationForm.find('input[name=employeeId]').val('');
        });

        $('#OpenIncidentAnalysisLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentAnalysisLookupTableModal.open({ id: incident.incidentAnalysisId, displayName: incident.incidentAnalysisName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentAnalysisName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentAnalysisId]').val(data.id);
            });
        });

        $('#ClearIncidentAnalysisNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentAnalysisName]').val('');
            _$incidentInformationForm.find('input[name=incidentAnalysisId]').val('');
        });

        $('#OpenIncidentTreatmentLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentTreatmentLookupTableModal.open({ id: incident.incidentTreatmentId, displayName: incident.incidentTreatmentName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentTreatmentName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentTreatmentId]').val(data.id);
            });
        });

        $('#ClearIncidentTreatmentNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentTreatmentName]').val('');
            _$incidentInformationForm.find('input[name=incidentTreatmentId]').val('');
        });

        $('#OpenUser4LookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.assaultUserId, displayName: incident.userName4 }, function (data) {
                _$incidentInformationForm.find('input[name=userName4]').val(data.displayName);
                _$incidentInformationForm.find('input[name=assaultUserId]').val(data.id);
            });
        });

        $('#ClearUserName4Button').click(function () {
            _$incidentInformationForm.find('input[name=userName4]').val('');
            _$incidentInformationForm.find('input[name=assaultUserId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentorganizationUnitLookupTableModal.open({ id: incident.assaultDepartmentId, displayName: incident.organizationUnitDisplayName }, function (data) {
                _$incidentInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=assaultDepartmentId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$incidentInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$incidentInformationForm.find('input[name=assaultDepartmentId]').val('');
        });

        $('#OpenIncidentUnsafeConditionLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentUnsafeConditionLookupTableModal.open({ id: incident.incidentUnsafeConditionId, displayName: incident.incidentUnsafeConditionName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentUnsafeConditionName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentUnsafeConditionId]').val(data.id);
            });
        });

        $('#ClearIncidentUnsafeConditionNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentUnsafeConditionName]').val('');
            _$incidentInformationForm.find('input[name=incidentUnsafeConditionId]').val('');
        });

        $('#OpenIncidentUnsafePeopleLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentUnsafePeopleLookupTableModal.open({ id: incident.incidentUnsafePeopleId, displayName: incident.incidentUnsafePeopleName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentUnsafePeopleName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentUnsafePeopleId]').val(data.id);
            });
        });

        $('#ClearIncidentUnsafePeopleNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentUnsafePeopleName]').val('');
            _$incidentInformationForm.find('input[name=incidentUnsafePeopleId]').val('');
        });

        $('#OpenIncidentPreventionLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentPreventionLookupTableModal.open({ id: incident.incidentPreventionId, displayName: incident.incidentPreventionName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentPreventionName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentPreventionId]').val(data.id);
            });
        });

        $('#ClearIncidentPreventionNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentPreventionName]').val('');
            _$incidentInformationForm.find('input[name=incidentPreventionId]').val('');
        });

        $('input:radio[name="incidentNotified"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#IncidentNotifiedName").show();
            }
            else {
                $("#IncidentNotifiedName").hide();
            }


        });
        $('input:radio[name="observationWitness"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#obsWitness").show();
            }
            else {
                $("#obsWitness").hide();
            }


        });
        $('input:checkbox[name="incidentharm"]').on('change', function (e) {
            var testval = $('input[type=checkbox][name=incidentharm]:checked').map(function () {
                return this.value;
            }).get().join(",");
            if (testval.indexOf('2') != -1 || testval.indexOf('3') != -1) {
                $("#injuryDetail").show();
            }
            else {
                $("#injuryDetail").hide();

            }



        });
        $('input:radio[name="incidentAnyWitness"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#IncidentWitnessName").show();
            }
            else {
                $("#IncidentWitnessName").hide();
            }


        });

        $('#incidentSubCategoryId').on('change', function (e) {
            var id = this.value;
            if (id == 10) {
                $("#Assaultdiv").show();
                $("#Transportationdiv").hide();
                $("#AllAccident").hide();
                $("#AllAccidentdiv").hide();


            }
            else if (id == 3) {
                $("#Transportationdiv").show();
                $("#Assaultdiv").hide();
                $("#AllAccident").hide();
                $("#AllAccidentdiv").hide();

            }
            else {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                $("#AllAccidentdiv").show();

            }


        });

        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState

        });

        $('input:checkbox[name="incidentAnyWitness"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#IncidentWitnessName").show();
            }
            else {
                $("#IncidentWitnessName").hide();
            }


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



        $('.dropzone').each(function (i, el) {
            const name = 'g_' + $(el).data('field')
            var myDropzone = new Dropzone(el, {
                url: "/App/Incidents/AddFile",
                autoProcessQueue: false,
                uploadMultiple: true,
                parallelUploads: 10,
                maxFiles: 10,
                paramName: name,
                addRemoveLinks: true,
                init: function () {
                    var thisDropzone = this;

                    //Call the action method to load the images from the server
                    if ($("#id").val() != "") {
                        $.getJSON(abp.appPath + "App/CorrectiveActions/GetAttachments/?id=" + $("#id").val()).done(function (data) {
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
        })

        function save(successCallback) {
            if (!_$incidentInformationForm.valid()) {
                return;
            }
            //if ($('#Incident_Assignee').prop('required') && $('#Incident_Assignee').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
            //if ($('#Incident_IncidentCategoryId').prop('required') && $('#Incident_IncidentCategoryId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentCategory')));
            //    return;
            //}
            //if ($('#Incident_IncidentSubCategoryId').prop('required') && $('#Incident_IncidentSubCategoryId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentSubCategory')));
            //    return;
            //}
            //if ($('#Incident_ReportedById').prop('required') && $('#Incident_ReportedById').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
            //if ($('#Incident_EmployeeId').prop('required') && $('#Incident_EmployeeId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
            //if ($('#Incident_IncidentAnalysisId').prop('required') && $('#Incident_IncidentAnalysisId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentAnalysis')));
            //    return;
            //}
            //if ($('#Incident_IncidentTreatmentId').prop('required') && $('#Incident_IncidentTreatmentId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentTreatment')));
            //    return;
            //}
            //if ($('#Incident_AssaultUserId').prop('required') && $('#Incident_AssaultUserId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
            //if ($('#Incident_AssaultDepartmentId').prop('required') && $('#Incident_AssaultDepartmentId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
            //    return;
            //}
            //if ($('#Incident_IncidentUnsafeConditionId').prop('required') && $('#Incident_IncidentUnsafeConditionId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentUnsafeCondition')));
            //    return;
            //}
            //if ($('#Incident_IncidentUnsafePeopleId').prop('required') && $('#Incident_IncidentUnsafePeopleId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentUnsafePeople')));
            //    return;
            //}
            //if ($('#Incident_IncidentPreventionId').prop('required') && $('#Incident_IncidentPreventionId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentPrevention')));
            //    return;
            //}

            var incident = _$incidentInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _incidentsService.createOrEdit(
                incident
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditIncidentModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        $("#IncidentInformationsForm").submit(function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            debugger;
            if (!_$incidentInformationForm.valid()) {
                return;
            }
            var incident = _$incidentInformationForm.serializeFormToObject();

            //var incidentharm = [];
            //var UnsafeWorkplaces = [];
            //var UnsafePractices = [];
            //var IncidentCollaborations = [];

            //$("input:checkbox[name=incidentharm]:checked").each(function () {

            //    incidentharm.push(this.value);

            //});
            //$("input:checkbox[name=incidentharm]:checked").each(function () {

            //    incidentharm.push(this.value);

            //});
            //$("input:checkbox[name=injurypart]:checked").each(function () {

            //    for (i in incident.Repeated) {
            //    var json = {};
            //        json["userId"] = incident.Repeated[i].userId || '';
            //        json["sex"] = incident.Repeated[i].sex || '';
            //        json["age"] = incident.Repeated[i].age || '';
            //        json["organizationUnitId"] = incident.Repeated[i].organizationUnitId || '';
            //        json["ltDesignationId"] = incident.Repeated[i].ltDesignationId || '';
            //        json["organizationname"] = incident.Repeated[i].organizationname || '';
            //        json["description"] = incident.Repeated[i].description || '';

            //    ChecklistMasters.push(json);
            //    ChecklistSubClause = [];

            //    for (j in checklistDetail.Repeated0[i].Repeated1) {
            //        var json1 = {};
            //        json1["SubClause"] = checklistDetail.Repeated0[i].Repeated1[j].ClauseNo || '';
            //        ChecklistSubClause.push(json1);
            //        ChecklistMasters[i].ChecklistSubClauses = ChecklistSubClause;
            //        ChecklistQuestion = [];

            //    }
            //}

            //});
            debugger;
            abp.ui.setBusy();

            let Form = new FormData($('form[name=IncidentInformationsForm]')[0]);

            dropzones.forEach(dropzone => {
                let { paramName } = dropzone.options
                dropzone.files.forEach((file, i) => {
                    debugger;

                    Form.append(paramName + '[' + i + ']', file)
                })
            })


            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/AddFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,

            }).done(function () {
                debugger;

                abp.notify.info(app.localize('SavedSuccessfully'));
                window.location = "/App/CorrectiveActions";
            }).always(function () {
                abp.ui.clearBusy();
            });

            //var options = {
            //    //beforeSerialize: function ($form, options) {

            //    //},
            //    beforeSubmit: function (formData, jqForm, options) {
            //        // formData is an array; here we use $.param to convert it to a string to display it 
            //        // but the form plugin does this for you automatically when it submits the data 
            //        debugger;

            //        var queryString = $.param(formData);

            //        // jqForm is a jQuery object encapsulating the form element.  To access the 
            //        // DOM element for the form do this: 
            //        // var formElement = jqForm[0]; 
            //        alert('About to submit: \n\n' + queryString);

            //        //$.each(documentManagement, function (key, el) {
            //        //    formData.append(key, el);
            //        //});

            //        //var documentManagement = _$documentManagementInformationForm.serializeFormToObject();
            //        //$.each(documentManagement, function (key, el) {
            //        //    formData.append(key, el);
            //        //});

            //        // here we could return false to prevent the form from being submitted; 
            //        // returning anything other than false will allow the form submit to continue 
            //        return true;
            //    },  // pre-submit callback 
            //    data: { obj: documentManagement, Form: Form },
            //    datatype: 'Json',
            //    success: function (responseText, statusText, xhr, $form) {
            //        // for normal html responses, the first argument to the success callback 
            //        // is the XMLHttpRequest object's responseText property 

            //        // if the ajaxSubmit method was passed an Options Object with the dataType 
            //        // property set to 'xml' then the first argument to the success callback 
            //        // is the XMLHttpRequest object's responseXML property 

            //        // if the ajaxSubmit method was passed an Options Object with the dataType 
            //        // property set to 'json' then the first argument to the success callback 
            //        // is the json data object returned by the server 

            //        abp.notify.info(app.localize('SavedSuccessfully'));
            //    }  
            //     }; 
            //    // wrap it in a jQuery object and then invoke ajaxSubmit
            //$(this).ajaxSubmit(options);

            // !!! Important !!!
            // always return false to prevent standard browser submit and page navigation
            return false;
        });



        function clearForm() {
            _$incidentInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/Incidents";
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