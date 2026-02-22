(function () {
    Dropzone.autoDiscover = false;
    Dropzone.options.myDropzone = false;
    $(function () {
        var _incidentsService = abp.services.app.incidents;
        var _todolistsService = abp.services.app.todolists;
        var _incidentInjuriesService = abp.services.app.incidentInjuries;
        var _incidentVehiclesService = abp.services.app.incidentVehicles;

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
        SubCategoryShowHide();

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L LT'
        });
        $('#kt_repeater_3').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                var url = window.location.href;
                var id = $(this).find(".del").attr("id", "");

                if (!isLastSegmentDigit(url)) {
                    var repeaterItems = $("div[data-repeater-item] > div.ir").length;
                    el = Math.random();

                    $(this).find("input*[id*='Project_AccessType1']").attr('id', "Project_AccessType1" + (el + repeaterItems));
                    $(this).find("label*[for*='Project_AccessType1']").attr('for', "Project_AccessType1" + (el + repeaterItems));
                    $(this).find("input*[id*='Project_AccessType2']").attr('id', "Project_AccessType2" + (el + repeaterItems));
                    $(this).find("label*[for*='Project_AccessType2']").attr('for', "Project_AccessType2" + (el + repeaterItems));
                    $(this).find("textarea*[name*='BodyPartName']").attr('id', "BodyPartName" + repeaterItems);
                    $(this).find("input*[name*='injurypart']").attr('id', "InjuryCL" + repeaterItems);
                    $(this).find("div*[class*='Id']").attr('id', "injurydiv" + repeaterItems);

                    //var repeaterItems = $('span[id="increment"]').length;
                    //$(this).find("span[id='increment'").text(repeaterItems);
                    //var id = $(this).find("a")[1].id;
                    //$(this).find("a[id='" + id + "'").attr('id', "0");

                    //  $(this).find("a[class='addNote'").val(0);

                    $(this).slideDown();

                    $(this).find(".deprt").attr("id", "OrganizationUnitId" + repeaterItems)

                    $(this).find(".injuryN").attr("id", "injuryNatureId" + repeaterItems)
                    $(this).find(".injuryT").attr("id", "incidentTreatmentId" + repeaterItems)
                    $(this).find(".injuryC").attr("id", "injuryClassificationId" + repeaterItems)

                    initializeDropDownTree0(document.getElementById($(this).find(".deprt").attr("id")));

                    initializeDropDownTree(document.getElementById($(this).find(".injuryN").attr("id")));
                    initializeDropDownTree1(document.getElementById($(this).find(".injuryT").attr("id")));
                    initializeDropDownTree2(document.getElementById($(this).find(".injuryC").attr("id")));

                }
                else {
                    var repeaterItems = $("div[data-repeater-item] > div.ir").length - 1;
                    el = Math.random();

                    $(this).find("input*[id*='Project_AccessType1']").attr('id', "Project_AccessType1" + (el + repeaterItems));
                    $(this).find("label*[for*='Project_AccessType1']").attr('for', "Project_AccessType1" + (el + repeaterItems));
                    $(this).find("input*[id*='Project_AccessType2']").attr('id', "Project_AccessType2" + (el + repeaterItems));
                    $(this).find("label*[for*='Project_AccessType2']").attr('for', "Project_AccessType2" + (el + repeaterItems));
                    $(this).find("textarea*[name*='BodyPartName']").attr('id', "BodyPartName" + repeaterItems);
                    $(this).find("input*[name*='injurypart']").attr('id', "InjuryCL" + repeaterItems);
                    $(this).find("div*[class*='Id']").attr('id', "injurydiv" + repeaterItems);

                    //var repeaterItems = $('span[id="increment"]').length;
                    //$(this).find("span[id='increment'").text(repeaterItems);
                    //var id = $(this).find("a")[1].id;
                    //$(this).find("a[id='" + id + "'").attr('id', "0");

                    //  $(this).find("a[class='addNote'").val(0);

                    $(this).slideDown();

                    $(this).find(".deprt").attr("id", "OrganizationUnitId" + (el + repeaterItems))

                    $(this).find(".injuryN").attr("id", "injuryNatureId" + (el + repeaterItems))
                    $(this).find(".injuryT").attr("id", "incidentTreatmentId" + (el + repeaterItems))
                    $(this).find(".injuryC").attr("id", "injuryClassificationId" + (el + repeaterItems))



                    initializeDropDownTree0(document.getElementById($(this).find(".deprt").attr("id")));

                    initializeDropDownTree(document.getElementById($(this).find(".injuryN").attr("id")));
                    initializeDropDownTree1(document.getElementById($(this).find(".injuryT").attr("id")));
                    initializeDropDownTree2(document.getElementById($(this).find(".injuryC").attr("id")));
                }
            },

            hide: function (deleteElement) {
                debugger
                var id = $(this).find(".del")[0].id;
                if (id != "") {
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _incidentInjuriesService.delete({
                                    id: id
                                }).done(function () {
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    $(this).slideUp(deleteElement);

                                });
                            }
                        }

                    );
                }
                else {
                    $(this).slideUp(deleteElement);

                }

            },
            ready: function () {
                debugger

                var url = window.location.href;
                if (!isLastSegmentDigit(url)) {
                    initializeDropDownTree0("#OrganizationUnitId");
                    initializeDropDownTree("#injuryNatureId");

                    initializeDropDownTree1("#incidentTreatmentId");
                    initializeDropDownTree2("#injuryClassificationId");
                }

            }
        });
        $("#organizationUnit,#organizationUnitId,#UnsafePractices,#Prevention,#incidentUnsafeConditionId,#UnsafeWorkplaces,#incidentUnsafePeopleId,#assaultDepartmentId,#incidentPreventionId,#incidentSubCategoryId,#classification,#weatherCondition").select2();

        $("#Incident_IncidentNotifiedName,#Incident_IncidentWitnessName,#IncidentResponce_WhoNoified,#Incident_ObservationInvolved,#Incident_ObservationWintnessName,#Incident_ObservationCommunicatedTo").select2({
            tags: true,
            tokenSeparators: [','],
            createTag: function (params) {
                var term = params.term;
                debugger;
                var $element = $(this.$element); // Get the current Select2 element 
                var elementId = $element.attr('id'); // Get the ID of the Select2 element
                // Check if the term contains an '@' symbol  
                if (term.indexOf('@') !== -1) {
                    // Remove the '@' symbol from the term  
                    var cleanTerm = term.replace('@', '');

                    // Get the select2 element's ID 
                    // Check if the term already exists in the options of the current select2 element
                    var exists = false;
                    $("#" + elementId + " option").each(function () {
                        if ($.trim($(this).text()) === cleanTerm) {
                            exists = true; return false; // Exit the loop
                        }
                    }); // Return null if the term already exists to avoid duplication 
                    if (exists) { return null; }
                    // Return the cleaned term as the new tag  
                    return {
                        id: cleanTerm,
                        text: cleanTerm
                    };
                }

                // Return null to disable tag creation if '@' is not present  
                return null;
            }

        });

        // apply condition if it is submited then dont get location
        debugger;
        if (isSubmitMap)
            initMap();
        else
            getLocation();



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


        //$('select').select2({
        //    width: '100%'
        //    //theme: "bootstrap"
        //});
        const dropzones = []


        function isLastSegmentDigit(url) {
            var pattern = /\/(\d+)$/;
            // Regular expression to match a trailing digit after a slash 
            return pattern.test(url);
        }
        $('#kt_repeater_10').repeater({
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
                var id = $(this).find(".del").attr("id", "");



                //var repeaterItems = $('span[id="increment"]').length;
                //$(this).find("span[id='increment'").text(repeaterItems);
                //var id = $(this).find("a")[1].id;
                //$(this).find("a[id='" + id + "'").attr('id', "0");

                //  $(this).find("a[class='addNote'").val(0);

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                var params = [this];
                var id = $(this).find(".del")[0].id;
                if (id != "") {
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _incidentVehiclesService.delete({
                                    id: id
                                }).done(function () {
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    $(this).slideUp(deleteElement);

                                });
                            }
                        }

                    );
                }
                else {
                    $(this).slideUp(deleteElement);

                }

            }
        });

        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {

                $(this).slideDown();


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

        });


        //function initializeDropDownTree(element) {
        //    debugger
        //    console.log('Initializing DropDownTree for element:', element);
        //    console.log('Data source:', dataSource);
        //    var dropdownList = new ej.dropdowns.MultiSelect({
        //        dataSource: dataSource,
        //        fields: { text: 'DisplayName', value: 'Id' },
        //        placeholder: 'Select please',
        //    });


        //    dropdownList.appendTo(element);



        //}
        //function initializeDropDownTree1(element) {
        //    debugger
        //    console.log('Initializing DropDownTree for element:', element);
        //    console.log('Data source:', dataSource);


        //    var multiSelect = new ej.dropdowns.MultiSelect({
        //        dataSource: dataSource1,
        //        fields: { text: 'DisplayName', value: 'Id' },
        //        placeholder: 'Select please',
        //    });
        //    multiSelect.appendTo(element);



        //}
        //function initializeDropDownTree2(element) {
        //    debugger
        //    console.log('Initializing DropDownTree for element:', element);
        //    console.log('Data source:', dataSource);


        //    var multiSelect = new ej.dropdowns.DropDownList({
        //        dataSource: dataSource2,
        //        fields: { text: 'DisplayName', value: 'Id' },
        //        placeholder: 'Select please',
        //    });
        //    multiSelect.appendTo(element);

        //}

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
                            url: abp.appPath + 'App/Incidents/DeleteFile',
                            data: { url: id },
                            success: function (response) {
                                debugger;
                                abp.ui.clearBusy();
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                // Remove the file item (works for both old table rows and new file-item structure)
                                var $fileItem = $this.closest('tr').length > 0 ? $this.closest('tr') : $this.closest('.file-item');
                                $fileItem.remove();
                                // Refresh document vault after successful deletion
                                refreshDocumentVault();
                            },
                            error: function (e) {
                                abp.ui.clearBusy();

                            }
                        });

                    }
                }
            );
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
        var editor = CKEDITOR.replace("Incident_WhatHappend", { height: 250 });

        var editor = CKEDITOR.replace("Incident_PositionEvidence", { height: 150 });
        var editor = CKEDITOR.replace("Incident_PartEvidence", { height: 150 });
        var editor = CKEDITOR.replace("Incident_PaperEvidence", { height: 150 });
        //var editor = CKEDITOR.replace("Incident_WhatHappend", { height: 150 });



        // Function to remove duplicates from select options 
        function removeDuplicates(selectElement) {
            debugger;
            var selectedOptions = []; $(selectElement).find('option').each(function () {
                var optionText = $.trim($(this).text()).toLowerCase(); if (selectedOptions.indexOf(optionText) > -1) {
                    $(this).remove(); // Remove the duplicate option 
                } else {
                    selectedOptions.push(optionText); // Add to the list of selected options 
                }
            });
        } // Initial removal of duplicates in all select2 elements 
        $("#Incident_IncidentNotifiedName,#Incident_IncidentWitnessName,#IncidentResponce_WhoNoified,#Incident_ObservationInvolved,#Incident_ObservationWintnessName").on("select2:select", function (e) {
            removeDuplicates(this);
        });

        //$("#Incident_IncidentNotifiedName,#Incident_IncidentWitnessName,#IncidentResponce_WhoNoified,#Incident_ObservationInvolved,#Incident_ObservationWintnessName").on("select2:select", function (e) {
        //    var $select = $(this);
        //    var selectedText = $.trim(e.params.data.text).toLowerCase();

        //    // Get all selected options and check for duplicates
        //    var selectedOptions = $select.select2('data').map(function (item) {
        //        return $.trim(item.text).toLowerCase();
        //    });

        //    if (selectedOptions.filter(function (option) { return option === selectedText; }).length > 1) {
        //        // If the selected option is a duplicate, remove the new duplicate
        //        $select.find('option').filter(function () {
        //            return $.trim($(this).text()).toLowerCase() === selectedText && !$(this).prop("selected");
        //        }).remove();

        //        // Ensure only one instance is selected
        //        $select.find('option').each(function () {
        //            if ($.trim($(this).text()).toLowerCase() === selectedText) {
        //                $(this).prop("selected", true); // Select the existing option
        //                return false; // Exit the loop
        //            }
        //        });

        //        $select.trigger("change"); // Trigger change event to update Select2
        //    }
        //});


        debugger;
        // Add pre-selected tags to Select2
        if (preselectedNTags != null) {
            preselectedNTags.forEach(function (tag) {
                var option = new Option(tag, tag, true, true);
                $('#Incident_IncidentNotifiedName').append(option).trigger('change');
            });
        }
        if (preselectedWTags != null) {
            preselectedWTags.forEach(function (tag) {
                var option = new Option(tag, tag, true, true);
                $('#Incident_IncidentWitnessName').append(option).trigger('change');
            });
        }

        if (preselectedWNTags != null) {
            preselectedWNTags.forEach(function (tag) {
                var option = new Option(tag, tag, true, true);
                $('#IncidentResponce_WhoNoified').append(option).trigger('change');
            });
        }

        if (preselectedOITags != null) {
            preselectedOITags.forEach(function (tag) {
                var option = new Option(tag, tag, true, true);
                $('#Incident_ObservationInvolved').append(option).trigger('change');
            });
        }

        if (preselectedOWTags != null) {
            preselectedOWTags.forEach(function (tag) {
                var option = new Option(tag, tag, true, true);
                $('#Incident_ObservationWintnessName').append(option).trigger('change');
            });
        }

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FiveWhies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FiveWhies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditFiveWhyModal'
        });


        //var _createOrEditModal10 = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/IncidentEstimators/CreateOrEditModal',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentEstimators/_CreateOrEditModal.js',
        //    modalClass: 'CreateOrEditIncidentEstimatorModal'
        //});

        //$('input:radio[name="rca"]').on('change', function (e) {
        //    e.stopImmediatePropagation();
        //    debugger;
        //    var id = this.value;
        //    if (id == 1) {
        //        _createOrEditModal.open({ Type: id });
        //    }

        //});

        $('input:radio[name="reportable"]').on('change', function (e) {
            var id = this.value;
            var category = $("#IncidentCategoryId").val();
            if (id == 1 && category != "3") {
                $("#QHSEDetails").show();

            }

            else {
                $("#QHSEDetails").hide();
            }


        });


        $('input:radio[name="Incident_IsSafe"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#UnsafeConditionId").show();
                $("#UnsafePeopleId").hide();

            }
            else if (id == 2) {
                $("#UnsafeConditionId").hide();
                $("#UnsafePeopleId").show();
            }
            else {
                $("#UnsafeConditionId").show();
                $("#UnsafePeopleId").show();
            }


        });

        $('.viewRCA').click(function () {
            var id = this.id;

            _createOrEditModal.open({ id: id, Type: 1 });


        });
        $(document).on('click', ".mynode", function () {
            debugger;
            var Id = $(this).data("myid");
            _createOrEditModal.open({ id: Id, Type: 1 });


        });

        $('#js_demo_accordion-3h').on('shown.bs.collapse', function () {
            if ($("#FiveId").val() != "") {
                abp.ui.setBusy('#RCADiv');
                debugger
                $.ajax({
                    url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                    type: 'POST',
                    datatype: 'html',
                    async: false,
                    data: { id: $("#FiveId").val(), Type: 1 },
                    success: function (data) {
                        debugger
                        abp.ui.clearBusy('#RCADiv');

                        $("#WhysTables").html("");
                        $("#WhysTables").html(data);
                    }

                });

            }
        });

        $(".rcaMethod").click(function (event) {
            event.stopImmediatePropagation();

            _createOrEditModal.open({ Type: 1 });


        });
        $('.downloadRCA').click(function () {
            html2canvas(document.querySelector("#WhysTables"), {
                height: window.outerHeight + window.innerHeight,
                windowHeight: window.outerHeight + window.innerHeight,
                scrollY: -window.scrollY
            }).then(canvas => {
                var base64 = canvas.toDataURL('image/png');
                var a = document.createElement('a');
                // toDataURL defaults to png, so we need to request a jpeg, then convert for file download.
                a.href = canvas.toDataURL("image/png").replace("image/png", "image/octet-stream");
                a.download = 'RCA.png';
                a.click();
                //_internalAuditSchedulesService.createOrEdit(
                //    Id = $("#reportAuditId").val(),
                //    Status = 7


                //).done(function () {


            });
        });

        $('input:checkbox[name="isSubmit"]').on('change', function (e) {
            if (this.checked) {
                $("#Save-incident").text("Submit");
            }
            else {
                $("#Save-incident").text("Save");
            }


        });
        $('input:checkbox[name="isCompleted"]').on('change', function (e) {
            _id = $(this);
            if (this.checked) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            $("#Incident_Status").val(4);

                            $("#IncidentInformationsForm").submit();

                        }
                        else {
                            debugger
                            _id.prop("checked", false);
                        }
                    }
                );


            }
            else {
                $("Status").val(3);
            }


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

        $('input:radio[name="priorIncident"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#priorIncidentName").show();
            }
            else {
                $("#priorIncidentName").hide();
            }


        });

        $('input:radio[name="incidentCondition"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#incidentConditionName").show();
            }
            else {
                $("#incidentConditionName").hide();
            }


        });

        $('input:radio[name="policeCalled"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#PoliceDescription").show();
            }
            else {
                $("#PoliceDescription").hide();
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

        $('input:radio[name="observationCommunicated"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#obsCom").show();
            }
            else {
                $("#obsCom").hide();
            }


        });
        $('input:checkbox[name="incidentharm"]').on('change', function (e) {
            debugger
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

        //$('#form').data('serialize', $('#form').serialize()); // On load save form current state

        //$(window).bind('beforeunload', function (e) {
        //    if ($('#form').serialize() != $('#form').data('serialize')) return true;
        //    else e = null; // i.e; if form state change show warning box, else don't show it.
        //});
        $('input:radio[name="investigationRequired"]').on('change', function (e) {
            debugger
            var id = this.value;
            if (id == 1) {
                $("#Incident_Status").val(3);
                $("#rca").hide();

            }
            else {
                $("#Incident_Status").val(2);
                $("#rca").show();
            }


        });


        $('input:radio[name="rca"]').on('change', function (e) {
            debugger
            var id = this.value;
            if (id == 1) {
                $("#RCADiv").show();

            }
            else {
                $("#RCADiv").hide();
            }


        });


        $('input:radio[name="isSafe"]').on('change', function (e) {
            debugger
            var id = this.value;
            if (id == 2) {
                $("#UnsafeConditionId").show();
                $("#UnsafePeopleId").hide();
            }
            else if (id == 1) {
                $("#UnsafePeopleId").show();
                $("#UnsafeConditionId").hide();
            }
            else {
                $("#UnsafePeopleId").show();
                $("#UnsafeConditionId").show();
            }

        });

        function SubCategoryShowHide() {
            debugger;
            var id = $("#incidentSubCategoryId option:selected").text();
            if (id == "Assault or workplace violence") {
                $("#Assaultdiv").show();
                $("#Transportationdiv").hide();
                $("#AllAccident").hide();
                /*   $("#AllAccidentdiv").hide();*/
                $("#EquipmentLabel").text("Perpetrator Details");
                $("#SafetyMeasuresLabel").text("Security Measures in Place");


            }
            else if (id == "Transportation and vehicle-related accident") {
                $("#Transportationdiv").show();
                $("#Assaultdiv").hide();
                $("#AllAccident").show();
                /* $("#AllAccidentdiv").hide();*/
                $("#EquipmentLabel").text();
                $("#SafetyMeasuresLabel").text();

            }
            else if (id == "Struck by moving machinery") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /* $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Machine Involved");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");

            }
            else if (id == "Falling object accident") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*   $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Object Details");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");

            }
            else if (id == "Structural collapse") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*   $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Structure Details");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");

            }
            else if (id == "Machine entanglement") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Machine Involved");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Electrical accident (shock, burn, electrocution)") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Electrical Source");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Confined space accident (slip, trip, fall, suffocation, fire, explosion)") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Confined Space Details");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Fire incident/ Explosion") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Cause of Fire/Explosion");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Oil/ Gas/ Chemical spill and leakage") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*     $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Substance Details");
                $("#SafetyMeasuresLabel").text("Containment Measures in Place");
            }
            else if (id == "Major release of hazardous substance") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*    $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Substance Details");
                $("#SafetyMeasuresLabel").text("Containment Measures in Place");
            }
            else if (id == "Other (not calssified elsewhere)") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Immediate Actions Taken");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text();
                $("#SafetyMeasuresLabel").text();
            }

        }

        $('#incidentSubCategoryId').on('change', function (e) {
            debugger
            var id = $("#incidentSubCategoryId option:selected").text();
            if (id == "Assault or workplace violence") {
                $("#Assaultdiv").show();
                $("#Transportationdiv").hide();
                $("#AllAccident").hide();
                /*  $("#AllAccidentdiv").hide();*/
                $("#EquipmentLabel").text("Perpetrator Details");
                $("#SafetyMeasuresLabel").text("Security Measures in Place");


            }
            else if (id == "Transportation and vehicle-related accident") {
                $("#Transportationdiv").show();
                $("#Assaultdiv").hide();
                $("#AllAccident").hide();
                /*  $("#AllAccidentdiv").hide();*/
                $("#EquipmentLabel").text();
                $("#SafetyMeasuresLabel").text();

            }
            else if (id == "Struck by moving machinery") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Machine Involved");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");

            }
            else if (id == "Falling object accident") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Object Details");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");

            }
            else if (id == "Structural collapse") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Structure Details");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");

            }
            else if (id == "Machine entanglement") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Machine Involved");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Electrical accident (shock, burn, electrocution)") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Electrical Source");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Confined space accident (slip, trip, fall, suffocation, fire, explosion)") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*   $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Confined Space Details");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Fire incident/ Explosion") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Cause of Fire/Explosion");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else if (id == "Oil/ Gas/ Chemical spill and leakage") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Substance Details");
                $("#SafetyMeasuresLabel").text("Containment Measures in Place");
            }
            else if (id == "Major release of hazardous substance") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /* $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Substance Details");
                $("#SafetyMeasuresLabel").text("Containment Measures in Place");
            }
            else if (id == "Other (not calssified elsewhere)") {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text("Immediate Actions Taken");
                $("#SafetyMeasuresLabel").text("Safety Measures in Place");
            }
            else {
                $("#Assaultdiv").hide();
                $("#Transportationdiv").hide();
                $("#AllAccident").show();
                /*  $("#AllAccidentdiv").show();*/
                $("#EquipmentLabel").text();
                $("#SafetyMeasuresLabel").text();
            }


        });

        //$(".select2-employee").select2({
        //    templateResult: formatState,
        //    templateSelection: formatState

        //});

        $('input:checkbox[name="incidentAnyWitness"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#IncidentWitnessName").show();
            }
            else {
                $("#IncidentWitnessName").hide();
            }


        });
        $(document).on("click", ".ctrl", function (e) {
            //$('input:radio[name="isInternal"]').on('change', function (e) {
            debugger;

            var closetDiv = $(this).closest(".ir")

            var id = this.value;
            if (id == 1) {
                //  closetDiv.find(".internaluser").show();
                closetDiv.find(".internaluser1").show();

                closetDiv.find(".externalOrg").hide();
                closetDiv.find(".externalDes").hide();
            }
            else {
                closetDiv.find(".internaluser1").hide();
                closetDiv.find(".externalOrg").show();
                closetDiv.find(".externalDes").show();

            }


        });

        $(document).on("click", ".InjuryCL", function (e) {
            //$('input:radio[name="isInternal"]').on('change', function (e) {
            debugger;
            let checkedBodyParts = [];
            let numebr;
            let parentnumebr;

            let id = $(this).attr('id');

            // Use a regular expression to extract the number  
            let match = id.match(/\d+$/);
            if (match) {
                number = match[0];
                console.log('Extracted number:', number);
            }
            // Find the closest parent div with an ID that starts with 'injurydiv'  
            let parentDiv = $(this).closest('div[class*="Id"]').attr('id');
            let match1 = parentDiv.match(/\d+$/);
            if (match1) {
                parentnumebr = match[0];
                console.log('Extracted number:', number);
            }
            if (parentnumebr == number) {
                $('#' + id + ':checked').each(function () {

                    checkedBodyParts.push($(this).data("name"));
                    let commaSeparatedValues = checkedBodyParts.join(', ');

                    $("#BodyPartName" + number).val(commaSeparatedValues)

                });
            }

            checkedBodyParts.length = 0;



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
            const name = 'g_' + el.id
            if (el.id != "kt_inbox_compose_attachments") {
                var myDropzone = new Dropzone(el, {
                    url: "/App/Incidents/AddFile",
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
                            $.getJSON(abp.appPath + "App/Incidents/GetAttachments/?autoCode=" + $("#autoCode").val()).done(function (data) {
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

            $("#isSubmit").removeAttr("disabled");

            document.getElementById('Incident_WhatHappend').value = CKEDITOR.instances.Incident_WhatHappend.getData();
            document.getElementById('Incident_PositionEvidence').value = CKEDITOR.instances.Incident_PositionEvidence.getData();
            document.getElementById('Incident_PartEvidence').value = CKEDITOR.instances.Incident_PartEvidence.getData();
            document.getElementById('Incident_PaperEvidence').value = CKEDITOR.instances.Incident_PaperEvidence.getData();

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

            // Capture map image only for new incidents (when id is empty or 0)
            var incidentId = $('#id').val();
            if (!incidentId || incidentId == '0' || incidentId == '') {
                var mapImageBase64 = captureMapImage();
                if (mapImageBase64) {
                    Form.append('mapImageBase64', mapImageBase64);
                }
            }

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
                if ($("#Incident_Status").val() != 2 && $("#Incident_Status").val() != 3)
                    window.location = "/App/Incidents";
            }).always(function () {
                abp.ui.clearBusy();
            });

            table = document.querySelector('#FileHistoryVersion');

            const filesListOptions = {
                "info": false,
                'order': [],
                serverSide: false,
                "deferLoading": [57, 100],
                'pageLength': 5,
                "lengthChange": false,
                'ordering': false,
                bFilter: false,
                'columns': [
                    { data: 'filename' },

                    { data: 'action' },
                ],
                'language': {
                    emptyTable: `<div class="d-flex flex-column flex-center">
                                                                                                                                                                                                                                                                                                                                                                                                                                                                    <img src="${abp.appPath}wwwroot/Images/5.png" class="mw-400px" />
                                                                                                                                                                                                                                                                                                                                                                                                                                                                    <div class="fs-1 fw-bolder text-dark mb-4">No items found.</div>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                    <div class="fs-6">Start creating new folders or uploading a new file!</div>
                                                                                                                                                                                                                                                                                                                                                                                                                                                                </div>`
                },
                conditionalPaging: true
            };
            $(table).dataTable(filesListOptions);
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

        var _$todolistsTable = $('#TodolistsTable');
        var _permissions = {
            create: abp.auth.hasPermission('Pages.Todolists.Create'),
            edit: abp.auth.hasPermission('Pages.Todolists.Edit'),
            'delete': abp.auth.hasPermission('Pages.Todolists.Delete')
        };

        var _createOrEditModal1 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });

        var _createOrEditModal2 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateInvestigationIncidentModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });

        var _createOrEditModal3 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateRCAIncidentModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });
        $(document).on('click', ".addTask", function (e) {
            debugger;
            e.stopImmediatePropagation();
            //   $("#IncidentInformationsForm").submit();
            if ($("#InvestigationRequired").val() == 1) {
                $(".InvestigationEdit").show();
            }

            _createOrEditModal1.open({ Title: $("#autoCode").val(), Description: window.location.href, MasterRecordId: this.id, ModuleId: 7 });
        });

        //$('input:radio[name="incidentCostId"]').on('change', function (e) {
        //    e.stopImmediatePropagation();
        //    debugger;
        //    var id = this.value;
        //    if (id == 1) {
        //        _createOrEditModal10.open();
        //    }

        //});




        $(document).on('click', ".addInvestigationTask", function (e) {
            debugger;
            e.stopImmediatePropagation();
            _createOrEditModal2.open({ Title: $("#autoCode").val(), Description: window.location.href, MasterRecordId: this.id, ModuleId: 7 });
        });


        $(document).on('click', ".addRCATask", function (e) {
            debugger;
            e.stopImmediatePropagation();
            _createOrEditModal3.open({ Title: $("#autoCode").val(), Description: window.location.href, MasterRecordId: this.id, ModuleId: 7 });
        });

        var _viewRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/SendTask',
            modalClass: 'ViewRiskModal'
        });
        $(document).on('click', '.communicate', function () {

            _viewRiskModal.open({ Id: this.id, Title: $("#autoCode").val(), Description: window.location.href });
        });

        $(document).on('click', '#sendBtn', function (e) {
            e.preventDefault();
            debugger;

            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('UserIds'), 'dropdowntree');

            var selectedIds = dropDownTreeInstance.value;
            var transformedValues = selectedIds.map(function (val) {
                var parts = val.split('-');
                return parts.length > 1 ? parts[1] : null;
            }).filter(function (val) {
                return val !== null;
            });
            _todolistsService.addIncidentTask({
                masterRecordId: $("#id").val(),
                moduleId: 7,
                title: $("#autoCode").val(),
                description: window.location.href,
                type: 1,
                userIds: transformedValues
            }).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _viewRiskModal.close();



            }).always(function () {
            });

        });
        // Incidents AI Overlay Helper
        if (typeof IncAI === 'undefined') {
            var IncAI = (function () {
                var _tipInterval = null;
                var _progressInterval = null;
                var _currentStep = 1;
                var _overlayCreated = false;

                function _ensureOverlay() {
                    if (_overlayCreated) return;
                    var overlayHtml = '<div id="IncAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                        '<div style="text-align:center;padding:40px;max-width:420px;">' +
                        '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                        '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                        '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                        '</div></div>' +
                        '<h5 id="IncAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                        '<p id="IncAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingIncidentReport') + '</p>' +
                        '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                        '<div id="IncAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                        '</div></div>' +
                        '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                        '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="IncAITipText">' + app.localize('AITipIncident') + '</span></small>' +
                        '</div></div></div>';
                    $('body').append(overlayHtml);
                    _overlayCreated = true;
                }

                var _tips = [app.localize('AITipIncident'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                function _cycleTips() {
                    var idx = 0;
                    _tipInterval = setInterval(function () {
                        idx = (idx + 1) % _tips.length;
                        $('#IncAITipText').text(_tips[idx]);
                    }, 3500);
                }

                function _autoProgress() {
                    _progressInterval = setInterval(function () {
                        if (_currentStep < 3) {
                            _currentStep++;
                            var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                            $('#IncAIProgressFill').css('width', pct + '%');
                        } else {
                            clearInterval(_progressInterval);
                        }
                    }, 3000);
                }

                return {
                    show: function (title, statusText) {
                        _ensureOverlay();
                        _currentStep = 1;
                        $('#IncAITitle').text(title || app.localize('ZakiIsThinking'));
                        $('#IncAIStatus').text(statusText || app.localize('AIGeneratingIncidentReport'));
                        $('#IncAIProgressFill').css('width', '10%');
                        $('#IncAIOverlay').css('display', 'flex').hide().fadeIn(300);
                        _cycleTips();
                        _autoProgress();
                    },
                    hide: function () {
                        _currentStep = 4;
                        $('#IncAIProgressFill').css('width', '100%');
                        clearInterval(_tipInterval);
                        clearInterval(_progressInterval);
                        setTimeout(function () {
                            $('#IncAIOverlay').fadeOut(300);
                        }, 500);
                    }
                };
            })();
        }

        $(document).on("click", ".AIbutton", function (e) {
            e.stopImmediatePropagation();
            if (typeof IncAI !== 'undefined') { IncAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingIncidentReport')); } else { abp.ui.setBusy(); }
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/GetAIData",
                datatype: 'json',
                async: true,
                data: { Notes: CKEDITOR.instances.Incident_WhatHappend.getData(), IsGrammer: false },
                success: function (response) {
                    CKEDITOR.instances.Incident_WhatHappend.setData(response.result);
                }
            }).always(function () {
                if (typeof IncAI !== 'undefined') { IncAI.hide(); } else { abp.ui.clearBusy(); }
            });
        });

        $(document).on("click", ".AIbutton1", function (e) {
            e.stopImmediatePropagation();
            if (typeof IncAI !== 'undefined') { IncAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingIncidentReport')); } else { abp.ui.setBusy(); }
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/GetAIData",
                datatype: 'json',
                async: true,
                data: { Notes: CKEDITOR.instances.Incident_WhatHappend.getData(), IsGrammer: true },
                success: function (response) {
                    CKEDITOR.instances.Incident_WhatHappend.setData(response.result);
                }
            }).always(function () {
                if (typeof IncAI !== 'undefined') { IncAI.hide(); } else { abp.ui.clearBusy(); }
            });
        });


        abp.event.on('app.ShowHideClosure', function () {
            debugger;
            ShowHideClosure();
        });

        function ShowHideClosure() {
            abp.ui.setBusy();
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/ShowHideClosure",
                datatype: 'json',
                async: true,
                data: { id: $("#id").val() },
                success: function (response) {
                    debugger;
                    if (response.result) {
                        $(".showHideClosure").show()
                    }
                    else {
                        $(".showHideClosure").hide()

                    }

                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        }

        abp.event.on('app.UpdateUserPanel', function () {
            debugger;
            UpdateUserPanel();
        });
        function UpdateUserPanel() {
            abp.ui.setBusy();
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/UpdateUserPanel",
                datatype: 'html',
                async: true,
                data: { id: $("#id").val() },
                success: function (response) {
                    debugger;

                    $("#InvolvedUser").html("")

                    $(".InvolvedUser").html(response.result)


                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        }
        abp.event.on('app.createOrEditTodolist', function () {
            debugger;
            getTodolists();
        });

        function getTodolists() {
            debugger;

            dataTable.ajax.reload();
        }


        var _uploadFiles = new app.ModalManager({
            viewUrl: abp.appPath + "App/Incidents/UploadFiles",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Incidents/FileExplorer.js",
            modalClass: "UploadFileModal"
        });
        var _uploadFile = new app.ModalManager({
            viewUrl: abp.appPath + "App/Incidents/UploadFile",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Incidents/SingleFileExplorer.js",
            modalClass: "UploadSingleFileModal"
        });

        // Add modal close callbacks to refresh document vault
        _uploadFiles.onClose(function () {
            refreshDocumentVault();
        });

        _uploadFile.onClose(function () {
            refreshDocumentVault();
        });
        $(document).on("click", "#file-upload", function (event) {
            event.preventDefault();
            event.stopImmediatePropagation()

            _uploadFiles.open({ id: $("#id").val(), incidentCategoryId: $("#IncidentCategoryId").val(), organizationUnitId: $("#organizationUnitId").val(), autoCode: $("#autoCode").val() })
        });

        // Handle image annotation clicks
        $(document).on("click", ".annotate-image", function (event) {
            event.preventDefault();
            event.stopImmediatePropagation();

            var imageUrl = $(this).data('image-url');
            var imageName = $(this).data('image-name');
            var incidentId = $("#id").val();

            if (!incidentId) {
                abp.notify.error('Please save the incident first before annotating images.');
                return;
            }

            // Open annotation tool in new window/tab
            var annotationUrl = abp.appPath + 'App/Incidents/AnnotateImage?' +
                'imageUrl=' + encodeURIComponent(imageUrl) +
                '&imageName=' + encodeURIComponent(imageName) +
                '&incidentId=' + incidentId;

            window.open(annotationUrl, '_blank', 'width=1400,height=900,scrollbars=yes,resizable=yes');
        });
        function deleteTodolist(todolist) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todolistsService.delete({
                            id: todolist
                        }).done(function () {
                            getTodolists();
                            abp.event.trigger('app.ShowHideClosure');

                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }
        var dataTable = _$todolistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _todolistsService.getAllModule,
                inputFilter: function () {
                    return {
                        filter: $('#TodolistsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        maxMasterRecordIdFilter: $('#id').val(),
                        maxModuleIdFilter: 7
                    };
                }
            },
            columnDefs: [

                {
                    targets: 6,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [

                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    $("#hazardId").val(data.record.todolist.masterRecordId)

                                    _createOrEditModal1.open({ id: data.record.todolist.id, MasterRecordId: data.record.todolist.masterRecordId, ModuleId: 9 });
                                }
                            },
                            //{
                            //    text: app.localize('History'),
                            //    visible: function () {
                            //        return entityHistoryIsEnabled();
                            //    },
                            //    action: function (data) {
                            //        _entityTypeHistoryModal.open({
                            //            entityTypeFullName: _entityTypeFullName,
                            //            entityId: data.record.todolist.id
                            //        });
                            //    }
                            //},
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    debugger;
                                    deleteTodolist(data.record.todolist.id);
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 0,
                    data: "todolist.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "todolist.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "todolist.dueDate",
                    name: "dueDate",
                    render: function (dueDate) {
                        if (dueDate) {
                            return moment(dueDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 3,
                    data: "todolist.status",
                    name: "Status",
                    render: function (Status) {
                        if (Status == 1) {
                            return '<span>🆕 New</span>';
                        }
                        if (Status == 2) {
                            return '<span>🏃‍ In Progress</span>';
                        }
                        if (Status == 3) {
                            return '<span>🚩 On Hold</span>';
                        }
                        if (Status == 4) {
                            return '<span>✅  Completed</span>';
                        }
                        else {
                            return '<span>⏰  Overdue</span>';
                        }


                        //   return Status + " %";
                    }


                },
                {
                    targets: 4,
                    data: "todolist.priority",
                    name: "Priority",
                    render: function (Priority) {
                        if (Priority == 1) {
                            return '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> Low</span>';
                        }
                        if (Priority == 2) {
                            return '<span> <i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i> Medium</span>';
                        }
                        if (Priority == 3) {
                            return '<span> <i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i>High</span>';
                        }

                        if (Priority == 4) {
                            return '<span> <i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i>Urgent</span>';
                        }
                        else {
                            return "";
                        }
                        //   return Status + " %";
                    }
                },


                {
                    targets: 5,
                    data: "assignees",
                    name: "assignees",
                    render: function (assignees, type, row, meta) {
                        var html = "<div class='dropdown fs-sm d-flex align-items-center'>";
                        var html1 = '<div class="dropdown-menu dropdown-md">' +
                            '<ul class="link-list-opt no-bdr">';
                        var html3 = "";
                        if (assignees.length > 0) {
                            for (i = 0; i < assignees.length; i++) {
                                var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                if (i < 4) {

                                    html += '<a href="#" class="btn-m-s" title="' + assignees[i].fullName + '"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                                }
                                else if (i == 4) {
                                    html += '<a href="#" class="btn-m-s fs-xs dropdown-toggle" data-toggle="dropdown" title="' + assignees[i].fullName + '">' +
                                        '<span data-hasmore="+' + (i + 1) + '" class="rounded-circle profile-image-sm">' +
                                        '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="aa">' +
                                        '</span>' +
                                        '</a>';
                                }
                                else {


                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                    html3 += ' <li>' +
                                        '<div class="user-card">';
                                    if (assignees[i].profilePictureId != null) {
                                        html3 += '<div class="">' +
                                            ' <a href="#" class="btn-m-s" title="' + assignees[i].fullName + '">' +
                                            '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="' + assignees[i].fullName + '">' +
                                            '</a>' +
                                            ' </div>';
                                    }
                                    else {
                                        html3 += '<div class="user-avatar sm bg-primary">' +
                                            '<span>"' + assignees[i].name.charAt(0).toUpperCase() + ' " "' + assignees[i].surname.charAt(0).toUpperCase() + '"</span>' +
                                            '</div>';
                                    }

                                    html3 += '<div class="user-name">' +
                                        ' <span class="tb-lead">' + assignees[i].fullName + '</span>' +
                                        '  </div>' +
                                        '  </div>' +
                                        ' </li>';
                                }
                            }


                            return html + html1 + html3 + '</ul>' +
                                '</div>';


                        }
                        else {
                            var profilePicture1 = "/Profile/GetDefaultProfilePicture";
                            html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                            return html;

                        }

                    }


                },
            ]
        });

        $('#searchForm').on('click', function (e) {

            var url = 'https://atlas.microsoft.com/search/fuzzy/json?api-version=1.0&subscription-key=FjWU5dH8tg862xUMYOkiRpH7cceIy1XnV0lJFq0PC8AyTuy7R6l3JQQJ99AKAC5RqLJROXZFAAAgAZMP2FNA&query=' + $("#Incident_Location").val();

            $.ajax({
                type: 'GET',
                url: url,
                dataType: 'json',
                success: function (response) {
                    debugger;
                    var results = [];
                    var jsonDoc = response;

                    //$.each(jsonDoc.results, function (index, result) {
                    //    results.push({
                    //        Name: result.poi.name,
                    //        Address: result.address.freeformAddress,
                    //        Latitude: result.position.lat,
                    //        Longitude: result.position.lon
                    //    });
                    //});
                    $("#Incident_Latitude").val(jsonDoc.results[0].position.lat);
                    $("#Incident_Longitude").val(jsonDoc.results[0].position.lon);

                    initMap();
                    // You can handle the results here
                    console.log(results);
                    // alert(JSON.stringify(results));
                },
                error: function (xhr, status, error) {
                    console.error('Error: ' + error);
                    alert('An error occurred: ' + error);
                }
            });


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


        function getLocation() {
            if (navigator.geolocation) {
                navigator.geolocation.getCurrentPosition(showPosition);
            } else {
                x.innerHTML = "Geolocation is not supported by this browser.";
            }
        }
        var map, pin;
        function showPosition(position) {
            var longitude = parseFloat(document.getElementById('Incident_Longitude').value);
            var latitude = parseFloat(document.getElementById('Incident_Latitude').value);
            if (isNaN(longitude) && isNaN(latitude)) {
                $("#Incident_Latitude").val(position.coords.latitude);
                $("#Incident_Longitude").val(position.coords.longitude);
            }
            initMap();

        }

        function initMap() {
            setMapHeight();
            var longitude = parseFloat(document.getElementById('Incident_Longitude').value);
            var latitude = parseFloat(document.getElementById('Incident_Latitude').value);
            var position = [longitude, latitude];
            if (!isNaN(longitude) && !isNaN(latitude)) {
                getLocationName(position);
                if (!map) {
                    map = new atlas.Map('map', {
                        center: [longitude, latitude], // Longitude, Latitude
                        zoom: 10,
                        view: 'Auto',
                        language: 'en-US',
                        authOptions: {
                            authType: 'subscriptionKey',
                            subscriptionKey: 'FjWU5dH8tg862xUMYOkiRpH7cceIy1XnV0lJFq0PC8AyTuy7R6l3JQQJ99AKAC5RqLJROXZFAAAgAZMP2FNA'
                        },
                        interactive: true,
                        preserveDrawingBuffer: true // Required for map image capture

                    });
                    map.controls.add(new atlas.control.StyleControl(), {
                        position: 'top-right'
                    });
                    //map.controls.add(new atlas.control.ZoomControl(), {
                    //    position: 'bottom-right'
                    //});
                    //map.controls.add(new atlas.control.StyleControl({
                    //    mapStyles: ['road', 'grayscale_dark', 'night', 'road_shaded_relief', 'satellite', 'satellite_road_labels'],
                    //    layout: 'list'
                    //}), {
                    //    position: 'top-right'
                    //});  
                    map.events.add('ready', function () {
                        addPin(longitude, latitude);
                        map.controls.add(new atlas.control.ZoomControl(), {
                            position: 'top-right'
                        });
                        // Disable scroll zoom interaction  
                        //  map.scrollZoom.disable();
                    });
                } else {
                    map.setCamera({
                        center: [longitude, latitude],
                        zoom: 10
                    });
                    addPin(longitude, latitude);
                }
            }
        }

        function addPin(longitude, latitude) {
            // Clear any existing pins  
            if (pin) {
                map.markers.remove(pin);
            }

            // Create a pin  
            pin = new atlas.HtmlMarker({
                draggable: true,
                position: [longitude, latitude]
            });

            // Add the pin to the map  
            map.markers.add(pin);

            // Add event to get new coordinates when the pin is moved
            // Event to handle pin drag end and get new coordinates
            map.events.add('dragend', pin, function (event) {
                var position = event.target.getOptions().position;
                document.getElementById('Incident_Longitude').value = position[0];
                document.getElementById('Incident_Latitude').value = position[1];
                getLocationName(position);
                console.log('New Coordinates:', position); // Handle the new coordinates (e.g., update UI or send to server)
            });
            //pin.addEventListener('dragend', function (e) {
            //    debugger;
            //    var position = e.target.getOptions().position;
            //    document.getElementById('Incident_Longitude').value = position[0];
            //    document.getElementById('Incident_Latitude').value = position[1];
            //});  
        }

        function getLocationName(coordinates) {
            var subscriptionKey = 'FjWU5dH8tg862xUMYOkiRpH7cceIy1XnV0lJFq0PC8AyTuy7R6l3JQQJ99AKAC5RqLJROXZFAAAgAZMP2FNA';
            var url = `https://atlas.microsoft.com/search/address/reverse/json?subscription-key=${subscriptionKey}&api-version=1.0&query=${coordinates[1]},${coordinates[0]}`;
            $.ajax({
                url: url, method: 'GET', success: function (response) {
                    var address = response.addresses[0].address;
                    var locationName = `${address.streetName == undefined ? "" : address.streetName} ${address.streetNumber == undefined ? "" : address.streetNumber}, ${address.municipality}, ${address.countrySubdivision}, ${address.countryCode}`;
                    $('#Incident_Location').val(`${locationName}`);
                }, error: function (error) { console.log('Error fetching location name:', error); }
            });
        }
        function animateMap() {
            map.setCamera({
                zoom: Math.random() * 2 + 12,
                duration: 1000,
                type: 'fly'
            });
        }

        function updateMap() {
            var longitude = parseFloat(document.getElementById('Incident_Longitude').value);
            var latitude = parseFloat(document.getElementById('Incident_Latitude').value);

            if (map) {
                map.setCamera({
                    center: [longitude, latitude],
                    zoom: 10
                });
                addPin(longitude, latitude);
            } else {
                initMap();
            }
        }

        function setMapHeight() {
            var mapContainer = $('#map');
            mapContainer.height($(window).height() * 0.5); // Set height to 50% of the viewport height
        }

        // Function to capture the map as an image (exactly as user sees it)
        function captureMapImage() {
            if (map) {
                try {
                    // Azure Maps uses WebGL canvas - get it directly
                    var canvas = map.getCanvas();
                    if (canvas) {
                        // Set preserveDrawingBuffer temporarily if needed
                        var dataURL = canvas.toDataURL('image/png');
                        return dataURL;
                    }
                } catch (e) {
                    console.error('Error capturing map image:', e);
                }
            }
            return null;
        }

        $(document).resize(function () {
            setMapHeight();
            if (map) {
                map.resize();
            }
        });
    });

    // Document Vault Grid/List View Functionality
    var isIncidentGridView = true;

    // Function to refresh document vault section
    function refreshDocumentVault() {
        var incidentId = $("#id").val();
        if (incidentId && incidentId > 0) {
            $.ajax({
                type: "GET",
                url: abp.appPath + "App/Incidents/FileExplorer",
                data: { id: incidentId },
                success: function (response) {
                    // Find existing file explorer container or create wrapper if needed
                    var $existingFileExplorer = $('#js_demo_accordion-3g .incident-document-vault');
                    var $uploadButton = $('#js_demo_accordion-3g #file-upload');

                    if ($existingFileExplorer.length > 0) {
                        // Replace existing file explorer
                        $existingFileExplorer.replaceWith(response);
                    } else {
                        // If no existing file explorer, add after upload button
                        $uploadButton.after(response);
                    }

                    // Re-initialize document vault functionality
                    setTimeout(function () {
                        initDocumentVault();
                    }, 100);
                },
                error: function (xhr, status, error) {
                    console.error('Error refreshing document vault:', error);
                }
            });
        }
    }

    // Initialize document vault view functionality
    function initDocumentVault() {
        // Grid view button click
        $(document).off('click', '#incidentGridView').on('click', '#incidentGridView', function (e) {
            e.preventDefault();
            setIncidentGridView();
        });

        // List view button click
        $(document).off('click', '#incidentListView').on('click', '#incidentListView', function (e) {
            e.preventDefault();
            setIncidentListView();
        });

        // Set grid view
        function setIncidentGridView() {
            isIncidentGridView = true;
            $('#incidentGridView').addClass('active');
            $('#incidentListView').removeClass('active');
            $('#incidentDocumentsContainer').removeClass('incident-documents-list').addClass('incident-documents-grid');
            console.log('Document Vault: Grid view activated');
        }

        // Set list view
        function setIncidentListView() {
            isIncidentGridView = false;
            $('#incidentListView').addClass('active');
            $('#incidentGridView').removeClass('active');
            $('#incidentDocumentsContainer').removeClass('incident-documents-grid').addClass('incident-documents-list');
            console.log('Document Vault: List view activated');
        }

        // Initialize with grid view
        setTimeout(function () {
            setIncidentGridView();
        }, 200);
    }

    // Initialize document vault when page loads
    $(document).ready(function () {
        initDocumentVault();
    });

    // Re-initialize when document vault is expanded (collapsible opened)
    $('#js_demo_accordion-3g').on('shown.bs.collapse', function () {
        initDocumentVault();
    });

})(jQuery);