(function () {
    $(function () {

        var _$risksTable = $('#RisksTable');
        var _risksService = abp.services.app.risks;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Risks.Create'),
            edit: abp.auth.hasPermission('Pages.Risks.Edit'),
            'delete': abp.auth.hasPermission('Pages.Risks.Delete')
        };



        var _viewRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/GetReport',
            modalClass: 'ViewRiskModal'
        });
        var _viewRiskSummaryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/GetSummaryModal',
            modalClass: 'ViewRiskSummaryModal'
        });
        var _viewTreeModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Risks/GetRiskAssessment',
            modalClass: 'ViewTreeModal'
        });
        var _viewHeatMapModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/GetHeatMap',
            modalClass: 'ViewHeatMapModal'
        });
        var _viewDashboard = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/Risks/Dashbaord',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Risks/_RiskDashboardModal.js',
            modalClass: 'ViewDashboard'
        });

        var _viewAppetiteSummary = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskAppetites/RiskSummery',
            modalClass: 'ViewAppetiteSummary'
        });
        var _sendEmailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/SendEmail',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
            modalClass: 'SendEmailModal'
        });
        abp.event.on('app.SendEmail', function () {
            r
            _sendEmailModal.open();
        });
        $(document).on('click', '.rpt', function () {

            _viewRiskModal.open({ Id: this.id });
        });

        $(document).on('click focus', '#RiskList td .AIbutton', function (e) {

            //   abp.ui.setBusy();
            var id = this.id;
            var rowId = this.dataset.row;
            var hazard = $("#h" + id).text();
            var activity = $("#a" + rowId).text();
            var inherent = $("#i" + id).text();
            var residual = $("#r" + id).text();
            var trend = $("#t" + id + "> i").attr("class");
            var control = $("#c" + id + " span").text();;
            var task = $("#t" + id + "> span").text();

            _viewRiskSummaryModal.open({ Activity: activity, Hazard: hazard, Rating: residual });

            e.stopImmediatePropagation();
            setTimeout(function () {
                startEventSource(activity, hazard, inherent, residual, trend, control, task);
            }, 2000);




        });

        // Define the EventSource setup code in a function  
        function startEventSource(activity, hazard, inherent, residual, trend, control, task) {
            var source = new EventSource(abp.appPath + "App/Risks/GetSummary?Activity=" + activity + "&Hazard=" + hazard + "&Inherent=" + inherent + "&Residual=" + residual + "&Trend=" + trend + "&Control=" + control + "&Task=" + task);
            source.onmessage = function (event) {

                if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    source.close(); // stop retry  
                }
                if (event.data == ":") {
                    CKEDITOR.instances['Summary'].insertHtml(event.data);
                    CKEDITOR.instances['Summary'].insertHtml("<br>");
                } else if (event.data.indexOf("Recomme") != -1) {
                    CKEDITOR.instances['Summary'].insertHtml("<br>");
                    CKEDITOR.instances['Summary'].insertHtml("<br>");
                    CKEDITOR.instances['Summary'].insertHtml(event.data);
                } else if ($.isNumeric(event.data)) {
                    CKEDITOR.instances['Summary'].insertHtml("<br>");
                    CKEDITOR.instances['Summary'].insertHtml(event.data);
                } else if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    // Do nothing, as the source will be closed  
                } else {
                    CKEDITOR.instances['Summary'].insertHtml(event.data);
                }
            }
        }




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$risksTable.DataTable({
            paging: true,
            serverSide: true,
            //    processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _risksService.getAll,
                inputFilter: function () {

                    return {
                        filter: $('#RisksTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                        maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                        minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                        maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                        //minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
                        //maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
                        riskAutoCodeFilter: $('#riskAutoCode').val(),
                        organizationUnitDisplayNameFilter1: $('#departmentId').val(),
                        riskAssessmentTypeFilter: $('#riskAssessmentType').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),

                    };
                }
            },

            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Ri" + aData.risk.id);
            },

            columnDefs: [


                {
                    // width: 120,
                    targets: 8,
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
                                    window.location = "/App/Risks/CreateOrEdit/" + data.record.risk.id;
                                },
                                iconStyle: "fas fa-edit pr-2"

                            },

                            {
                                text: app.localize('Report'),
                                action: function (data) {

                                    window.open("/App/Risks/Report/" + data.record.risk.id, '_blank');

                                    //   _viewRiskModal.open({ Id: data.record.risk.id });

                                },
                                iconStyle: "fas fa-print pr-2"
                            },
                            {
                                text: app.localize('ExportToWord'),
                                action: function (data) {
                                    window.location.href = abp.appPath + "App/Risks/ExportRiskAssessmentToWord?riskId=" + data.record.risk.id;
                                },
                                iconStyle: "fas fa-file-word pr-2"
                            },
                            {
                                text: app.localize('ExportToPDF'),
                                action: function (data) {
                                    window.location.href = abp.appPath + "App/Risks/ExportRiskAssessmentToPdf?riskId=" + data.record.risk.id;
                                },
                                iconStyle: "fas fa-file-pdf pr-2"
                            },
                            {
                                text: app.localize('RiskCorrelation'),
                                action: function (data) {
                                    _viewTreeModal.open({ RiskId: data.record.risk.id, RiskCode: data.record.risk.autoCode, IsTree: true });

                                },
                                iconStyle: "fas fa-network-wired pr-2"
                            },
                            {
                                text: app.localize('HeatMap'),
                                action: function (data) {
                                    ;
                                    _viewHeatMapModal.open({ RiskId: data.record.risk.id, RiskCode: data.record.risk.autoCode, RiskMatrixToolId: data.record.risk.riskMatrixToolId });

                                },
                                iconStyle: "fas fa-h-square pr-2"
                            },
                            {
                                text: app.localize('RiskAppetiteStatement'),
                                //visible: function () {
                                //    return _permissions.delete;
                                //},
                                action: function (data) {
                                    _viewAppetiteSummary.open({ IsContainer: false });
                                },
                                iconStyle: "fas fa-file-alt pr-2"
                            },
                            //{
                            //    text: app.localize('Dashboard'),
                            //    //visible: function () {
                            //    //    return _permissions.delete;
                            //    //},
                            //    action: function (data) {
                            //        _viewDashboard.open({ Id: data.record.risk.id });
                            //    },
                            //    iconStyle: "fas fa-window-restore pr-2"
                            //},
                            {
                                text: 'Risk Detail Dashboard',
                                action: function (data) {
                                    _viewDashboard.open({ Id: data.record.risk.id });
                                    //  window.location.href = '/App/Risks/RiskDetailDashboard?id=' + data.record.risk.id;
                                },
                                iconStyle: "fas fa-chart-line pr-2"
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRisk(data.record.risk.id);
                                },
                                iconStyle: "fas fa-trash-alt pr-2"
                            },
                        ]
                    }
                },
                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''

                    // 'targets': 0,

                    //'render': function (data, type, row, meta) {
                    //    if (type === 'display') {
                    //        data = '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>';
                    //    }

                    //    return data;
                    //},
                    //'checkboxes': {
                    //    'selectRow': true,
                    //    'selectAllRender': '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>'
                    //}
                },
                {
                    targets: 1,
                    data: "risk.autoCode",
                    name: "autoCode"
                },
                {
                    targets: 2,
                    data: "risk.title",
                    name: "title"
                },
                //{
                //	targets: 2,
                //	 data: "risk.description",
                //	 name: "description"   
                //},
                {
                    targets: 3,
                    data: "risk.riskType",
                    name: "riskType",
                    render: (data, type, row, meta) => {
                        var Category = {
                            1:
                            {
                                'title': 'Project Risk',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Departmental Risk',
                                'class': 'badge-success'
                            },
                            3:
                            {
                                'title': 'Enterprise Risk',
                                'class': 'badge-warning'
                            },


                        };
                        if (typeof Category[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + Category[data].title + '</span>';


                    }

                },
                {
                    targets: 4,
                    sortable: false,
                    data: "team",
                    name: "team",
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
                            return "";

                        }

                    }
                },


                {
                    targets: 5,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 6,
                    data: "risk.creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                },
                {
                    targets: 7,
                    data: "risk.nextRiskDate",
                    name: "nextRiskDate",
                    render: function (dueDate) {
                        if (dueDate) {
                            const formattedDate = moment(dueDate).format('L');
                            const today = moment();
                            const dueDateMoment = moment(dueDate);
                            const remainingDays = dueDateMoment.diff(today, 'days');

                            if (remainingDays > 60) {
                                return `<span class="" style="font-size: 1.2em; color: #1DD1A1;"><i class='fas fa-clock mr-1'></i></span>${remainingDays} days left`;
                            } else if (remainingDays <= 60 && remainingDays > 0) {
                                return `<span class="" style="font-size: 1.2em; color: orange"><i class='fas fa-clock mr-1'></i></span>${Math.abs(remainingDays)} days left`;
                            } else if (remainingDays < 0) {
                                return `<span class="" style="font-size: 1.2em; color: red;"><i class='fas fa-clock mr-1'></i></span>${Math.abs(remainingDays)} days overdue`;
                            } else {
                                return `<span class="" style="font-size: 1.2em; color: cornflowerblue;"><i class='fas fa-clock mr-1'></i></span> Today`;
                            }
                        }
                        return "";
                    }

                },
            ]
        });

        $('#searchRisk').click(function () {
            ;
            dataTable.ajax.reload();
        });


        $('#RisksTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        $('#RisksTable tbody').on('click', 'td.details-control', function () {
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

                row.child(format(row.data())).show();
                tr.addClass('shown');

            }
        });

        function format(rowData) {
            ;
            var id = rowData.risk.id;

            $("#riskMatrixToolId").val(rowData.risk.riskMatrixToolId);
            $("#MasterRecordId").val(id);
            var record;

            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            //   abp.ui.setBusy();

            var $table = $("<table/>", {
                id: "RiskList",
                class: "table m-0 table-sm table-striped table-light table-bordered table-hover w-100 table-responsive-sm table-responsive-ms table-responsive-lg table-responsive-xl"
            });

            var $thead = $("<thead/>", {
                style: "background-color: #cbc3c7f7"
            });

            var $headerRow = $("<tr/>");
            var headers = [app.localize("Activity"), app.localize("Hazard"), app.localize("Controls"), app.localize("InherentRiskRatingName"), app.localize("CurrentRiskRatingName"), app.localize("ResidualRiskRatingName"), app.localize("Trend"), app.localize("ControlEffectiveness"), app.localize("OpenTask"), app.localize("Summary")];

            $.each(headers, function (index, value) {
                $headerRow.append($("<th/>").text(value));
            });

            $thead.append($headerRow);
            $table.append($thead);

            $.each(rowData.riskActivities, function (j, activity) {
                var i = 0;
                $.each(activity.riskHazards, function (k, hazard) {
                    var $row = $("<tr/>", {
                        id: activity.id,
                        "data-title": activity.activity
                    });

                    if (i === 0) {
                        $row.append($("<td/>", {
                            id: "a" + j,
                            rowspan: activity.riskHazards.length
                        }).text(activity.activity));
                    }

                    $row.append($("<td/>", {
                        id: "h" + hazard.id,
                        "data-rId": hazard.id
                    }).html(hazard.description + ' <span style="font-size: 1em; color: #f10909; display: none" id="RS' + hazard.id + '"><img width="20px" src="/Images/exclamation-mark.png"/></span>'));

                    var controlCount = (hazard.riskControlCount ? hazard.riskControlCount : 0) + (hazard.riskMitigationCount ? hazard.riskMitigationCount : 0);
                    var $controlTd = $("<td/>", {
                        align: "center",
                        class: "demo",
                        "data-rId": hazard.id
                    });

                    if (controlCount > 0) {
                        $controlTd.append($("<span/>", {
                            class: "badge1 border border-dark text-dark"
                        }).text(controlCount));
                    } else {
                        $controlTd.append($("<span/>", {
                            class: "badge1 border border-danger text-danger"
                        }).text(controlCount));
                    }

                    $row.append($controlTd);

                    $row.append($("<td/>", {
                        id: "i" + hazard.id
                    }).html('<span class="color-d mr-2" style="background-color:' + hazard.currentRiskRatingColor + '"></span>' + (hazard.currentRiskRatingName == null ? "" : hazard.currentRiskRatingName)));

                    $row.append($("<td/>", {
                        id: "i" + hazard.id
                    }).html('<span class="color-d mr-2" style="background-color:' + hazard.baseRiskRatingColor + '"></span>' + (hazard.baseRiskRatingName == null ? "" : hazard.baseRiskRatingName)));

                    if (hazard.IsBaseRiskAcceptable == 1) {
                        $row.append($("<td/>", {
                            id: "r" + hazard.id
                        }).html('<span class="color-d mr-2" style="background-color:' + hazard.baseRiskRatingColor + '"></span>' + (hazard.baseRiskRatingName == null ? "" : hazard.baseRiskRatingName)));
                    } else {
                        $row.append($("<td/>", {
                            id: "r" + hazard.id
                        }).html('<span class="color-d mr-2" style="background-color:' + hazard.residualRiskRatingColor + '"></span>' + (hazard.residualRiskRatingName == null ? "" : hazard.residualRiskRatingName)));
                    }

                    var trendIcon;
                    if (hazard.baseMatrixScore > hazard.residualMatrixScore && hazard.baseRiskRatingColor != hazard.residualRiskRatingColor) {
                        trendIcon = '<i class="fal fa-arrow-alt-down"></i>';
                    } else if (hazard.baseMatrixScore < hazard.residualMatrixScore && hazard.baseRiskRatingColor != hazard.residualRiskRatingColor) {
                        trendIcon = '<i class="fal fa-arrow-alt-up"></i>';
                    } else {
                        trendIcon = '<i class="fal fa-arrow-alt-right"></i>';
                    }

                    $row.append($("<td/>", {
                        id: "t" + hazard.id
                    }).html(trendIcon));

                    var ctrlScore = 0;
                    var TotalctrlScore = 0;
                    ;
                    var TaskCount = hazard.todolistCount == 0 ? 0 : hazard.todolistCount;

                    // Control Effectiveness (stored in fileExtension field)
                    var effectiveness = hazard.fileExtension || 0;
                    var effectivenessText = '';
                    var effectivenessClass = '';

                    switch (effectiveness) {
                        case 'Strong':
                            effectivenessText = 'Strong';
                            effectivenessClass = 'badge-success';
                            break;
                        case 'Moderate':
                            effectivenessText = 'Moderate';
                            effectivenessClass = 'badge-warning';
                            break;
                        case 'Weak':
                            effectivenessText = 'Weak';
                            effectivenessClass = 'badge-orange';
                            break;
                        case 'Ineffective':
                            effectivenessText = 'Ineffective';
                            effectivenessClass = 'badge-danger';
                            break;
                        default:
                            effectivenessText = 'Not Evaluated';
                            effectivenessClass = 'badge-secondary';
                    }
                    $row.append($("<td/>", {
                        id: "c" + hazard.id
                    }).html('<span class="badge1 ' + effectivenessClass + '" style="white-space: nowrap; padding: 0.4rem 0.6rem;">' + effectivenessText + '</span>'));

                    $row.append($("<td/>", {
                        id: "t" + hazard.id
                    }).html('<span class="badge1 bg-danger-500 ml-2">' + TaskCount + '</span>'));

                    if (TaskCount > 0) {
                        $row.find("#RS" + hazard.id).css("display", "inline");
                    }
                    if (hazard.riskControlCount && hazard.riskControlCount > 0) {

                        if (abp.features.isEnabled("App.AIFeature")) {
                            $row.append($("<td/>").html('<a href="#" data-row="' + j + '" id="' + hazard.id + '" class="ml-3 badge1 border border-secondary text-secondary AIbutton"><i class="fas fa-book-reader"></i></a>'));
                        } else {
                            $row.append($("<td/>")); // Add an empty <td> if the feature is not enabled
                        }

                    }

                    $table.append($row);
                    i++;
                });
            });
            //$.ajax({
            //    type: "POST",
            //    url: abp.appPath + 'App/Risks/GetRiskAssessment',
            //    dataType: "html",
            //    data: { RiskId: id, IsView: true },
            //    async: true,
            //    cache:true,
            //    success: function (data) {
            //        //
            //        abp.ui.clearBusy();

            div.html($table).removeClass('loading');
            div.addClass('detaildata')
            //        // record= data;


            //    },
            //    error: function (data) {

            //    },
            //});
            return div;

        }

        function getRisks() {
            dataTable.ajax.reload();
        }

        $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

            deleteRisk(userId);
        });
        function deleteRisk(risk) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _risksService.delete({
                            id: risk
                        }).done(function () {
                            getRisks(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });
        $('#ShowAdvancedFiltersSpan1').click(function () {
            $('#ShowAdvancedFiltersSpan1').hide();
            $('#HideAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideDown();
        });

        $('#HideAdvancedFiltersSpan1').click(function () {
            $('#HideAdvancedFiltersSpan1').hide();
            $('#ShowAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideUp();
        });
        var _createOrEditRModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });

        //var _createOrEditRModal = new app.FullScreenModalManager({
        //    viewUrl: abp.appPath + 'App/RiskHazards/GetRiskHazardPartial',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazard.js',
        //    modalClass: 'CreateOrEditRiskHazardModal'
        //});

        $(document).on('click focus', '#RiskList tr', function (event) {
            // alert($(this).closest('tr').attr('id'));

            var rId;
            var id = this.id;
            var activity = $(this).data("title");
            rId = $(this).find('td:nth-child(2)').attr("data-rId");
            //     if(rId==undefined)
            //      rId=$(this).find('td:nth-child(1)').attr("data-rId");


            _createOrEditRModal.open({ id: id, Activityname: activity, rId: rId });

        });

        $('#ExportToExcelButton').click(function () {
            _risksService
                .getRisksToExcel({
                    filter: $('#RisksTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                    maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                    minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                    maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                    minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
                    maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });
        $(document).on('click', '#Exportxcel', function () {
            $('#myTable').tableExport({
                type: 'excel',
                fileName: 'Risk Register',
                type: 'excel',

                mso: {
                    fileFormat: 'xlsx',
                    //   worksheetName: ['Table 1', 'Table 2', 'Table 3']
                }

                //htmlContent: true,
                //rtl: false,//abp.localization.currentLanguage.name
                //htmlHyperlink: 'content'
            });

        });

        abp.event.on('app.createOrEditRiskModalSaved', function () {
            getRisks();
        });

        $('#GetRisksButton').click(function (e) {
            e.preventDefault();
            getRisks();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRisks();
            }
        });



        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            if (target == "#tab_default-2") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Risks/GetRiskRegister',
                    dataType: "html",
                    //  data: { RiskId: id },
                    async: false,
                    success: function (data) {
                        //r
                        abp.ui.clearBusy();

                        $("#FullRegister").html("");
                        $("#FullRegister").html(data);
                        // record= data;


                    },
                    error: function (data) {

                    },
                });


            }

            if (target == "#tab_default-3") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Risks/GetRiskRegister',
                    dataType: "html",
                    data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //r
                        abp.ui.clearBusy();

                        $("#SelectedRegister").html("");
                        $("#SelectedRegister").html(data);
                        var rows_selected = [];
                        var detailRows = [];
                        var _$risksTable = $('#RisksTableRegister');
                        var _risksService = abp.services.app.risks;

                        var dataTable = _$risksTable.DataTable({
                            paging: true,
                            serverSide: true,
                            processing: true,
                            bFilter: false,

                            listAction: {
                                ajaxFunction: _risksService.getAll,
                                inputFilter: function () {
                                    return {
                                        filter: $('#RisksTableFilter').val(),
                                        titleFilter: $('#TitleFilterId').val(),
                                        descriptionFilter: $('#DescriptionFilterId').val(),
                                        minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                                        maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                                        minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                                        maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                                        //minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
                                        //maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
                                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                                    };
                                }
                            },

                            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                                $(nRow).attr('id', "Ri" + aData.risk.id);
                            },
                            'rowCallback': function (nRow, aData, iDataIndex) {
                                // Get row ID
                                var rowId = aData.risk.id;
                                // If row ID is in the list of selected row IDs
                                if ($.inArray(rowId, rows_selected) !== -1) {
                                    $(nRow).find('input[type="checkbox"]').prop('checked', true);
                                    $(nRow).addClass('selected');
                                }
                            },
                            columnDefs: [

                                {
                                    'targets': 0,
                                    'searchable': false,
                                    'orderable': false,
                                    "visible": true,
                                    'width': '1%',
                                    'className': 'dt-body-center',
                                    'render': function (data, type, full, meta) {
                                        return "<input id=" + full.risk.id + " name=" + full.risk.id + "  type='checkbox'>";
                                    }

                                    // 'targets': 0,

                                    //'render': function (data, type, row, meta) {
                                    //    if (type === 'display') {
                                    //        data = '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>';
                                    //    }

                                    //    return data;
                                    //},
                                    //'checkboxes': {
                                    //    'selectRow': true,
                                    //    'selectAllRender': '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>'
                                    //}
                                },
                                {
                                    targets: 1,
                                    data: "risk.autoCode",
                                    name: "autoCode"
                                },
                                {
                                    targets: 2,
                                    data: "risk.title",
                                    name: "title"
                                },
                                //{
                                //	targets: 2,
                                //	 data: "risk.description",
                                //	 name: "description"   
                                //},
                                {
                                    targets: 3,
                                    data: "risk.riskType",
                                    name: "riskType",
                                    render: (data, type, row, meta) => {
                                        var Category = {
                                            1:
                                            {
                                                'title': 'Project Risk',
                                                'class': 'badge-warning'
                                            },
                                            2:
                                            {
                                                'title': 'Departmental Risk',
                                                'class': 'badge-success'
                                            },
                                            3:
                                            {
                                                'title': 'Enterprise Risk',
                                                'class': 'badge-warning'
                                            },


                                        };
                                        if (typeof Category[data] === 'undefined') {
                                            return data;
                                        }
                                        return '<span>' + Category[data].title + '</span>';


                                    }

                                },
                                {
                                    targets: 4,
                                    data: "organizationUnitDisplayName",
                                    name: "organizationUnitFk.displayName"
                                },
                                {
                                    targets: 5,
                                    data: "risk.creationTime",
                                    name: "creationTime",
                                    render: function (creationTime) {
                                        return moment(creationTime).format('L');
                                    }
                                }
                            ]
                        });


                        $('#RisksTableRegister tbody').on('click', 'input[type="checkbox"]', function (e) {
                            var $row = $(this).closest('tr');
                            // Get row data
                            var data = dataTable.row($row).data();

                            // Get row ID
                            var rowId = data.risk.id;

                            // Determine whether row ID is in the list of selected row IDs
                            var index = $.inArray(rowId, rows_selected);

                            // If checkbox is checked and row ID is not in list of selected row IDs
                            if (this.checked && index === -1) {
                                rows_selected.push(rowId);

                                // Otherwise, if checkbox is not checked and row ID is in list of selected row IDs
                            }
                            else if (!this.checked && index !== -1) {
                                rows_selected.splice(index, 1);
                            }
                            else if (this.checked && index >= 0) {
                                rows_selected.splice(index, 1);
                                $row.attr("checked", false);
                            }
                            if (this.checked) {
                                $row.addClass('selected');
                            } else {
                                $row.removeClass('selected');
                            }

                            //populate Destination grid
                            //  InventoryStockDestination(rows_selected)
                            // Update state of "Select all" control
                            updateDataTableSelectAllCtrl(dataTable);

                            // Prevent click event from propagating to parent
                            e.stopPropagation();
                        });
                        // Handle click on table cells with checkboxes
                        $('#RisksTableRegister').on('click', 'tbody td, thead th:first-child', function (e) {
                            $(this).parent().find('input[type="checkbox"]').trigger('click');
                        });

                        // Handle click on "Select all" control
                        $('thead input[name="select_all"]', dataTable.table().container()).on('click', function (e) {
                            if (this.checked) {
                                $('#RisksTableRegister tbody input[type="checkbox"]:not(:checked)').trigger('click');
                            } else {
                                $('#RisksTableRegister tbody input[type="checkbox"]:checked').trigger('click');
                            }

                            // Prevent click event from propagating to parent
                            e.stopPropagation();
                        });

                        // Handle table draw event
                        dataTable.on('draw', function () {
                            // Update state of "Select all" control
                            updateDataTableSelectAllCtrl(dataTable);
                        });






                        $('#CreateRiskReport').click(function () {
                            r
                            var IdsObj = rows_selected;// $(".riskspec").filter(":checked").map(function () { return this.id });

                            $.ajax({
                                type: "POST",
                                url: abp.appPath + 'App/Risks/GetRiskRegister',
                                dataType: "html",
                                data: { RiskId: IdsObj },
                                async: false,
                                success: function (data) {
                                    //r
                                    abp.ui.clearBusy();

                                    $("#SelectedRegister").html("");
                                    $("#SelectedRegister").html(data);
                                    // record= data;


                                },
                                error: function (data) {

                                },
                            });

                        });








                        // Updates "Select all" control in a data table

                        function updateDataTableSelectAllCtrl(table) {
                            var $table = table.table().node();
                            var $chkbox_all = $('tbody input[type="checkbox"]', $table);
                            var $chkbox_checked = $('tbody input[type="checkbox"]:checked', $table);
                            var chkbox_select_all = $('thead input[name="select_all"]', $table).get(0);

                            // If none of the checkboxes are checked
                            if ($chkbox_checked.length === 0) {
                                chkbox_select_all.checked = false;
                                if ('indeterminate' in chkbox_select_all) {
                                    chkbox_select_all.indeterminate = false;
                                }

                                // If all of the checkboxes are checked
                            } else if ($chkbox_checked.length === $chkbox_all.length) {
                                chkbox_select_all.checked = true;
                                if ('indeterminate' in chkbox_select_all) {
                                    chkbox_select_all.indeterminate = false;
                                }

                                // If some of the checkboxes are checked
                            } else {
                                chkbox_select_all.checked = true;
                                if ('indeterminate' in chkbox_select_all) {
                                    chkbox_select_all.indeterminate = true;
                                }
                            }
                        }




                    },
                    error: function (data) {

                    },
                });


            }



            if (target == "#js_pill_border_icon-13") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Risks/GetRiskRegister',
                    dataType: "html",
                    data: { IsTree: true },
                    async: false,
                    success: function (data) {
                        //r
                        abp.ui.clearBusy();
                        $("#FullRegister").html("");
                        $("#SelectedRegister").html("");

                        $("#nestable").html("");
                        $("#nestable").html(data);
                        // activate Nestable for list 1
                        $('#nestable').nestable({
                            onDragStart: function (l, e) {
                                // l is the main container
                                // e is the element that was moved
                                return false;
                            },
                            callback: function (l, e) {
                                // l is the main container
                                // e is the element that was moved
                            },
                        });



                        $('#nestable-menu').on('click', function (e) {
                            var target = $(e.target), action = target.data('action');
                            if (action === 'expand-all') {
                                $('.dd').nestable('expandAll');
                            }
                            if (action === 'collapse-all') {
                                $('.dd').nestable('collapseAll');
                            }
                        });


                    },
                    error: function (data) {

                    },
                });


            }


            if (target == "#js_pill_border_icon-14") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Risks/GetStatsVC',
                    dataType: "html",
                    //  data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //r
                        abp.ui.clearBusy();
                        $("#FullRegister").html("");
                        $("#SelectedRegister").html("");

                        $("#js_pill_border_icon-14").html("");
                        $("#js_pill_border_icon-14").html(data);
                        // activate Nestable for list 1



                    },
                    error: function (data) {

                    },
                });



            }

            if (target == "#js_pill_border_icon-15") {

                var _$correctiveActionsTable = $('#CorrectiveActionsTable');
                var _correctiveActionsService = abp.services.app.correctiveActions;
                if (_$correctiveActionsTable)
                    _$correctiveActionsTable.DataTable().destroy()
                var dataTable = _$correctiveActionsTable.DataTable({
                    paging: true,
                    serverSide: true,
                    processing: true,
                    bFilter: false,
                    listAction: {
                        ajaxFunction: _correctiveActionsService.getAllIncident,
                        inputFilter: function () {
                            return {
                                filter: $('#CorrectiveActionsTableFilter').val()

                            };
                        }
                    },
                    columnDefs: [
                        {
                            //width: 20,
                            targets: 7,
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
                                            window.location = "/App/CorrectiveActions/CreateOrEdit/" + data.record.correctiveAction.id;
                                        }
                                    },
                                    {
                                        text: app.localize('Delete'),
                                        visible: function () {
                                            return _permissions.delete;
                                        },
                                        action: function (data) {
                                            deleteCorrectiveAction(data.record.correctiveAction);
                                        }
                                    }]
                            }
                        },
                        {
                            targets: 0,
                            data: "correctiveAction.autoCode",
                            name: "autoCode"
                        },
                        {
                            targets: 1,
                            data: "correctiveAction.ncCategoryId",
                            name: "ncCategoryId",
                            render: (data, type, row, meta) => {
                                var Category = {
                                    1:
                                    {
                                        'title': 'Audit Finding',
                                        'class': 'badge-warning'
                                    },
                                    2:
                                    {
                                        'title': 'Customer Complaint',
                                        'class': 'badge-success'
                                    },
                                    3:
                                    {
                                        'title': 'Process Issue/ Failure',
                                        'class': 'badge-warning'
                                    },
                                    4:
                                    {
                                        'title': 'Product Quality Issue/ Failure',
                                        'class': 'badge-success'
                                    },
                                    5:
                                    {
                                        'title': 'Design Issue',
                                        'class': 'badge-warning'
                                    },
                                    6:
                                    {
                                        'title': 'Service/ Delivery Issue/ failure',
                                        'class': 'badge-success'
                                    },
                                    7:
                                    {
                                        'title': 'Legal/ Compliance Issue',
                                        'class': 'badge-warning'
                                    },
                                    8:
                                    {
                                        'title': 'Supply Chain Issue',
                                        'class': 'badge-success'
                                    },
                                    9:
                                    {
                                        'title': 'Documentation Issue',
                                        'class': 'badge-warning'
                                    },
                                    10:
                                    {
                                        'title': 'Equipment Issue/ Failure',
                                        'class': 'badge-success'
                                    },
                                    11:
                                    {
                                        'title': 'HSE - Health, Safety and Environmental Issue',
                                        'class': 'badge-warning'
                                    },
                                    12:
                                    {
                                        'title': 'HR Related (Workplace Issue)',
                                        'class': 'badge-success'
                                    },

                                };
                                if (typeof Category[data] === 'undefined') {
                                    return data;
                                }
                                return '<span>' + Category[data].title + '</span>';


                            }

                        },

                        {
                            targets: 2,
                            data: "correctiveAction.ncSubject",
                            name: "ncSubject"
                        },
                        {
                            targets: 3,
                            data: "correctiveAction.ncDescription",
                            name: "ncDescription"
                        },
                        {
                            targets: 4,
                            data: "organizationUnitDisplayName3",
                            name: "ncOrganizationUnitFk.displayName"
                        },
                        {
                            targets: 5,
                            data: "correctiveAction.status",
                            name: "status",
                            render: (data, type, row, meta) => {
                                var status = {
                                    1:
                                    {
                                        'title': 'Open',
                                        'class': 'badge-warning'
                                    },
                                    12:
                                    {
                                        'title': 'Closed',
                                        'class': 'badge-success'
                                    },


                                };
                                if (typeof status[data] === 'undefined') {
                                    return '<span>In Process</span>';
                                }
                                return '<span>' + status[data].title + '</span>';


                            }

                        },
                        {
                            targets: 6,
                            data: "correctiveAction.creationTime",
                            name: "creationTime",
                            render: function (creationTime) {
                                return moment.utc(creationTime).local().format('L');
                                //	return moment(creationTime).format('L');
                            }
                        },

                    ]
                });


            }

            if (target == "#js_pill_border_icon-11") {
                $("#FullRegister").html("");
                $("#SelectedRegister").html("");

            }

            // Enterprise Risks Tab - Initialize datatable
            if (target == "#js_pill_border_icon-16") {
                var _$enterpriseRisksTable = $('#EnterpriseRisksTable');
                var _risksService = abp.services.app.risks;

                // Destroy existing datatable if any
                if ($.fn.DataTable.isDataTable('#EnterpriseRisksTable')) {
                    _$enterpriseRisksTable.DataTable().destroy();
                }

                var _enterpriseRisksDataTable = _$enterpriseRisksTable.DataTable({
                    paging: true,
                    serverSide: true,
                    bFilter: false,
                    processing: true,
                    listAction: {
                        ajaxFunction: _risksService.getAllEnterpriseRisks,
                        inputFilter: function () {
                            return {
                                filter: $('#EnterpriseRisksTableFilter').val(),
                                statusFilter: $('#StatusFilterDropdown').val()
                            };
                        }
                    },
                    columnDefs: [
                        {
                            targets: 0,
                            data: "riskTypeName",
                            name: "riskTypeName",
                            render: function (data) {
                                return data || '<em class="text-muted">N/A</em>';
                            }
                        },
                        {
                            targets: 1,
                            data: "ownerName",
                            name: "ownerName",
                            render: function (data) {
                                return data || '<em class="text-muted">N/A</em>';
                            }
                        },
                        {
                            targets: 2,
                            data: "escalationDate",
                            name: "escalationDate",
                            render: function (escalationDate) {
                                if (escalationDate) {
                                    return moment.utc(escalationDate).local().format('YYYY-MM-DD HH:mm');
                                }
                                return '<em class="text-muted">N/A</em>';
                            }
                        },
                        {
                            targets: 3,
                            data: "riskDescription",
                            name: "riskDescription",
                            render: function (data) {
                                if (data && data.length > 100) {
                                    return data.substring(0, 100) + '...';
                                }
                                return data || '<em class="text-muted">N/A</em>';
                            }
                        },
                        {
                            targets: 4,
                            data: "escalationStatus",
                            name: "escalationStatus",
                            render: function (status) {
                                var statusClass = '';
                                var statusIcon = '';

                                switch (status) {
                                    case 'Escalated':
                                        statusClass = 'badge1 badge-warning';
                                        statusIcon = '<i class="fas fa-arrow-circle-up mr-1"></i>';
                                        break;
                                    case 'Approved':
                                        statusClass = 'badge badge-success';
                                        statusIcon = '<i class="fas fa-check-circle mr-1"></i>';
                                        break;
                                    case 'Rejected':
                                        statusClass = 'badge badge-danger';
                                        statusIcon = '<i class="fas fa-times-circle mr-1"></i>';
                                        break;
                                    case 'De-escalated':
                                        statusClass = 'badge badge-info';
                                        statusIcon = '<i class="fas fa-arrow-circle-down mr-1"></i>';
                                        break;
                                    default:
                                        statusClass = 'badge badge-secondary';
                                        statusIcon = '<i class="fas fa-question-circle mr-1"></i>';
                                }

                                return '<span class="' + statusClass + '">' + statusIcon + status + '</span>';
                            }
                        },
                        {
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
                                        text: '<i class="fas fa-eye"></i> ' + app.localize('Open'),
                                        action: function (data) {
                                            _createOrEditRModal.open({
                                                id: data.record.riskId,
                                                Activityname: data.record.activityName,
                                                rId: data.record.riskHazardId
                                            });
                                        }
                                    },
                                    //{
                                    //    text: '<i class="fas fa-edit"></i> ' + app.localize('Edit'),
                                    //    visible: function () {
                                    //        return _permissions.edit;
                                    //    },
                                    //    action: function (data) {
                                    //        window.location.href = abp.appPath + 'App/RiskHazards/CreateOrEdit?id=' + data.record.riskHazardId;
                                    //    }
                                    //},
                                    {
                                        text: '<i class="fas fa-check-circle text-success"></i> Approve',
                                        visible: function (data) {
                                            // TODO: Add permission check for approve
                                            return data.record.escalationStatus === 'Escalated';
                                        },
                                        action: function (data) {
                                            // TODO: Implement approve functionality
                                            abp.message.info('Approve functionality will be implemented here');
                                        }
                                    },
                                    {
                                        text: '<i class="fas fa-times-circle text-danger"></i> Reject',
                                        visible: function (data) {
                                            // TODO: Add permission check for reject
                                            return data.record.escalationStatus === 'Escalated';
                                        },
                                        action: function (data) {
                                            // TODO: Implement reject functionality
                                            abp.message.info('Reject functionality will be implemented here');
                                        }
                                    },
                                    {
                                        text: '<i class="fas fa-arrow-circle-down text-info"></i> De-escalate',
                                        visible: function (data) {
                                            // TODO: Add permission check for de-escalate
                                            return data.record.escalationStatus === 'Approved' || data.record.escalationStatus === 'Rejected';
                                        },
                                        action: function (data) {
                                            // TODO: Implement de-escalate functionality
                                            abp.message.info('De-escalate functionality will be implemented here');
                                        }
                                    }
                                ]
                            }
                        }
                    ]
                });
            }


        });

    });
})();