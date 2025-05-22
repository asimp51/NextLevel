(function ($) {
    app.modals.CreateOrEditTrainingModal = function () {


        var _modalManager;
                 var _$trainingsTable = $('#TrainingsTable');
                var _$skillSetTable = $('#SkillSetsTable');
        var _$trainingRequiredsTable = $('#TrainingRequiredsTable');

        
        var _trainingsService = abp.services.app.trainings;
        var _skillSetsService = abp.services.app.skillSets;
        var _skillSetResultsService = abp.services.app.skillSetResults;
        var _trainingRequiredsService = abp.services.app.trainingRequireds;

		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var _createOrEditModal2 = new app.ModalManager({
                viewUrl: abp.appPath + 'App/TrainingRequireds/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRequireds/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTrainingRequiredModal'
            });

            var _createOrEditModal1 = new app.ModalManager({
                viewUrl: abp.appPath + 'App/SkillSetResults/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetResults/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditSkillSetResultModal'
            });

            var _QuizModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Trainings/Quiz',
             //   scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetResults/_CreateOrEditModal.js',
                modalClass: 'QuizModal'
            });

            var _createOrEditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/TrainingRegisters/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTrainingRegisterModal'
            });

      


            $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr("href") // activated tab
                debugger;
                if (target == "#tab_direction-5") {
                    var todayDate = moment().startOf('day');
                    var YM = todayDate.format('YYYY-MM');
                    var YESTERDAY = todayDate.clone().subtract(1, 'day').format('YYYY-MM-DD');
                    var TODAY = todayDate.format('YYYY-MM-DD');
                    var TOMORROW = todayDate.clone().add(1, 'day').format('YYYY-MM-DD');
                    debugger;
                    var calendarEl = document.getElementById('calendar');
                    debugger;

                    var calendar = new FullCalendar.Calendar(calendarEl,
                        {
                            plugins: ['dayGrid', 'list', 'timeGrid', 'interaction', 'bootstrap'],
                            themeSystem: 'bootstrap',
                            timeZone: 'UTC',
                            //dateAlignment: "month", //week, month
                            buttonText:
                            {
                                today: 'today',
                                month: 'month',
                                week: 'week',
                                day: 'day',
                                list: 'list'
                            },
                            eventTimeFormat:
                            {
                                hour: 'numeric',
                                minute: '2-digit',
                                meridiem: 'short'
                            },
                            navLinks: true,
                            header:
                            {
                                left: 'prev,next today addEventButton',
                                center: 'title',
                                right: 'dayGridMonth,timeGridWeek,timeGridDay,listWeek'
                            },
                            footer:
                            {
                                left: '',
                                center: '',
                                right: ''
                            },
                            customButtons:
                            {
                                addEventButton:
                                {
                                    text: '+',
                                    click: function () {
                                        var dateStr = prompt('Enter a date in YYYY-MM-DD format');
                                        var date = new Date(dateStr + 'T00:00:00'); // will be in local time

                                        if (!isNaN(date.valueOf())) { // valid?
                                            calendar.addEvent(
                                                {
                                                    title: 'dynamic event',
                                                    start: date,
                                                    allDay: true
                                                });
                                            alert('Great. Now, update your database...');
                                        }
                                        else {
                                            alert('Invalid date.');
                                        }
                                    }
                                }
                            },
                            //height: 700,
                            editable: true,
                            eventLimit: true, // allow "more" link when too many events
                            views:
                            {
                                sevenDays:
                                {
                                    type: 'agenda',
                                    buttonText: '7 Days',
                                    visibleRange: function (currentDate) {
                                        return {
                                            start: currentDate.clone().subtract(2, 'days'),
                                            end: currentDate.clone().add(5, 'days'),
                                        };
                                    },
                                    duration:
                                    {
                                        days: 7
                                    },
                                    dateIncrement:
                                    {
                                        days: 1
                                    },
                                },
                            },
                            events: [],
                            /*eventClick:  function(info) {
                                $('#calendarModal .modal-title .js-event-title').text(info.event.title);
                                $('#calendarModal .js-event-description').text(info.event.description);
                                $('#calendarModal .js-event-url').attr('href',info.event.url);
                                $('#calendarModal').modal();
                                console.log(info.event.className);
                                console.log(info.event.title);
                                console.log(info.event.description);
                                console.log(info.event.url);
                            },*/
                            /*viewRender: function(view) {
                                localStorage.setItem('calendarDefaultView',view.name);
                                $('.fc-toolbar .btn-primary').removeClass('btn-primary').addClass('btn-outline-secondary');
                            },*/

                        });
                    debugger;

                    calendar.render();
                    //$.ajax({
                    //    url: abp.appPath + "App/FiveWhies/ViewFiveWhy",
                    //    type: 'POST',
                    //    datatype: 'html',
                    //    async: false,
                    //    data: { id: $("#FiveId").val(), Type: $("#rcaMethod").val() },
                    //    success: function (data) {

                    //        $("#WhysTables").html("");
                    //        $("#WhysTables").html(data);
                    //    }

                    //});

                }
            });

            var collapsedGroups = {};

            var dataTable1 = _$skillSetTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,
                order: [[2, 'asc']],
                listAction: {
                    ajaxFunction: _skillSetsService.getAllUserSkillSets,
                    inputFilter: function () {
                        return {
                            filter: $('#SkillSetsTableFilter').val(),
                            titleFilter: $('#TitleFilterId').val(),
                            minTargetFilter: $('#MinTargetFilterId').val(),
                            maxTargetFilter: $('#MaxTargetFilterId').val(),
                            minTrainToFilter: $('#MinTrainToFilterId').val(),
                            maxTrainToFilter: $('#MaxTrainToFilterId').val(),
                            userId: $('#userId').val()

                        };
                    },

                  
                },
                "fnCreatedRow": function (nRow, aData, iDataIndex) {
                    $(nRow).attr('id', "ss" + aData.skillSet.id);
                },
                rowGroup: {
                    // Uses the 'row group' plugin
                    dataSrc: "categoryName",
                    startRender: function (rows, group) {
                        var collapsed = !!collapsedGroups[group];
                        rows.nodes().each(function (r) {
                            r.style.display = collapsed ? 'none' : '';

                            //r.style.display = 'none';
                            //if (collapsed) {
                            //    r.style.display = '';
                            //}
                        });

                        // Add category name to the <tr>. NOTE: Hardcoded colspan
                        return $('<tr/>')
                            .append('<td colspan="5" style="font-weight:700;color:#000">' + (group == "" ? "No Category" : group) + ' (' + rows.count() + ')</td>')
                            .attr('data-name', group)
                            .toggleClass('collapsed', collapsed);
                    }
                },
                columnDefs: [

                    {
                        //width: 120,
                        targets: 5,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                //        render: function (data, type, full, meta) {
                //            debugger;
                //            return '\
                //	<div class="input-group-append">\
                //                           <ul class="dropdown-menu">\
                //                       <li><a  onclick="AddFunction("' + full.skillSet + '"); return false;" class="AddSkillsetButton"><i class="fas fa-book-open pr-2"></i>' + app.localize('AddAssessment') + '</a></li>\
                //                         <li><a style="'+ (full.skillSet.userSkillSetCount == 0 ? "display:none" : "display:inline")+ '" class="EditSkillsetButton" id=' + full.skillSet.id + '><i class="fas fa-edit pr-2"></i>' + app.localize('EditAssessment') + '</a></li>\
                //                        </ul >\
                //                    <button class="btn1 btn-xs dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="false" aria-expanded="false">\
                //                    <i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>\
                //                       </button></div >\
                //';
                //        },

                        rowAction: {
                            cssClass: '',
                            text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                            items: [
                                //{
                                //                          text: app.localize('View'),
                                //                          iconStyle: 'far fa-eye mr-2',
                                //                          action: function (data) {
                                //                              _viewSkillSetModal.open({ id: data.record.skillSet.id });
                                //                          }
                                //                  },
                                {
                                    text: app.localize('AddAssessment'),
                                    iconStyle: 'fas fa-plus-square mr-2',
                                    //visible: function () {
                                    //    return _permissions.edit;
                                    //},
                                    action: function (data) {
                                        
                                        if (data.record.skillSet.userSkillSetCount == 0)
                                            _createOrEditModal1.open({ id: data.record.skillSet.resultId, skillSetId: data.record.skillSet.id, userId: data.record.skillSet.userId, parentId: null, title: data.record.skillSet.title, UserName: $("#TraineeName").text() });
                                        else {
                                            _createOrEditModal1.open({ id: 0, skillSetId: data.record.skillSet.id, userId: data.record.skillSet.userId, parentId: data.record.skillSet.resultId, title: data.record.skillSet.title, UserName: $("#TraineeName").text() });
                                        }
                                    }
                                },
                                {
                                    text: app.localize('EditAssessment'),
                                    iconStyle: 'fas fa-edit mr-2',
                                    visible: function (data) {
                                        if (data.record.skillSet.userSkillSetCount > 0) {
                                            return true;

                                        }
                                        else {
                                            return false;

                                        }
                                    },
                                    action: function (data) {
                                        _createOrEditModal1.open({ id: data.record.skillSet.resultId, skillSetId: data.record.skillSet.id, userId: data.record.skillSet.userId, title: data.record.skillSet.title, UserName: $("#TraineeName").text() });
                                    }
                                },
                                //{
                                //    text: app.localize('Delete'),
                                //    iconStyle: 'far fa-trash-alt mr-2',
                                //    visible: function (data) {
                                //        if (data.record.skillSet.resultId != null) {
                                //            return true;

                                //        }
                                //        else {
                                //            return false;

                                //        }
                                //    },
                                //    action: function (data) {
                                //        deleteSkillSetResult(data.record.skillSet.resultId);
                                //    }
                                //}
                            ]
                        }
                    },
                    {
                        'targets': 0,
                        "class": 'details-control',
                        "orderable": false,
                        "data": null,
                        "defaultContent": ''

                    },
                    {
                        targets: 1,
                        data: "skillSet.title",
                        name: "title"
                    },
                    {
                        targets: 6,
                        data: null,
                        "defaultContent": ''
                    },
                    {
                        targets: 2,
                        data: "categoryName",
                        name: "SkillsetCategoryId",
                        visible: false

                    },
                    {
                        targets: 3,
                        data: "skillSet.competencyMatrixId",
                        name: "competencyMatrixId",
                        render: (data, type, row, meta) => {
                            var Type = {
                                1:
                                {
                                    'title': '0',
                                    'class': 'label kt-badge kt-badge--1 kt-badge--inline'
                                },
                                2:
                                {
                                    'title': '1',
                                    'class': 'label kt-badge kt-badge--2 kt-badge--inline'
                                },
                                3:
                                {
                                    'title': '2',
                                    'class': 'label kt-badge kt-badge--3 kt-badge--inline'
                                },
                                4:
                                {
                                    'title': '3',
                                    'class': 'label kt-badge kt-badge--4 kt-badge--inline'
                                },
                                5:
                                {
                                    'title': '4',
                                    'class': 'label kt-badge kt-badge--5 kt-badge--inline'
                                },



                            };
                            if (typeof Type[data] === 'undefined') {
                                return '';
                            }
                            return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                        }

                    },
                    {
                        targets: 4,
                        data: "skillSet.managerAssessmentId",
                        name: "managerAssessmentId",
                        render: (data, type, row, meta) => {
                            var Type = {
                                1:
                                {
                                    'title': '0',
                                    'class': 'label kt-badge kt-badge--1 kt-badge--inline'
                                },
                                2:
                                {
                                    'title': '1',
                                    'class': 'label kt-badge kt-badge--2 kt-badge--inline'
                                },
                                3:
                                {
                                    'title': '2',
                                    'class': 'label kt-badge kt-badge--3 kt-badge--inline'
                                },
                                4:
                                {
                                    'title': '3',
                                    'class': 'label kt-badge kt-badge--4 kt-badge--inline'
                                },
                                5:
                                {
                                    'title': '4',
                                    'class': 'label kt-badge kt-badge--5 kt-badge--inline'
                                },



                            };
                            if (row.skillSet.managerAssessmentId == null) { 
                                if (typeof Type[row.skillSet.selfAssessmentId] === 'undefined') {
                                    return '';
                                }
                                else {
                                    return '<span class="' + Type[row.skillSet.selfAssessmentId].class + '">' + Type[row.skillSet.selfAssessmentId].title + '</span>';

                                }
                        }
                        else{
                                if (typeof Type[row.skillSet.managerAssessmentId] === 'undefined') {
                                    return '';
                                }
                                else {
                                    return '<span class="' + Type[row.skillSet.managerAssessmentId].class + '">' + Type[row.skillSet.managerAssessmentId].title + '</span>';

                                }
                        }


                        }


                    },
                    {
                        targets: 5,
                        data: "skillSet.managerAssessmentId",
                        name: "managerAssessmentId"
                    },
                   
                   
              

                ]
            });
            function deleteSkillSetResult(skillSetResult) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _skillSetResultsService.delete({
                                id: skillSetResult.id
                            }).done(function () {
                                getSkillSets(true);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }
            function getSkillSets() {
                dataTable1.ajax.reload();
            }

            abp.event.on('app.createOrEditSkillSetModalSaved', function () {
                getSkillSets();
            });



            $('#SkillSetsTable tbody').on('click', 'tr.dtrg-start', function () {
                var name = $(this).data('name');
                collapsedGroups[name] = !collapsedGroups[name];
                dataTable1.draw(false);
            });
            //$(document).on('click','.AddSkillsetButton', function () {
            //    var name = $(this);
            //    alert(name);
            //});
            function AddFunction(data) {
                if (data.skillSet.userSkillSetCount == 0)
                            _createOrEditModal1.open({ id: data.skillSet.resultId, skillSetId: data.skillSet.id, userId: data.skillSet.userId, parentId: null });
                          else {
                               _createOrEditModal1.open({ id: data.skillSet.resultId, skillSetId: data.skillSet.id, userId: data.skillSet.userId, parentId: data.skillSet.resultId });
                         }
            }

        //    _createOrEditModal1

            $('#SkillSetsTable tbody').on('click', 'tr.group-start', function () {
                var name = $(this).data('name');
                collapsedGroups[name] = !collapsedGroups[name];
                dataTable1.draw(false);
            });

            $('#SkillSetsTable tbody').on('click', 'td.details-control', function () {
                var tr = $(this).closest('tr');
                var row = dataTable1.row(tr);

                if (row.child.isShown()) {
                    row.child.hide();
                    tr.removeClass('shown');
                }
                else {
                    if (dataTable1.row('.shown').length) {
                        $('.details-control', dataTable1.row('.shown').node()).click();
                    }

                    row.child(format(row.data())).show();
                    tr.addClass('shown');

                }
            });

           
            function format(rowData) {
            
                var div = $('<div/>')
                    .addClass('loading')
                    .text('Loading...');
                //   abp.ui.setBusy();
                const Type = {
                    1: { title: '0', class: 'label kt-badge kt-badge--1 kt-badge--inline' },
                    2: { title: '1', class: 'label kt-badge kt-badge--2 kt-badge--inline' },
                    3: { title: '2', class: 'label kt-badge kt-badge--3 kt-badge--inline' },
                    4: { title: '3', class: 'label kt-badge kt-badge--4 kt-badge--inline' },
                    5: { title: '4', class: 'label kt-badge kt-badge--5 kt-badge--inline' }
                };

                // Helper function to render assessment values
                const renderAssessment = (value) => {
                    if (!value || typeof Type[value] === 'undefined') return '';
                    return `<span class="${Type[value].class}">${Type[value].title}</span>`;
                };
                debugger
                var $table = $("<table/>", {
                    id: "RiskList",
                    class: "table m-0 table-sm table-striped table-light table-bordered table-hover w-100 table-responsive-sm table-responsive-ms table-responsive-lg table-responsive-xl"
                });


                $.each(rowData.skillSet.skillSetResults, function (j, skillSetResults) {


                    // Determine which assessment to show (manager or self)
                    const managerAssessment = skillSetResults.managerAssessmentId;
                    const showAssessment = managerAssessment !== null ? managerAssessment : skillSetResults.selfAssessmentId;
                        var $row = $("<tr/>", {
                            id: skillSetResults.id
                        });


                        $row.append($("<td/>", {
                            id: skillSetResults.id,
                            style :"padding: 8px; width: 33%;"
                        }).html(rowData.skillSet.title));

                    $row.append($("<td/>", {
                        id: skillSetResults.id,
                        style: "padding: 8px; font-weight: bold; width: 20%;"
                    }).html(renderAssessment(rowData.skillSet.competencyMatrixId)));

                    $row.append($("<td/>", {
                        id: skillSetResults.id,
                        style: "padding: 8px; font-weight: bold; width: 20%;"
                    }).html(renderAssessment(showAssessment)));

                    $row.append($("<td/>", {
                        id: skillSetResults.id,
                        style: "padding: 8px; font-weight: bold; width: 20%;"
                    }).html(""));


                    $row.append(
                        $("<td/>", {
                            id: skillSetResults.id,
                            style: "padding: 8px; width: 20%; text-align: center;"
                        }).append(
                            $("<a/>", {
                                href:"javascript: void(0); ",
                                class: "btn btn-sm  btn-icon btn-inline-block",
                                html: '<i class="fas fa-eye"></i>',
                                click: function () {
                                    _createOrEditModal1.open({
                                        id: skillSetResults.id,
                                        skillSetId: rowData.skillSet.id,
                                        userId: rowData.skillSet.userId,
                                        title: rowData.skillSet.title,
                                        UserName: $("#TraineeName").text()
                                    });
                                }
                            })
                        )
                    );


                        $table.append($row);
                       
                    });
             
            
              
              
                div.html($table).removeClass('loading');
                div.addClass('detaildata')
              
                return div;

            }

            function getCompetencyTitle(level) {
                const levels = {
                    1: '0 - No Experience',
                    2: '1 - Basic Knowledge',
                    3: '2 - Limited Experience',
                    4: '3 - Practically Applied',
                    5: '4 - Expert'
                };
                return levels[level] || 'Not Rated';
            }

            var dataTable = _$trainingsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,
                order: [[2, 'asc']],

                listAction: {
                    ajaxFunction: _trainingsService.getAllUserTraining,
                    inputFilter: function () {
                        return {
                            filter: $('#SkillSetsTableFilter').val(),
                            titleFilter: $('#TitleFilterId').val(),
                            minTargetFilter: $('#MinTargetFilterId').val(),
                            maxTargetFilter: $('#MaxTargetFilterId').val(),
                            minTrainToFilter: $('#MinTrainToFilterId').val(),
                            maxTrainToFilter: $('#MaxTrainToFilterId').val(),
                            userId: $('#userId').val()

                        };
                    }
                },
                "fnCreatedRow": function (nRow, aData, iDataIndex) {
                    $(nRow).attr('id', "t" + aData.training.id);
                },
                rowGroup: {
                    // Uses the 'row group' plugin
                    dataSrc: "skillSet",
                    startRender: function (rows, group) {
                        var collapsed = !!collapsedGroups[group];
                        debugger;
                        rows.nodes().each(function (r) {
                            r.style.display = collapsed ? 'none' : '';

                            //r.style.display = 'none';
                            //if (collapsed) {
                            //    r.style.display = '';
                            //}
                        });

                        // Add category name to the <tr>. NOTE: Hardcoded colspan
                        return $('<tr/>')
                            .append('<td colspan="5" style="font-weight:700;color:#000">' + (group == "" ? "No Category" : group) + ' (' + rows.count() + ')</td>')
                            .attr('data-name', group)
                            .toggleClass('collapsed', collapsed);
                    }
                },
                columnDefs: [

                    {
                        //width: 120,
                        targets: 5,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                        rowAction: {
                            cssClass: '',
                            text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                            items: [
                            
                                {
                                    text: app.localize('LogNewTraining'),
                                    iconStyle: 'far fa-edit mr-2',
                                    //visible: function () {
                                    //    return _permissions.edit;
                                    //},
                                    action: function (data) {
                                        if (data.record.userTrainingCount == 0)
                                            _createOrEditModal.open({ id: data.record.training.registerId, trainingId: data.record.training.id, userId: data.record.training.userId, parentId: null, title: data.record.training.title ,IsParticipants :false});
                                        else {
                                            _createOrEditModal.open({ id: 0, trainingId: data.record.training.id, userId: data.record.training.userId, parentId: data.record.training.registerId, title: data.record.training.title, IsParticipants: false });
                                        }
                                    }
                                },
                                {
                                    text: app.localize('EditExistingTraining'),
                                    iconStyle: 'far fa-edit mr-2',
                                    visible: function (data) {
                                        if (data.record.userTrainingCount > 0) {
                                            return true;

                                        }
                                        else {
                                            return false;

                                        }
                                    },
                                    action: function (data) {
                                        _createOrEditModal.open({ id: data.record.training.registerId, trainingId: data.record.training.id, userId: data.record.training.userId });

                                    }
                                },
                                {
                                    text: app.localize('AddBooking'),
                                    iconStyle: 'far fa-trash-alt mr-2',
                                    visible: function () {
                                        return false;
                                    },
                                    action: function (data) {
                                       // deleteSkillSet(data.record.skillSet);
                                    }
                                }]
                        }
                    },
                    {
                        'targets': 0,
                        "class": 'details-control',
                        "orderable": false,
                        "data": null,
                        "defaultContent": ''

                    },
                    {
                        targets: 1,
                        data: "training.title",
                        name: "title",
                        render: function (userName, type, row, meta) {
                            if (row.training.isRequired == 1 && (row.training.registerId == 0 || row.training.registerId == null))
                            return row.training.title + '<span style="font-size: 1em; color: rgb(241, 9, 9);"><i class="fas fa-flag"></i> </span>';
                            else if (row.training.registerId != 0)
                                return row.training.title + '<span style="font-size: 1em; color: rgb(67,193,45);"><i class="fas fa-flag"></i> </span>';
                            else
                                return row.training.title
                            //return moment(creationTime).format('L LT');
                        }
                    },
                    {
                        targets: 2,
                        data: "skillSet",
                        name: "skillSetId",
                        visible: false

                    },
                    {
                        targets: 6,
                        data: null,
                        "defaultContent": ''
                    },
                    {
                        targets: 3,
                        data: "training.expiry",
                        render: function (expiry) {
                            if (expiry)
                                return moment.utc(expiry).local().format('L LT');
                            else
                                return "";
                        }
                    },
                    {
                        targets: 4,
                        data: "training.notes",
                        name: "notes"
                    },
                    {
                        targets: 5,
                        data: "training.booking",
                        name: "booking",
                       
                    },

                ]
            });


            $('#TrainingsTable tbody').on('click', 'td.details-control', function () {
                var tr = $(this).closest('tr');
                var row = dataTable.row(tr);

                if (row.child.isShown()) {
                    row.child.hide();
                    tr.removeClass('shown');
                }
                else {
                    if (dataTable.row('.shown').length) {
                        $('.details-control', dataTable.row('.shown').node()).click();
                    }

                    row.child(format1(row.data())).show();
                    tr.addClass('shown');

                }
            });


            function format1(rowData) {
                debugger;

                var div = $('<div/>')
                    .addClass('loading')
                    .text('Loading...');
                //   abp.ui.setBusy();
               
                // Helper function to render assessment values
                
                debugger
                var $table = $("<table/>", {
                    id: "RiskList1",
                    class: "table m-0 table-sm table-striped table-light table-bordered table-hover w-100 table-responsive-sm table-responsive-ms table-responsive-lg table-responsive-xl"
                });


                $.each(rowData.training.trainingRegisters, function (j, trainingRegisters) {



                    var $row = $("<tr/>", {
                        id: trainingRegisters.id
                    });


                    $row.append($("<td/>", {
                        id: trainingRegisters.id,
                        style: "padding: 8px; width: 33%;"
                    }).html(rowData.training.title));


                    if (trainingRegisters.expiry) { 
                    $row.append($("<td/>", {
                        id: trainingRegisters.id,
                        style: "padding: 8px; font-weight: bold; width: 20%;"
                    }).html(moment.utc(trainingRegisters.expiry).local().format('L LT')));
                }                
                    else
                    {
                        return "";
                        $row.append($("<td/>", {
                            id: trainingRegisters.id,
                            style: "padding: 8px; font-weight: bold; width: 20%;"
                        }).html(""));
                    }
                    $row.append($("<td/>", {
                        id: trainingRegisters.id,
                        style: "padding: 8px; font-weight: bold; width: 20%;"
                    }).html(trainingRegisters.notes));

                    $row.append($("<td/>", {
                        id: trainingRegisters.id,
                        style: "padding: 8px; font-weight: bold; width: 20%;"
                    }).html(trainingRegisters.booking));


                    $row.append(
                        $("<td/>", {
                            id: trainingRegisters.id,
                            style: "padding: 8px; width: 20%; text-align: center;"
                        }).append(
                            $("<a/>", {
                                href: "javascript: void(0); ",
                                class: "btn btn-sm  btn-icon btn-inline-block",
                                html: '<i class="fas fa-eye"></i>',
                                click: function () {
                                    _createOrEditModal.open({ id: trainingRegisters.id, trainingId: rowData.training.id, userId: rowData.training.userId });

                                }
                            })
                        )
                    );


                    $table.append($row);

                });




                div.html($table).removeClass('loading');
                div.addClass('detaildata')

                return div;

            }

            var dataTable2 = _$trainingRequiredsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,

                listAction: {
                    ajaxFunction: _trainingRequiredsService.getAll,
                    inputFilter: function () {
                        return {
                            filter: $('#TrainingRequiredsTableFilter').val(),
                            titleFilter: $('#TitleFilterId').val(),
                            descriptionFilter: $('#DescriptionFilterId').val(),
                            userNameFilter: $('#UserNameFilterId').val(),
                            userId: $('#userId').val()

                        };
                    }
                },
                columnDefs: [

                    {
                        //width: 120,
                        targets: 1,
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
                                    iconStyle: 'far fa-edit mr-2',
                                    //visible: function () {
                                    //    return _permissions.edit;
                                    //},
                                    action: function (data) {
                                        _createOrEditModal2.open({ id: data.record.trainingRequired.id });
                                    }
                                },
                                {
                                    text: app.localize('Delete'),
                                    iconStyle: 'far fa-trash-alt mr-2',
                                    //visible: function () {
                                    //    return _permissions.delete;
                                    //},
                                    action: function (data) {
                                        deleteTrainingRequired(data.record.trainingRequired);
                                    }
                                }]
                        }
                    },
                    {
                        targets: 0,
                        data: "trainingRequired.title",
                        name: "title"
                    },
                    //{
                    //    targets: 3,
                    //    data: "trainingRequired.description",
                    //    name: "description"
                    //},
                    //{
                    //    targets: 4,
                    //    data: "userName",
                    //    name: "userFk.name"
                    //}
                ]
            });

            function getTrainingRequireds() {
                dataTable2.ajax.reload();
            }
            abp.event.on('app.createOrEditTrainingRequiredModalSaved', function () {
                getTrainingRequireds();
            });
            function getTrainingRegisters() {
                dataTable.ajax.reload();
            }

            //table = document.querySelector('#FileHistoryVersion1');

            //const filesListOptions = {
            //    "info": false,
            //    'order': [],
            //    serverSide: false,
            //    "deferLoading": [57, 100],
            //    'pageLength': 5,
            //    "lengthChange": false,
            //    'ordering': false,
            //    bFilter: false,
            //    'columns': [
            //        { data: 'filename' },

            //        { data: 'action' },
            //    ],
            //    'language': {
            //        emptyTable: `<div class="d-flex flex-column flex-center">
            //                                                                                                                                                                                                                                                                                                                                                                                                                                                        <img src="${abp.appPath}wwwroot/Images/5.png" class="mw-400px" />
            //                                                                                                                                                                                                                                                                                                                                                                                                                                                        <div class="fs-1 fw-bolder text-dark mb-4">No items found.</div>
            //                                                                                                                                                                                                                                                                                                                                                                                                                                                        <div class="fs-6">Start creating new folders or uploading a new file!</div>
            //                                                                                                                                                                                                                                                                                                                                                                                                                                                    </div>`
            //    },
            //    conditionalPaging: true
            //};
            //$(table).dataTable(filesListOptions);
            $(document).on("click", ".quiz", function (event) {
                event.stopImmediatePropagation();

                debugger
                var path = this.id;
                var title = this.title;
                var id = $(this).data("id");

                _QuizModal.open({Id:id, Path: path, Title: title });
            }); 
            $('#CreateNewTrainingRequiredButton').click(function () {
                _createOrEditModal2.open();
            });    
            abp.event.on('app.createOrEditTrainingRegisterModalSaved', function () {
                getTrainingRegisters();
            });
            function deleteTrainingRequired(trainingRequired) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _trainingRequiredsService.delete({
                                id: trainingRequired.id
                            }).done(function () {
                                getTrainingRequireds(true);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }


        };
      

        this.save = function () {
            if (!_$trainingInformationForm.valid()) {
                return;
            }

            

            var training = _$trainingInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _trainingsService.createOrEdit(
				training
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTrainingModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);