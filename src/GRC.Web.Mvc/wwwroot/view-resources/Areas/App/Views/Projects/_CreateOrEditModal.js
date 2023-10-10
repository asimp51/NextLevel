(function ($) {
    app.modals.CreateOrEditProjectModal = function () {

        var _projectsService = abp.services.app.projects;
        var _$entityChangeHistoryTable = $('#EntityChangeHistory');
        var _$applicationCommentsesTable = $('#Attachement');

        var _entityTypeFullName = 'GRC.WorkManagement.Project';
        var _auditLogService = abp.services.app.auditLog;

        var _modalManager;
        var _$projectInformationForm = null;

        var beauty;

        this.init = function (modalManager) {
            _modalManager = modalManager;

          

            var modal = _modalManager.getModal();
            var modalId = _modalManager.getModalId();
            debugger;
            var date = new Date();
            var today = new Date(date.getFullYear(), date.getMonth(), date.getDate());

            if ($("#IsEdit").val() == "0") {
                var WorkingDays = [];
                var AllDays=[0,1,2,3,4,5,6]
                $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                    WorkingDays.push((this.value == "Monday" ? 1 : this.value == "Tuesday" ? 2 : this.value == "Wednesday" ? 3 : this.value == "Thursday" ? 4 : this.value == "Friday" ? 5 : this.value == "Saturday" ? 6 : 0));

                });
                debugger;
                let removeCommon = AllDays.filter(x => WorkingDays.indexOf(x) === -1);
                moment.updateLocale(abp.localization.currentLanguage.name, {
                    //  holidays: [july4th, laborDay],
                    //   holidayFormat: 'MM-DD-YYYY',
                    workingWeekdays: WorkingDays

                });
                modal.find('#Project_Startdate').datepicker({
                    daysOfWeekDisabled: removeCommon,
                    language: abp.localization.currentLanguage.name,
                    format: "dd/mm/yyyy",
                    //disabledDates: [
                    //    moment("12/25/2013"),
                    //    new Date(2013, 11 - 1, 21),
                    //    "11/22/2013 00:53"
                    //]
                }).on('changeDate', function (e) {
                    $(this).focus();
                    $('#Project_Enddate').datepicker("setStartDate", e.date);
                    CalcDiff()
                });
                modal.find('#Project_Enddate').datepicker({
                    daysOfWeekDisabled: removeCommon,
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
                    $('#Project_Startdate').datepicker("setEndDate", e.date);
                    CalcDiff()
                });
              
            }
            else if ($("#Project_Type").val() != "2")
            {
                var WorkingDays = [];
                var AllDays = [0, 1, 2, 3, 4, 5, 6]
                $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                    WorkingDays.push((this.value == "Monday" ? 1 : this.value == "Tuesday" ? 2 : this.value == "Wednesday" ? 3 : this.value == "Thursday" ? 4 : this.value == "Friday" ? 5 : this.value == "Saturday" ? 6 : 0));

                });
                debugger;
                let removeCommon = AllDays.filter(x => WorkingDays.indexOf(x) === -1);
                moment.updateLocale(abp.localization.currentLanguage.name, {
                    //  holidays: [july4th, laborDay],
                    //   holidayFormat: 'MM-DD-YYYY',
                    workingWeekdays: WorkingDays

                });
                modal.find('#Project_Startdate').datepicker({
                    daysOfWeekDisabled: removeCommon,
                    language: abp.localization.currentLanguage.name,
                    format: "dd/mm/yyyy",
 //disabledDates: [
                    //    moment("12/25/2013"),
                    //    new Date(2013, 11 - 1, 21),
                    //    "11/22/2013 00:53"
                    //]
                }).on('changeDate', function (e) {
                    $(this).focus();
                    $('#Project_Enddate').datepicker("setStartDate", e.date);
                    CalcDiff()
                });
                modal.find('#Project_Enddate').datepicker({
                    daysOfWeekDisabled: removeCommon,
                    language: abp.localization.currentLanguage.name,
                    format: "dd/mm/yyyy",
                  //  startDate: today                    //disabledDates: [
                    //    moment("12/25/2013"),
                    //    new Date(2013, 11 - 1, 21),
                    //    "11/22/2013 00:53"
                    //]
                }).on('changeDate', function (e) {
                    $(this).focus();
                    $('#Project_Startdate').datepicker("setEndDate", e.date);
                    CalcDiff()
                });
               
            }
            else {
               
                modal.find('#Project_Startdate').datepicker({
                    language: abp.localization.currentLanguage.name,
                    format: "dd/mm/yyyy",
  //disabledDates: [
                    //    moment("12/25/2013"),
                    //    new Date(2013, 11 - 1, 21),
                    //    "11/22/2013 00:53"
                    //]
                }).on('changeDate', function (e) {
                    $(this).focus();
                    $('#Project_Enddate').datepicker("setStartDate", e.date);
                    CalcDiff()
                });
                modal.find('#Project_Enddate').datepicker({
                    language: abp.localization.currentLanguage.name,
                    format: "dd/mm/yyyy",
                 //   startDate: today                    //disabledDates: [
                    //    moment("12/25/2013"),
                    //    new Date(2013, 11 - 1, 21),
                    //    "11/22/2013 00:53"
                    //]
                }).on('changeDate', function (e) {
                    $(this).focus();
                    $('#Project_Startdate').datepicker("setEndDate", e.date);
                    CalcDiff()
                });
               
            }
            function CalcDiff() {
                var a = $('#Project_Startdate').datepicker("getDate");
                var b = $('#Project_Enddate').datepicker("getDate");
                var timeDiff = 0
                if (b) {
                    timeDiff = moment(b, 'YYYY-MM-DD').businessDiff(moment(a, 'YYYY-MM-DD'));

                }
                $('#Project_Duration').val(timeDiff)
             //   $('.time-here').val(Math.ceil(timeDiff / (60 * 60)))

            }
           
            var _viewProjectFileModal = new app.XLModalManager({
                viewUrl: abp.appPath + 'App/ProjectFiles/ViewprojectFileModal',
                modalClass: 'ViewProjectFileModal'
            });

           
            _args = _modalManager.getArgs();

            ////modal.find('.date-picker').datetimepicker({
            ////    locale: abp.localization.currentLanguage.name,
            ////    format: 'L',
            ////});
            var dataTable = _$applicationCommentsesTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                listAction: {
                    ajaxFunction: _applicationCommentsesService.getAll,
                    inputFilter: function () {
                        return {
                            filter: $('#ApplicationCommentsesTableFilter').val(),
                            commentFilter: $('#CommentFilterId').val(),
                            latitudeFilter: $('#LatitudeFilterId').val(),
                            longitudeFilter: $('#LongitudeFilterId').val(),
                            coordinatesFilter: $('#CoordinatesFilterId').val(),
                            minReadStateFilter: $('#MinReadStateFilterId').val(),
                            maxReadStateFilter: $('#MaxReadStateFilterId').val(),
                            minReceiverReadStateFilter: $('#MinReceiverReadStateFilterId').val(),
                            id: _args.id,
                            moduleId: 4,

                            maxReceiverReadStateFilter: $('#MaxReceiverReadStateFilterId').val(),
                            userNameFilter: $('#UserNameFilterId').val(),
                            userName2Filter: $('#UserName2FilterId').val()
                        };
                    }
                },
                columnDefs: [
                    {
                        targets: 0,
                        data: null,
                        orderable: false,
                        defaultContent: '',
                        rowAction: {
                            cssClass: '',
                            text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                            items: [
                                {
                                    text: app.localize('Details'),
                                   
                                    action: function (data) {
                                        debugger
                                        _viewProjectFileModal.open({ id: data.record.applicationComments.masterRecordId });

                                    }
                                },
                                {
                                    text: app.localize('Download'),
                                 
                                    action: function (data) {
                                        DownloadFile(data);
                                    }
                                }]
                        }

                        //rowAction: {
                        //    element: $("<div/>")
                        //        .addClass("text-center")
                        //        .append($("<a/>")
                        //            .addClass("btn btn-outline-primary btn-sm btn-icon")
                        //            .attr("title", app.localize("Download"))
                        //            .append($("<i/>").addClass("fas fa-download"))
                        //    ).click(function () {
                        //            debugger
                        //            DownloadFile($(this).data());
                        //        })
                        //}
                    },
                    {
                        targets: 1,
                        data: "applicationComments.fileName",
                        name: "fileName"
                    },
                    {
                        targets: 2,
                        data: "applicationComments.creationTime",
                        render: function (creationTime) {
                            return moment(creationTime).format('L LT');
                        }
                    },
                   
                ]
            });


            _dataTable = _$entityChangeHistoryTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                lengthChange: false,
                bFilter: false,
                pageLength: 10,
                listAction: {
                    ajaxFunction: _auditLogService.getEntityTypeChanges,
                    inputFilter: function () {
                        debugger;
                        return {
                            entityTypeFullName: _entityTypeFullName,
                            entityId: _args.id
                        };
                    }
                },
                columnDefs: [
                    {
                        targets: 0,
                        data: null,
                        orderable: false,
                        defaultContent: '',
                        rowAction: {
                            element: $("<div/>")
                                .addClass("text-center")
                                .append($("<button/>")
                                    .addClass("btn btn-outline-primary btn-sm btn-icon")
                                    .attr("title", app.localize("EntityChangeDetail"))
                                    .append($("<i/>").addClass("la la-search"))
                                ).click(function () {
                                    showEntityChangeDetails($(this).data());
                                })
                        }
                    },
                    {
                        targets: 1,
                        data: "changeTypeName",
                        orderable: false,
                        render: function (changeTypeName) {
                            return app.localize(changeTypeName);
                        }
                    },
                    {
                        targets: 2,
                        data: "userName"
                    },
                    {
                        targets: 3,
                        data: "changeTime",
                        render: function (changeTime) {
                            return moment(changeTime).format('L LT');
                        }
                    }
                ]
            });

            //beauty = new SelectBeauty({
            //    el: '#example' // required
            //});

           

           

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

            function formatState3(state) {
                var data = state.text.split('_');



                var $state = $(
                    '<div><span class="btn d-inline-block  width-1 height-1 p-0 rounded-1 waves-effect waves-themed mr-1" style="margin: 1px; background-color:' + data[1] + ' "> </span>'  + data[0]+'</div>');
                return $state;

            }

            function formatState2(state) {
               var data= state.text.split('_');
                 var $state =null;
                    if( data[1]!=undefined)
                        {
                
                                 $state = $(
                                    '<span><i style="color:' + data[1] + '" class="fas fa-flag mr-1"></i> ' + data[0] + '</span>');
                        }
                    else
                        {
                                 $state = $(
                                    '<span> ' + data[0] + '</span>');
                        }
                return $state;

            }

            function DownloadFile(entityChange) {
                debugger
                $.ajax({
                    type: "POST",
                    url: _url,
                    xhrFields: {
                        responseType: 'blob'
                    },
                    data: {
                        filename: fName,
                    },
                    success: function (data) {
                        var a = document.createElement('a');
                        var url = window.URL.createObjectURL(data);
                        a.href = url;
                        a.download = 'myfile.pdf';
                        document.body.append(a);
                        a.click();
                        a.remove();
                        window.URL.revokeObjectURL(url);
                    }
                });
                var a = document.createElement("a"); //Create <a>
                var link = "data:"+entityChange.record.applicationComments.contentType + ";base64," + entityChange.applicationComments.bytes;
                a.href = link;  //Image Base64 Goes here
                a.download = entityChange.applicationComments.fileName; //File name Here
                a.click();
            }
            function showEntityChangeDetails(entityChange) {
                var entityChangeDetailModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/AuditLogs/EntityChangeDetailModal',
                    modalClass: 'EntityChangeDetailModal'
                });

                entityChangeDetailModal.open({ entityChangeListDto: entityChange });
            }
            modal.find("#status").select2({
                dropdownParent: $('#' + modalId),
                templateResult: formatState3,
                templateSelection: formatState3

            });
            modal.find("#assignedTo").select2({
                dropdownParent: $('#' + modalId),
                templateResult: formatState,
                templateSelection: formatState

            });
            modal.find("#priority").select2({
                dropdownParent: $('#' + modalId),
                templateResult: formatState2,
                templateSelection: formatState2

            });

            modal.find("#AssigneesId").select2({
                dropdownParent: $('#' + modalId),
                templateResult: formatState,
                templateSelection: formatState

            });
            modal.find('#AssigneesId').on('select2:unselect', function (e) {
                debugger;
             //   alert("hello")
                var id = e.params.data.id;
            });

            
           
            var url = abp.appPath + 'App/ApplicationCommentses/UploadFile';

            //image upload
            $('#commentImageUpload').fileupload({
                url: url,
                dataType: 'json',
                maxFileSize: 999000,
                dropZone: null,
                formData: {
                    masterRecordId: $("#RId").val(),
                    moduleId: $("#MId").val(),
                    comment: '[image]'
                },
                done: function (e, response) {
                  //  var jsonResult = response.result;
                    debugger;
                    chat.sendAllMessage();

                    //$('#CommentMessage').val('[image]{"id":"' + jsonResult.result.id + '", "name":"' + jsonResult.result.name + '", "contentType":"' + jsonResult.result.contentType + '"}');
                    //_applicationCommentsesService.createOrEdit({
                    //    comment: $('#CommentMessage').val(),
                    //    masterRecordId: $("#MasterRecordId").val(),
                    //    moduleId: 4,

                    //}).done(function (data) {

                    //    //abp.event.trigger('app.UpdateCommentVC', {
                    //    //    MasterRecordId: $("#MasterRecordId").val(),
                    //    //    ModuleId: 2

                    //    //});
                    //})
                    $('.chat-progress-bar').hide();
                },
                progressall: function (e, data) {
                    var progress = parseInt(data.loaded / data.total * 100, 10);
                    $('.chat-progress-bar').show();
                    $('#chatFileUploadProgress .progress-bar').css(
                        'width',
                        progress + '%'
                    );
                }
            }).prop('disabled', !$.support.fileInput)
                .parent()
                .addClass($.support.fileInput ? undefined : 'disabled');

            //file upload
            $('#commentFileUpload').fileupload({
                url: url,
                dataType: 'json',
                maxFileSize: 999000,
                dropZone: null,
                formData: {
                    masterRecordId: $("#RId").val(),
                    moduleId: $("#MId").val(),
                    comment: '[file]'
                },

                done: function (e, response) {
                    //var jsonResult = response.result;
                    debugger;
                    chat.sendAllMessage();
                    //$('#CommentMessage').val('[file]{"id":"' + jsonResult.result.id + '", "name":"' + jsonResult.result.name + '", "contentType":"' + jsonResult.result.contentType + '"}');
                    //_applicationCommentsesService.createOrEdit({
                    //    comment: $('#CommentMessage').val(),
                    //    masterRecordId: $("#MasterRecordId").val(),
                    //    moduleId: 4,

                    //}).done(function (data) {

                    //    //abp.event.trigger('app.UpdateCommentVC', {
                    //    //    MasterRecordId: $("#MasterRecordId").val(),
                    //    //    ModuleId: 2

                    //    //});
                    //})
                    $('.chat-progress-bar').hide();
                },
                progressall: function (e, data) {
                    var progress = parseInt(data.loaded / data.total * 100, 10);
                    $('.chat-progress-bar').show();
                    $('#chatFileUploadProgress .progress-bar').css(
                        'width',
                        progress + '%'
                    );
                }
            }).prop('disabled', !$.support.fileInput)
                .parent()
                .addClass($.support.fileInput ? undefined : 'disabled');

            abp.event.on('app.closeIconModal', function () {
                _createOrEditModalI.close();
            });

            var _createOrEditModalI = new app.XLModalManager({
                viewUrl: abp.appPath + 'App/Projects/SelectIcon',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/Icon.js',
                modalClass: 'SelectIcon'
            });

            _$projectInformationForm = _modalManager.getModal().find('form[name=ProjectInformationsForm]');
            _$projectInformationForm.validate();
            modal.find('.dropdown-multilevel a').on('click', function () {

                var theadColor = $(this).css("background-color");

                console.log(theadColor);

                $('#CIcon').css('color', theadColor);
                $('#Project_Color').val(theadColor);

                
            });
        };

        var _viewRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/SharedWith',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_SharedWith.js',

            modalClass: 'ViewRiskModal'
        });
        $(document).on('click', '.sharedwith', function (e) {
            e.stopImmediatePropagation()
            e.preventDefault();
            debugger;
            _viewRiskModal.open({ Id: this.id });
        });
        $(document).on('click', '#sendBtn', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation()
            if ($("#IsEdit").val() == "0") {
                _projectsService.addProjectAssignees({
                    Id: $("#sharedid").val(),
                    userIds: $("#UserIds").val()
                }).done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    $.ajax({
                        dataType: "html",
                        type: "post",
                        url: abp.appPath + "App/Projects/SharedWithPanel",
                        data: { id: $("#sharedid").val(), UserIds: $("#UserIds").val() },
                        async: false,
                        success: function (data) {
                            $("#userlist").html("");
                            $("#userlist").html(data);


                        }
                    });

                    _viewRiskModal.close();

                }).always(function () {

                });
            }
            else {
                $.ajax({
                    dataType: "html",
                    type: "post",
                    url: abp.appPath + "App/Projects/SharedWithPanel",
                    data: { id: $("#sharedid").val(), UserIds: $("#UserIds").val() },
                    async: false,
                    success: function (data) {
                        $("#userlist").html("");
                        $("#userlist").html(data);
                        _viewRiskModal.close();


                    }
                });

            }

        });
        $(document).on("click", 'input:checkbox[name="WorkingDays"]', function () {
            var WorkingDays = [];
            var WorkingDays1 = [];
            var AllDays = [0, 1, 2, 3, 4, 5, 6]

            $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                WorkingDays.push(this.value);
                WorkingDays1.push((this.value == "Monday" ? 1 : this.value == "Tuesday" ? 2 : this.value == "Wednesday" ? 3 : this.value == "Thursday" ? 4 : this.value == "Friday" ? 5 : this.value == "Saturday" ? 6 : 0));

            });
            if (WorkingDays1.length > 0) {

                $("#WorkingDays").val(WorkingDays1.join(","))
            }
            debugger;

            let removeCommon = AllDays.filter(x => WorkingDays1.indexOf(x) === -1);
            moment.updateLocale(abp.localization.currentLanguage.name, {
                //  holidays: [july4th, laborDay],
                //   holidayFormat: 'MM-DD-YYYY',
                workingWeekdays: WorkingDays1

            });
            debugger;
            modal.find('#Project_Startdate').datepicker("destroy");
            modal.find('#Project_Enddate').datepicker("destroy");

            modal.find('#Project_Startdate').datepicker({
                daysOfWeekDisabled: removeCommon,
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            });
            modal.find('#Project_Enddate').datepicker({
                daysOfWeekDisabled: removeCommon,
                language: abp.localization.currentLanguage.name,
                // startDate:today   ,               //disabledDates: [
                format: "dd/mm/yyyy",
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            });
            $("#Project_Startdate").on("changeDate", function (e) {
                $('#Project_Enddate').datepicker("setStartDate", e.date);
                CalcDiff()
            });
            $("#Project_Enddate").on("changeDate", function (e) {
                $('#Project_Startdate').datepicker("setEndDate", e.date);
                CalcDiff()
            });
        });

        $(document).on("change", 'input:radio[name="accessType"]', function (e) {
            debugger;
            e.stopImmediatePropagation();
            if (this.value == 1)
                $("#memberDiv").show();
            else
                $("#memberDiv").hide();

        });

        $(document).on("focusout", '#ProjectName,#Project_Description', function (e) {
            e.stopImmediatePropagation();
            _$projectInformationForm = $('form[name=ProjectInformationsForm]');

            if (($("#ProjectName").val() != $("#POldName").val()) || $("#Project_Description").val() != $("#POldDescription").val()) {
                debugger
                if ($("#IsEdit").val() == "0" && $("#Project_Type").val() != 1) {
                    $("#Project_Name").val($("#ProjectName").val());

                    if (!_$projectInformationForm.valid()) {
                        return;
                    }
                    if ($('#ProjectName').val() == '') {
                        abp.message.error(app.localize('{0}IsRequired', app.localize('Name')));
                        return;
                    }
                    debugger;
                    var project = _$projectInformationForm.serializeFormToObject();
                    var WorkingDays = [];
                    var array = [];
                    $('.selectedUser').each(function () {
                        debugger;
                        array.push($(this).data("id"));

                    });
                    //var array = $.map(beauty.selected, function (value, index) {
                    //    return [index];
                    //});
                    $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                        WorkingDays.push(this.value);

                    });
                    project.AssigneesId = array;
                    project.WorkingDays = WorkingDays;

                    _modalManager.setBusy(true);
                    _projectsService.createOrEdit(
                        project
                    ).done(function (result) {
                        abp.notify.success(app.localize('SavedSuccessfully'));
                        _modalManager.setResult(result);

                        //_modalManager.close();
                        // abp.event.trigger('app.createOrEditProjectModalSaved');
                    }).always(function () {
                        _modalManager.setBusy(false);
                    });
                }
            }
        });
        $(document).on("change", '#assignedTo', function (e) {
            e.stopImmediatePropagation();
            _$projectInformationForm = $('form[name=ProjectInformationsForm]');

            debugger
            if ($("#IsEdit").val() == "0") {
                $("#Project_Name").val($("#ProjectName").val());

                if (!_$projectInformationForm.valid()) {
                    return;
                }
                if ($('#ProjectName').val() == '') {
                    abp.message.error(app.localize('{0}IsRequired', app.localize('Name')));
                    return;
                }
                debugger;
                var project = _$projectInformationForm.serializeFormToObject();
                project.assignedTo = $("#assignedTo").val();
                var WorkingDays = [];
                var array = [];
                $('.selectedUser').each(function () {
                    debugger;
                    array.push($(this).data("id"));

                });
                $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                    WorkingDays.push(this.value);

                });
                project.AssigneesId = array;
                project.WorkingDays = WorkingDays;

                _modalManager.setBusy(true);
                _projectsService.createOrEdit(
                    project
                ).done(function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    _modalManager.setResult(result);

                    //_modalManager.close();
                    // abp.event.trigger('app.createOrEditProjectModalSaved');
                }).always(function () {
                    _modalManager.setBusy(false);
                });
            }
        });
        $(document).on("change", '#status,#priority', function (e) {
            e.stopImmediatePropagation();
            _$projectInformationForm = $('form[name=ProjectInformationsForm]');

            debugger
            if ($("#IsEdit").val() == "0") {
                $("#Project_Name").val($("#ProjectName").val());

                if (!_$projectInformationForm.valid()) {
                    return;
                }
                if ($('#ProjectName').val() == '') {
                    abp.message.error(app.localize('{0}IsRequired', app.localize('Name')));
                    return;
                }
                debugger;
                var project = _$projectInformationForm.serializeFormToObject();
                var WorkingDays = [];
                var array = [];
                $('.selectedUser').each(function () {
                    debugger;
                    array.push($(this).data("id"));

                });
                $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                    WorkingDays.push(this.value);

                });
                project.AssigneesId = array;
                project.WorkingDays = WorkingDays;

                _modalManager.setBusy(true);
                _projectsService.createOrEdit(
                    project
                ).done(function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    _modalManager.setResult(result);

                    //_modalManager.close();
                    //  abp.event.trigger('app.createOrEditProjectModalSaved');
                }).always(function () {
                    _modalManager.setBusy(false);
                });
            }
        });
        $(document).on("change", '#Project_Startdate,#Project_Enddate', function (e) {
            e.stopImmediatePropagation();
            _$projectInformationForm = $('form[name=ProjectInformationsForm]');

            debugger
            if ($("#IsEdit").val() == "0" && $("#Project_Type").val() != 1) {
                $("#Project_Name").val($("#ProjectName").val());

                if (!_$projectInformationForm.valid()) {
                    return;
                }
                if ($('#ProjectName').val() == '') {
                    abp.message.error(app.localize('{0}IsRequired', app.localize('Name')));
                    return;
                }
                debugger;
                var project = _$projectInformationForm.serializeFormToObject();
                var WorkingDays = [];
                var array = [];
                $('.selectedUser').each(function () {
                    debugger;
                    array.push($(this).data("id"));

                });
                //var array = $.map(beauty.selected, function (value, index) {
                //    return [index];
                //});
                $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                    WorkingDays.push(this.value);

                });
                project.AssigneesId = array;
                project.WorkingDays = WorkingDays;

                _modalManager.setBusy(true);
                _projectsService.createOrEdit(
                    project
                ).done(function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    _modalManager.setResult(result);

                    //_modalManager.close();
                    // abp.event.trigger('app.createOrEditProjectModalSaved');
                }).always(function () {
                    _modalManager.setBusy(false);
                });
            }
        });


        $(document).on("change", 'input:radio[name="type"]', function (e) {
            e.stopImmediatePropagation();
            if (this.value == 2) {
                $("#Pname").show();
                $("#Fname").hide();
                modal.find('.modal-title').html("<span><b>" + app.localize('CreateProject') + "</b></span>");
                modal.find("label[for='Project_Name']").text(app.localize('ProjectName'))


            }
            else {
                $("#Pname").hide();
                $("#Fname").show();
                modal.find("label[for='Project_Name']").text(app.localize('FolderName'))

                modal.find('.modal-title').html("<span><b>" + app.localize('CreateFolder') + "</b></span>");

            }

        });
        $(document).on("click", ".geticon", function (e) {

            e.stopImmediatePropagation();
            _createOrEditModalI.open();

        });
        this.save = function () {
            if (!_$projectInformationForm.valid()) {
                return;
            }
            if ($('#ProjectName').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Name')));
                return;
            }
            debugger;
            var project = _$projectInformationForm.serializeFormToObject();
            var WorkingDays = [];
            var array = [];
            $('.selectedUser').each(function () {
                debugger;
                array.push($(this).data("id"));

            });
            $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                WorkingDays.push(this.value);

            });
            project.AssigneesId = array;
            project.WorkingDays = WorkingDays;

			 _modalManager.setBusy(true);
			 _projectsService.createOrEdit(
				project
             ).done(function (result) {
                 abp.notify.success(app.localize('SavedSuccessfully'));
                 _modalManager.setResult(result);

               _modalManager.close();
             //  abp.event.trigger('app.createOrEditProjectModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);