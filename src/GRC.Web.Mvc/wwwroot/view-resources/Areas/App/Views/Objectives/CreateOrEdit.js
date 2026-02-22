(function () {
    $(function () {
        var _objectivesService = abp.services.app.objectives;
        var _$objectivesTable = $('#ObjectivesTable');

        var _$objectiveInformationForm = $('form[name=ObjectiveInformationsForm]');
        _$objectiveInformationForm.validate();

        var _tenantService = abp.services.app.tenant;
        var _$tenantInformationForm = $('form[name=TenantInformationsForm]');
        _$tenantInformationForm.validate();

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Objectives.Create'),
            edit: abp.auth.hasPermission('Pages.Objectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.Objectives.Delete')
        };

        var _createOrEditStrategy = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/AddStrategy',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_AddStrategyModal.js',
            modalClass: 'CreateOrEditStrategyModal'
        });

        var _createOrEditObjectiveStrategy = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Objectives/AddStrategyObjective',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_AddStrategyObjectiveModal.js',
            modalClass: 'CreateOrEditStrategyObjectiveModal'
        });



        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;


            if (target == "#js_pill_border_icon-3") {
                abp.ui.setBusy();

                // Get the selected organization unit ID from the dropdown
                var selectedOrgUnitId = $('#strategyHubOrganizationUnitId').val();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Objectives/MasterStrategyHub',
                    dataType: "html",
                    data: { organizationUnitId: selectedOrgUnitId },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#masterHub").html("");
                        $("#masterHub").html(data);

                    },
                    error: function (data) {

                    },
                });



            }



        });


        $('#changetabbutton').click(function (e) {
            e.preventDefault();
            $('#mytabs a[href="#js_pill_border_icon-3"]').tab('show');
        })

        // Function to load organization unit details
        function loadOrganizationUnitDetails(organizationUnitId) {
            if (!organizationUnitId || organizationUnitId === '') {
                // Clear fields if no organization selected
                $('#Vision').val('');
                $('#Mission').val('');
                $('#Values').val('');
              //  $('#saveCompany').show();
                return;
            }

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/GetOrganizationUnitDetails',
                data: { id: organizationUnitId },
                success: function (result) {
                    abp.ui.clearBusy();
                    debugger;
                    console.log('API Response:', result);
                    if (result && result.success && result.result.data) {
                        // Populate the fields with organization unit data
                        $('#Vision').val(result.result.data.vision || '');
                        $('#Mission').val(result.result.data.mission || '');
                        $('#Values').val(result.result.data.values || '');
                        
                        // Hide the save button as these are read-only from organization
                      //  $('#saveCompany').hide();
                        
                        // Reload the objectives table to filter by selected organization
                        if (typeof dataTable !== 'undefined') {
                            dataTable.ajax.reload();
                        }
                    } else {
                        // Clear fields if no data found
                        $('#Vision').val('');
                        $('#Mission').val('');
                        $('#Values').val('');
                      //  $('#saveCompany').show();
                        
                        if (!result.success) {
                            abp.notify.error(result.message || 'Error loading organization details');
                        }
                    }
                },
                error: function (xhr, status, error) {
                    abp.ui.clearBusy();
                    console.error('Error loading organization details:', error);
                    abp.notify.error('Error loading organization details');
                    $('#saveCompany').show();
                }
            });
        }

        // Load organization details on page load (for default selected company)
        $(document).ready(function() {
            var defaultOrgId = $('#strategyHubOrganizationUnitId').val();
            if (defaultOrgId) {
                loadOrganizationUnitDetails(defaultOrgId);
            }
        });

        // Handle dropdown change event
        $('#strategyHubOrganizationUnitId').on('change', function (e) {
            var id = this.value;
            console.log('Company changed to:', id);
            loadOrganizationUnitDetails(id);
        });

        $(document).on("click", '#CreateNewStrategyButton', function () {
            _createOrEditStrategy.open();
        });

        $(document).on("click", "#saveCompany", function (e) {

            debugger;
            if (!_$tenantInformationForm.valid()) {
                return;
            }
            abp.ui.setBusy();

            var tenant = _$tenantInformationForm.serializeFormToObject();
            _tenantService.updateStrategy(
                tenant
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));

            }).always(function () {
                abp.ui.clearBusy();
            });
        });

        function getAllTasks(objective) {
            var Tasks = [];
            debugger;
            $.each(objective, function (i, val) {

                val.AssignedToName = $("select[name='Repeated[" + i + "][0]'] option:selected").html();
                if ($("select[name='Repeated[" + i + "][resultType]'] option:selected").html() != "Other") {
                    val.resultTypeName = $("select[name='Repeated[" + i + "][resultType]'] option:selected").html();

                }
                val.userId = $("select[name='Repeated[" + i + "][0]'] option:selected").val();

                //NewPurchaseItemExist = {
                //    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
                //    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
                //    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
                //    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
                //    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

                //};

                debugger;
                console.log(val);
                if (val.title != "") {
                    Tasks.push(val);
                }
            });

            return Tasks;
        }


        var dataTable = _$objectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,

            bFilter: false,
            //'order': [[2, 'asc']],
            listAction: {
                ajaxFunction: _objectivesService.getStrategies,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectivesTableFilter').val(),
                        isArchieveFilter: $('#IsArchieveFilterId').val(),
                        scoreFilter: $('#ScoreFilterId').val(),
                        minObjectivePeriodFilter: $('#MinObjectivePeriodFilterId').val(),
                        maxObjectivePeriodFilter: $('#MaxObjectivePeriodFilterId').val(),
                        //   minFromDateFilter: getDateFilter($('#MinFromDateFilterId')),
                        //   maxFromDateFilter: getDateFilter($('#MaxFromDateFilterId')),
                        //   minToDateFilter: getDateFilter($('#MinToDateFilterId')),
                        //    maxToDateFilter: getDateFilter($('#MaxToDateFilterId')),
                        isQuarterlyFilter: $('#IsQuarterlyFilterId').val(),
                        minProgressFilter: $('#MinProgressFilterId').val(),
                        maxProgressFilter: $('#MaxProgressFilterId').val(),
                        isTeamFilter: $('#IsTeamFilterId').val(),
                        objectiveLevelLevelNameFilter: $('#ObjectiveLevelLevelNameFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        strategyHubOrganizationUnitFilter: $('#strategyHubOrganizationUnitId').val()
                    };
                }
            },


            columnDefs: [

                {
                    // width: 120,
                    targets: 4,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('EditStrategicPriorities'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditStrategy.open({ id: data.record.objective.id, type: 0 })

                                },
                                iconStyle: "fas fa-list-ol pr-2"

                            },
                            {
                                text: function (data) {
                                    if (data.strategicObjectivesCount > 0) {
                                        return app.localize('EditStategicGoals');
                                    }
                                    else {
                                        return app.localize('AddStategicGoals');
                                    }
                                },
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditObjectiveStrategy.open({ id: data.record.objective.id, type: 2 })

                                },
                                iconStyle: "fas fa-bullseye-arrow pr-2"

                            },

                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjective(data.record.objective.id);
                                },
                                iconStyle: "fas fa-trash-alt pr-2"

                            }]
                    }
                },

                {
                    targets: 0,
                    data: "objective.description",
                    name: "description"
                },
                {
                    targets: 1,
                    data: "objective.duration",
                    name: "duration",
                    render: function (userName2, type, row, meta) {

                        return row.objective.duration + " Years";

                    }
                },

                {
                    targets: 2,
                    "sortable": false,
                    data: "userName3",
                    name: "userName3",
                    render: function (userName3, type, row, meta) {
                        if (!row.objective.creatorUserId || !userName3) {
                            return userName3 || '';
                        }
                        
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.creatorUserId;
                        
                        return `<div class="d-flex align-items-center">
                                   <img src="${profilePicture}" class="profile-image-sm rounded-circle me-2" 
                                        style="width: 32px; height: 32px;" 
                                        onerror="this.src='/Profile/GetDefaultProfilePicture';" />
                                   <span>${userName3}</span>
                                </div>`;
                    }
                },
                {
                    targets: 3,
                    data: "objective.creationTime",
                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L');

                        //return moment(creationTime).format('L LT');
                    }
                },


            ]
        });

        function getObjectives() {
            dataTable.ajax.reload();
        }
        abp.event.on('app.createOrEditObjectiveModalSaved', function () {
            getObjectives();
        });
        $(document).on("click", '#addTeam', function () {
            _createOrEditModal.open();
        });
        var _ObjectiveobjectiveLevelLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ObjectiveLevelLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveObjectiveLevelLookupTableModal.js',
            modalClass: 'ObjectiveLevelLookupTableModal'
        }); var _ObjectiveorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _ObjectiveuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _ObjectivetblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });

        $('#Objective_FromDate').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L',
            useCurrent: true
        }).on("dp.change", function (e) {
            $('#Objective_ToDate').data("DateTimePicker").minDate(e.date);
        });

        $('#Objective_ToDate').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L',
        }).on("dp.change", function (e) {
            $('#Objective_FromDate').data("DateTimePicker").maxDate(e.date);
        });



        $.fn.datepicker.dates['qtrs'] = {
            days: ["Sunday", "Moonday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
            daysShort: ["Sun", "Moon", "Tue", "Wed", "Thu", "Fri", "Sat"],
            daysMin: ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"],
            months: ["Q1", "Q2", "Q3", "Q4", "", "", "", "", "", "", "", ""],
            monthsShort: ["Q1", "Q2", "Q3", "Q4", "", "", "", "", "", "", "", ""],
            today: "Today",
            clear: "Clear",
            format: "dd/mm/yyyy",
            titleFormat: "MM yyyy",
            /* Leverages same syntax as 'format' */
            weekStart: 0
        };

        $('.date-picker1').datepicker({
            format: "MM yyyy",
            minViewMode: 1,
            autoclose: true,
            language: "qtrs",
            forceParse: false
        }).on("show", function (event) {

            $(".month").each(function (index, element) {
                if (index > 3) $(element).hide();
            });

        });

        $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

            deleteObjective(userId);
        });
        function deleteObjective(objective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectivesService.delete({
                            id: objective
                        }).done(function () {
                            getObjectives(true);
                            getProjects(true);

                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }


        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },
            ready: function () {
                // Init select2
                debugger
                $(this).find('.approver').each(function (index) {
                    $(this).removeAttr('id');
                    $(this).select2({
                        placeholder: "select user",
                        allowClear: true,
                        templateResult: formatState,
                        templateSelection: formatState
                    });
                });

            },
            show: function () {

                $(this).slideDown();

                $(this).find('.approver').each(function (index) {
                    $(this).removeAttr('id');
                    $(this).select2({
                        placeholder: "select user",
                        allowClear: true,
                        templateResult: formatState,
                        templateSelection: formatState
                    });
                });

            },

            hide: function (deleteElement) {
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            },
            //  isFirstItemUndeletable: true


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


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'DD/MM/YYYY'
        });





        //$('.button-voice').on('click', function (e) {
        //    e.preventDefault();
        //    //  startVoiceRecognition();
        //    startButton();
        //});
        //var start_button = document.getElementById("start_button");
        //var start_img = document.getElementById("start_img");
        //var info = document.getElementById("info");
        //var create_email = false;
        //var final_transcript = '';
        //var recognizing = false;
        //var ignore_onend;
        //var start_timestamp;
        //if (!('webkitSpeechRecognition' in window)) {
        //    upgrade();
        //} else {
        //    start_button.style.display = 'inline-block';
        //    var recognition = new webkitSpeechRecognition();
        //    recognition.continuous = true;
        //    recognition.interimResults = true;

        //    recognition.onstart = function () {
        //        recognizing = true;
        //        showInfo('info_speak_now');
        //        start_img.src = '/common/images/mic-animate.gif';
        //    };

        //    recognition.onerror = function (event) {
        //        if (event.error == 'no-speech') {
        //            start_img.src = '/common/images/mic.gif';
        //            showInfo('info_no_speech');
        //            ignore_onend = true;
        //        }
        //        if (event.error == 'audio-capture') {
        //            start_img.src = '/common/images/mic.gif';
        //            showInfo('info_no_microphone');
        //            ignore_onend = true;
        //        }
        //        if (event.error == 'not-allowed') {
        //            if (event.timeStamp - start_timestamp < 100) {
        //                showInfo('info_blocked');
        //            } else {
        //                showInfo('info_denied');
        //            }
        //            ignore_onend = true;
        //        }
        //    };

        //    recognition.onend = function () {
        //        recognizing = false;
        //        if (ignore_onend) {
        //            return;
        //        }
        //        start_img.src = '/common/images/mic.gif';
        //        if (!final_transcript) {
        //            showInfo('info_start');
        //            return;
        //        }
        //        showInfo('');
        //        if (window.getSelection) {
        //            window.getSelection().removeAllRanges();
        //            var range = document.createRange();
        //            range.selectNode(document.getElementById('InternalAuditActivity_Description'));
        //            window.getSelection().addRange(range);
        //        }
        //        if (create_email) {
        //            create_email = false;
        //            createEmail();
        //        }
        //    };

        //    recognition.onresult = function (event) {
        //        var interim_transcript = '';
        //        if (typeof (event.results) == 'undefined') {
        //            recognition.onend = null;
        //            recognition.stop();
        //            upgrade();
        //            return;
        //        }
        //        for (var i = event.resultIndex; i < event.results.length; ++i) {
        //            if (event.results[i].isFinal) {
        //                final_transcript += event.results[i][0].transcript;
        //            } else {
        //                interim_transcript += event.results[i][0].transcript;
        //            }
        //        }
        //        //   final_transcript = capitalize(final_transcript);
        //        //  final_span.innerHTML = linebreak(final_transcript);
        //        // interim_span.innerHTML = linebreak(interim_transcript);
        //        $("#description").val(capitalize(final_transcript));
        //        $("#description").val(linebreak(final_transcript));

        //        // if (final_transcript || interim_transcript) {
        //        showButtons('inline-block');
        //        //}
        //    };
        //}

        //function upgrade() {
        //    start_button.style.visibility = 'hidden';
        //    showInfo('info_upgrade');
        //}

        //function startButton(event) {
        //    if (recognizing) {
        //        recognition.stop();
        //        return;
        //    }
        //    final_transcript = '';
        //    recognition.lang = abp.localization.currentLanguage.name;
        //    recognition.start();
        //    ignore_onend = false;
        //    //final_span.innerHTML = '';
        //    //interim_span.innerHTML = '';
        //    start_img.src = '/common/images/mic-slash.gif';
        //    showInfo('info_allow');
        //    showButtons('none');
        //    start_timestamp = event.timeStamp;
        //}

        //var two_line = /\n\n/g;
        //var one_line = /\n/g;
        //function linebreak(s) {
        //    return s.replace(two_line, '<p></p>').replace(one_line, '<br>');
        //}

        //var first_char = /\S/;
        //function capitalize(s) {
        //    return s.replace(first_char, function (m) { return m.toUpperCase(); });
        //}

        ////function createEmail() {
        ////    var n = final_transcript.indexOf('\n');
        ////    if (n < 0 || n >= 80) {
        ////        n = 40 + final_transcript.substring(40).indexOf(' ');
        ////    }
        ////    var subject = encodeURI(final_transcript.substring(0, n));
        ////    var body = encodeURI(final_transcript.substring(n + 1));
        ////    window.location.href = 'mailto:?subject=' + subject + '&body=' + body;
        ////}

        ////function copyButton() {
        ////    if (recognizing) {
        ////        recognizing = false;
        ////        recognition.stop();
        ////    }
        ////    copy_button.style.display = 'none';
        ////    copy_info.style.display = 'inline-block';
        ////    showInfo('');
        ////}

        ////function emailButton() {
        ////    if (recognizing) {
        ////        create_email = true;
        ////        recognizing = false;
        ////        recognition.stop();
        ////    } else {
        ////        createEmail();
        ////    }
        ////    email_button.style.display = 'none';
        ////    email_info.style.display = 'inline-block';
        ////    showInfo('');
        ////}


        //function showInfo(s) {
        //    if (s) {
        //        for (var child = info.firstChild; child; child = child.nextSibling) {
        //            if (child.style) {
        //                child.style.display = child.id == s ? 'inline' : 'none';
        //            }
        //        }
        //        info.style.visibility = 'visible';
        //    } else {
        //        info.style.visibility = 'hidden';
        //    }
        //}

        //var current_style;
        //function showButtons(style) {
        //    if (style == current_style) {
        //        return;
        //    }
        //    current_style = style;
        //    //copy_button.style.display = style;
        //    //email_button.style.display = style;
        //    //copy_info.style.display = 'none';
        //    //email_info.style.display = 'none';
        //}



        $('#OpenObjectiveLevelLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveobjectiveLevelLookupTableModal.open({ id: objective.objectiveLevelId, displayName: objective.objectiveLevelLevelName }, function (data) {
                _$objectiveInformationForm.find('input[name=objectiveLevelLevelName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=objectiveLevelId]').val(data.id);
            });
        });

        $('#ClearObjectiveLevelLevelNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=objectiveLevelLevelName]').val('');
            _$objectiveInformationForm.find('input[name=objectiveLevelId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveorganizationUnitLookupTableModal.open({ id: objective.organizationUnitId, displayName: objective.organizationUnitDisplayName }, function (data) {
                _$objectiveInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$objectiveInformationForm.find('input[name=organizationUnitId]').val('');
        });

        $('#OpenUserLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveuserLookupTableModal.open({ id: objective.userId, displayName: objective.userName }, function (data) {
                _$objectiveInformationForm.find('input[name=userName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=userId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=userName]').val('');
            _$objectiveInformationForm.find('input[name=userId]').val('');
        });

        $('#OpenTblTeamLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectivetblTeamLookupTableModal.open({ id: objective.teamId, displayName: objective.tblTeamTeamName }, function (data) {
                _$objectiveInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=teamId]').val(data.id);
            });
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

        $(".select2,#assignedTo").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        $("#objectiveLevelId").select2();


        $("#organizationUnitId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        //$("#userId").select2().on('select2:open', () => {


        //    //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
        //    $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        //})
        $("#teamId").select2().on('select2:open', () => {

            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a id="addTeam" style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add Team</a>');
        })

        $('#ClearTblTeamTeamNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=tblTeamTeamName]').val('');
            _$objectiveInformationForm.find('input[name=teamId]').val('');
        });

        $(document).on("change", "#teamId", function () {
            //alert($(this).val())
            $(".myTeam").html($("select[id='teamId'] option:selected").html())

            debugger;
            $this = this.value;

            var teamid = $("#TeamIdsave").val()
            $.ajax({
                url: abp.appPath + "App/objectives/GetTeamPic",
                type: 'POST',
                datatype: 'html',
                data: { id: $this },
                success: function (data) {
                    $(".team").show();
                    $(".team").html("");
                    $(".team").html(data);
                }

            });

        });

        $(document).on("change", '#isLinked', function () {
            if (this.checked) {
                _AddObjectiveModal.open();
            }
        });
        $(document).on("change", '#isUNLinked', function () {
            if (this.checked) {
                _AddUNObjectiveModal.open();
            }
        });
        var rows_selected1 = [];

        $(document).on("change", 'input[name="unobjective"]', function () {
            debugger;
            if (this.checked) {

                rows_selected1.push($(this).attr('value'))

            }
            else {
                rows_selected1.pop($(this).attr('value'))

            }
            $("#UNlnkobj").val(rows_selected1);
            $.ajax({
                url: abp.appPath + "App/objectives/UNLinkedObjective",
                type: 'POST',
                datatype: 'html',
                data: { ObjectiveId: rows_selected1 },
                success: function (data) {
                    $("#UNlinkedObj").html("");
                    $("#UNlinkedObj").html(data);

                }

            });


        });
        //$("#isLinked").change(function () {
        //    if (this.checked) {
        //        $.ajax({
        //            url: abp.appPath + "App/objectives/LinkedObjective",
        //            type: 'POST',
        //            datatype: 'html',
        //            data: { IsList: true },
        //            success: function (data) {
        //                $("#linkedObjList").html("");
        //                $("#linkedObjList").html(data);

        //            }

        //        });

        //    }
        //    else {
        //        $("#linkedObjList").html("");
        //    }
        //});



        // switch style change
        $('input[name="isTeam"]').change(function () {
            $this = $(this);
            debugger;
            if ($this.attr('value') === "1") {
                $("#Department").show();
                //   $("#User").show();
                $("#Team").hide();
                $(".team").hide();

            } else if ($this.attr('value') === "2") {
                $("#Department").hide();
                //   $("#User").hide();
                $("#Team").show();
                $(".team").show();

            }

        });

        $('input[name="isQuarterly"]').change(function () {
            //alert($(this).val())
            $this = $(this);
            debugger;

            if ($this.attr('value') === "2") {
                $("#From").show();
                $("#To").show();
                $("#Period").hide();
            } else if ($this.attr('value') === "1") {
                $("#From").hide();
                $("#To").hide();
                $("#Period").show();
            }

        });




        //function save(successCallback) {
        //    if (!_$objectiveInformationForm.valid()) {
        //        return;
        //    }
        //    if ($('#Objective_ObjectiveLevelId').prop('required') && $('#Objective_ObjectiveLevelId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('ObjectiveLevel')));
        //        return;
        //    }
        //    if ($('#Objective_OrganizationUnitId').prop('required') && $('#Objective_OrganizationUnitId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
        //        return;
        //    }
        //    if ($('#Objective_UserId').prop('required') && $('#Objective_UserId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
        //        return;
        //    }
        //    if ($('#Objective_TeamId').prop('required') && $('#Objective_TeamId').val() == '') {
        //        abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
        //        return;
        //    }
        //    debugger;
        //    $("#description").val(CKEDITOR.instances.description.getData())
        //    var IsQuar = $('input[type="radio"][id="Objective_IsQuarterly"]:checked').val();
        //    if (IsQuar == "1") {
        //        var period = $("#Objective_ObjectivePeriod").val();
        //        $("#datetimepicker1").data("DateTimePicker").date("30/11/2017 11:30");

        //    }

        //    var objective = _$objectiveInformationForm.serializeFormToObject();
        //    objective.agendaTask = getAllTasks(objective.Repeated);

        //    abp.ui.setBusy();
        //    //_objectivesService.createOrEdit(
        //    //    objective
        //    //).done(function () {
        //    //    abp.notify.info(app.localize('SavedSuccessfully'));
        //    //    abp.event.trigger('app.createOrEditObjectiveModalSaved');

        //    //    if (typeof (successCallback) === 'function') {
        //    //        successCallback();
        //    //    }
        //    //}).always(function () {
        //    //    abp.ui.clearBusy();
        //    //});
        //};


        function clearForm() {
            _$objectiveInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/Objectives";
            });
        });

        $(document).on("click", '.AIbutton', function () {
            // Show AI overlay instead of setBusy
            if (typeof ObjAI !== 'undefined' && ObjAI.show) {
                ObjAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingKeyResults'), 'keyResults');
            } else {
                abp.ui.setBusy();
            }

            $.ajax({
                url: abp.appPath + "App/objectives/GetKeyResult",
                type: 'POST',
                datatype: 'html',
                data: { data: CKEDITOR.instances.description.getData() },
                success: function (data) {
                    if (typeof ObjAI !== 'undefined' && ObjAI.hide) {
                        ObjAI.hide();
                    } else {
                        abp.ui.clearBusy();
                    }
                    $("#AIKR").html("");
                    $("#AIKR").html(data);
                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },
                        ready: function () {
                            // Init select2
                            debugger;
                            $(this).find('.approver').each(function (index) {
                                $(this).removeAttr('id');
                                $(this).select2({
                                    placeholder: "select user",
                                    allowClear: true,
                                    templateResult: formatState,
                                    templateSelection: formatState
                                });
                            });

                        },
                        show: function () {

                            $(this).slideDown();

                            $(this).find('.approver').each(function (index) {
                                $(this).removeAttr('id');
                                $(this).select2({
                                    placeholder: "select user",
                                    allowClear: true,
                                    templateResult: formatState,
                                    templateSelection: formatState
                                });
                            });

                        },

                        hide: function (deleteElement) {
                            //if (confirm('Are you sure you want to delete this element?')) {
                            $(this).slideUp(deleteElement);
                            //  }
                        },
                        //  isFirstItemUndeletable: true


                    });

                    $("#kt_repeater_1").find('.approver').each(function (index) {
                        $(this).removeAttr('id');
                        $(this).select2({
                            placeholder: "select user",
                            allowClear: true,
                            templateResult: formatState,
                            templateSelection: formatState
                        });
                    });
                }

            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        var _AddObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/objectives/LinkedObjectiveModal',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });
        var _AddUNObjectiveModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/objectives/UNLinkedObjectiveModal',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeams/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });

    });
})();







// three month with name



//$.fn.datepicker.dates['qtrs'] = {
//    days: ["Sunday", "Moonday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
//    daysShort: ["Sun", "Moon", "Tue", "Wed", "Thu", "Fri", "Sat"],
//    daysMin: ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"],
//    months: ["Q1", "Q2", "Q3", "Q4", "", "", "", "", "", "", "", ""],
//    monthsShort: ["Jan&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Feb&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Mar", "Apr&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;May&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Jun", "Jul&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Aug&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Sep", "Oct&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Nov&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Dec", "", "", "", "", "", "", "", ""],
//    today: "Today",
//    clear: "Clear",
//    format: "mm/dd/yyyy",
//    titleFormat: "MM yyyy",
//    /* Leverages same syntax as 'format' */
//    weekStart: 0
//};

//$('#example1').datepicker({
//    format: "MM yyyy",
//    minViewMode: 1,
//    autoclose: true,
//    language: "qtrs",
//    forceParse: false
//}).on("show", function (event) {

//    $(".month").each(function (index, element) {
//        if (index > 3) $(element).hide();
//    });

//});
