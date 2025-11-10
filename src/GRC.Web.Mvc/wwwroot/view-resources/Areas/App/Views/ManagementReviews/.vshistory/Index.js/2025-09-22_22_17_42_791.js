ï»¿(function () {
    $(function () {

        var _$managementReviewsTable = $('#ManagementReviewsTable');
        var _managementReviewsService = abp.services.app.managementReviews;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#ManagementReviewsTable thead tr').clone(true).appendTo('#dt-basic-example thead');
        $('#ManagementReviewsTable thead tr:eq(1) th').each(function (i) {
            var title = $(this).text();
            $(this).html('<input type="text" class="form-control form-control-sm" placeholder="Search ' + title + '" />');

            $('input', this).on('keyup change', function () {
                debugger
                if (table.column(i).search() !== this.value) {
                    table
                        .column(i)
                        .search(this.value)
                        .draw();
                }
            });
        });


        var _permissions = {
            create: abp.auth.hasPermission('Pages.ManagementReviews.Create'),
            edit: abp.auth.hasPermission('Pages.ManagementReviews.Edit'),
            'delete': abp.auth.hasPermission('Pages.ManagementReviews.Delete')
        };



        var _viewManagementReviewModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/ViewmanagementReviewModal',
            modalClass: 'ViewManagementReviewModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$managementReviewsTable.DataTable({
            paging: true,
            serverSide: true,
            // processing: true,
            // order: [[6, "asc"]],
            //ajax: function (data, callback, settings) {
            //    debugger

            //    var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
            //    filter.maxResultCount = data.length;
            //    filter.skipCount = data.start;
            //    abp.ui.setBusy(_$managementReviewsTable);
            //    _managementReviewsService.getAll(filter).done(function (result) {
            //        callback({
            //            recordsTotal: result.totalCount,
            //            recordsFiltered: result.totalCount,
            //            data: result.items
            //        });
            //    }).always(function () {
            //        abp.ui.clearBusy(_$managementReviewsTable);
            //    });

            //},

            listAction: {
                ajaxFunction: _managementReviewsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ManagementReviewsTableFilter').val(),
                        //minStartTimeFilter: getDateFilter($('#MinStartTimeFilterId')),
                        //maxStartTimeFilter: getDateFilter($('#MaxStartTimeFilterId')),
                        meetingLocationFilter: $('#MeetingLocationFilterId').val(),
                        //minEndTimeFilter: getDateFilter($('#MinEndTimeFilterId')),
                        //maxEndTimeFilter: getDateFilter($('#MaxEndTimeFilterId')),
                        isNotifyFilter: $('#IsNotifyFilterId').val(),
                        isCompletedFilter: $('#IsCompletedFilterId').val(),
                        ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                        ltMonitoringFrequencyFrequencyNameFilter: $('#LTMonitoringFrequencyFrequencyNameFilterId').val()
                    };
                }
            },
            responsive: true,
            fixedHeader: true,
            bFilter: false,

            //dom:
            //    /*	--- Layout Structure 
            //        --- Options
            //        l	-	length changing input control
            //        f	-	filtering input
            //        t	-	The table!
            //        i	-	Table information summary
            //        p	-	pagination control
            //        r	-	processing display element
            //        B	-	buttons
            //        R	-	ColReorder
            //        S	-	Select

            //        --- Markup
            //        < and >				- div element
            //        <"class" and >		- div with a class
            //        <"#id" and >		- div with an ID
            //        <"#id.class" and >	- div with an ID and a class

            //        --- Further reading
            //        https://datatables.net/reference/option/dom
            //        --------------------------------------
            //     */
            //    "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
            //    "<'row'<'col-sm-12'tr>>" +
            //    "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            //buttons: [
            //    //{
            //    //    text: 'Create New Meeting',
            //    //    titleAttr: 'Create New Meeting',
            //    //    className: 'btn btn-success btn-sm mr-1 create'
            //    //},
            //    {
            //        extend: 'colvis',
            //        text: 'Column Visibility',
            //        titleAttr: 'Col visibility',
            //        className: 'btn-outline-default'
            //    },
            //    {
            //        extend: 'pdfHtml5',
            //        text: 'PDF',
            //        titleAttr: 'Generate PDF',
            //        className: 'btn-outline-danger btn-sm mr-1'
            //    },
            //    {
            //        extend: 'excelHtml5',
            //        text: 'Excel',
            //        titleAttr: 'Generate Excel',
            //        className: 'btn-outline-success btn-sm mr-1'
            //    },
            //    //{
            //    //    extend: 'csvHtml5',
            //    //    text: 'CSV',
            //    //    titleAttr: 'Generate CSV',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    //{
            //    //    extend: 'copyHtml5',
            //    //    text: 'Copy',
            //    //    titleAttr: 'Copy to clipboard',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    {
            //        extend: 'print',
            //        text: 'Print',
            //        titleAttr: 'Print Table',
            //        className: 'btn-outline-primary btn-sm'
            //    }

            //  ],

            columnDefs: [

                {
                    //  width: 120,
                    targets: 9,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //                          text: app.localize('EditMeetingNotification'),
                            //                           visible: function (data) {
                            //                               if(data.record.managementReview.creatorUserId == abp.session.userId  || _permissions.edit==true)
                            //                              return true;
                            //                              else
                            //                              return false;
                            //    },
                            //                          action: function (data) {
                            //                               if (data.record.managementReview.isCompleted)
                            //            abp.notify.success(app.localize('YouCannotOpenCompletedMeeting'));
                            //        else
                            //                            window.location="/App/ManagementReviews/CreateOrEdit/?Id=" + data.record.managementReview.id +"&IsMeeting=true";

                            //                          }
                            //                  },
                            {
                                text: app.localize('Gotomeeting'),
                                visible: function (data) {
                                    if (data.record.managementReview.creatorUserId == abp.session.userId || _permissions.edit == true)
                                        return true;
                                    else
                                        return false;
                                },
                                action: function (data) {
                                    if (data.record.managementReview.isCompleted)
                                        abp.notify.success(app.localize('YouCannotOpenCompletedMeeting'));
                                    else
                                        window.location = "/App/ManagementReviews/CreateOrEdit/" + data.record.managementReview.id;

                                }
                            },
                            {
                                text: app.localize('ViewMinutes'),
                                visible: function (data) {

                                    if (data.record.managementReview.isCompleted)
                                        return true;

                                },
                                action: function (data) {
                                    debugger
                                    var Id = data.record.managementReview.id;
                                    // var IsCompleted = data.record.managementReview.isCompleted;
                                    if (data.record.managementReview.isCompleted)
                                        /*_reportModal.open({ id: Id });*/
                                        /*window.location = "/App/ManagementReviews/MeetingReport/" + Id;*/
                                        window.open("/App/ManagementReviews/MeetingReport/" + Id, '_blank');

                                    else
                                        /*_reportModal.open({ id: Id });*/
                                        /* window.location = "/App/ManagementReviews/MeetingReport/" + Id;*/
                                        window.open("/App/ManagementReviews/MeetingReport/" + Id, '_blank');
                                }
                            },
                            {
                                text: app.localize('ViewNotification'),
                                //visible: function () {
                                //    return _permissions.delete;
                                //},
                                action: function (data) {
                                    var Id = data.record.managementReview.id;

                                    //_reportModal.open({ id: Id, isCreate: true, NoFooter: false });
                                    window.open("/App/ManagementReviews/MeetingNotificationReport/" + Id, '_blank');

                                    //else
                                    //    _reportModal.open({ id: Id });
                                }
                            },
                            //{
                            //    text: app.localize('Renotify'),
                            //    //visible: function () {
                            //    //    return _permissions.delete;
                            //    //},
                            //    action: function (data) {
                            //        var Id = data.record.managementReview.id;
                            //        abp.message.confirm(
                            //            '',
                            //            app.localize('Doyouwanttorenotify'),
                            //            function (isConfirmed) {
                            //                if (isConfirmed) {
                            //                    debugger
                            //                    abp.ui.setBusy();
                            //                    _managementReviewsService.renotify({
                            //                        id: Id
                            //                    }).done(function (data) {
                            //                        abp.notify.success(app.localize('NotificationHasBeenSent'));

                            //                    }).always(function () {
                            //                        abp.ui.clearBusy();
                            //                    });
                            //                }
                            //            }
                            //        );



                            //    }

                            //},
                            {
                                text: app.localize('Cancel'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteManagementReview(data.record.managementReview.id);
                                }
                            }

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
                    data: "managementReview.autoCode",
                    name: "id"
                },
                {
                    targets: 2,
                    data: "ltMeetingTypeMeetingTypeName",
                    name: "meetingTypeFk.meetingTypeName"
                },
                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 4,
                    "sortable": false,
                    data: "userName",
                    name: "userName",
                    
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.managementReview.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle mr-2")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName);
                        return $container[0].outerHTML;
                    }
                },



                {
                    targets: 5,
                    data: "managementReview.status",
                    name: "status",
                    render: (data, type, row, meta) => {
                        debugger
                        var Category = {
                            1:
                            {
                                'title': 'Planned',
                                'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            2:
                            {
                                'title': 'Notified',
                                'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            3:
                            {
                                'title': 'Completed',
                                'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },


                        };
                        if (typeof Category[data] === 'undefined') {
                            return data;
                        }
                        return '<span class="' + Category[data].class + '">' + Category[data].title + '</span>';


                    }
                },
                {
                    targets: 6,
                    data: "managementReview.startTime",
                    name: "startTime",
                    render: function (startTime) {
                        if (startTime) {
                            return moment(startTime).utc().format('DD/MM/YYYY hh:mm');
                        }
                        return "";
                    }

                },
                //{
                //    targets: 2,
                //    data: "managementReview.endTime",
                //    name: "endTime",
                //    render: function (endTime) {
                //        if (endTime) {
                //            return moment(endTime).format('DD/MM/YYYY hh:mm');
                //        }
                //        return "";
                //    }

                //},



                //{
                //    targets: 6,
                //    data: "ltMonitoringFrequencyFrequencyName",
                //    name: "monitoringFrequencyFk.frequencyName"
                //},
                {
                    targets: 7,
                    data: "managementReview.notificationDate",
                    name: "notificationDate",
                    render: function (notificationDate) {
                        if (notificationDate) {
                            //  return moment.utc(notificationDate).local().format('DD/MM/YYYY hh:mm');
                            return moment(notificationDate).local().format('DD/MM/YYYY hh:mm');

                        }
                        return "";
                    }

                },
                {
                    targets: 8,
                    data: "managementReview.completedDate",
                    name: "completedDate",
                    render: function (completedDate) {
                        if (completedDate) {
                            return moment(completedDate).local().format('DD/MM/YYYY hh:mm');
                        }
                        return "";
                    }

                },
            ]
        });

        $(document).on('click', '.create', function (e) {
            e.preventDefault()

            window.location = "/App/ManagementReviews/CreateOrEdit/"
        });

        $('#ManagementReviewsTable tbody').on('click', 'td.details-control', function () {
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
            debugger;
            //  var id = rowData.correctiveAction.id;

            var record;
            debugger
            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            //   abp.ui.setBusy();

            var $table = $("<table/>", {
                id: "RiskList",
                class: "table table-clean table-sm align-self-end"
            });

            //var $thead = $("<thead/>", {
            //	style: "background-color: #cbc3c7f7"
            //});

            //var $headerRow = $("<tr/>");
            //var headers = [app.localize("Description")];

            //$.each(headers, function (index, value) {
            //	$headerRow.append($("<th/>").text(value));
            //});

            //$thead.append($headerRow);
            //	$table.append($thead);


            var $row = $("<tr/>");

            $row.append($("<td/>").html("<strong>" + app.localize("MeetingObjective") + "</strong> :  " + rowData.managementReview.objective));

            //	$row.append($("<td/>").text(rowData.correctiveAction.ncDescription));




            $table.append($row);

            div.html($table).removeClass('loading');
            div.addClass('detaildata')

            return div;

        }
        //var chartdata = _managementReviewsService.getChartDataWithStatus({
        //    id: 0
        //}).done(function (data) {
        //    debugger;

        //    // var randomScalingFacto = one;
        //    var randomScalingFactor = function () { 22 };
        //    //var randomScalingFactor1 = function () { return two };
        //    //var randomScalingFactor2 = function () { return three };
        //    // var barChartData = chartdata;
        //    var randomScalingFactor = function () {
        //        return (Math.random() > 0.5 ? 1.0 : -1.0) * Math.round(Math.random() * 100);
        //    };
        //    var randomColorFactor = function () {
        //        return Math.round(Math.random() * 255);
        //    };
        //    var randomColor = function () {
        //        return 'rgba(' +
        //            randomColorFactor() +
        //            ',' +
        //            randomColorFactor() +
        //            ',' +
        //            randomColorFactor() +
        //            ',.7)';
        //    };

        //    var barChartData = chartdata;



        //    var ctx = document.getElementById("barChart").getContext("2d");

        //    Chart.Bar(ctx,
        //        {
        //            data: barChartData,
        //            options: {
        //                responsive: true,
        //                hoverMode: 'label',
        //                hoverAnimationDuration: 400,
        //                stacked: false,
        //                tooltips: {
        //                    mode: "label",
        //                    callbacks: {
        //                        title: function (tooltipItem, data) {

        //                            return tooltipItem[0].xLabel;
        //                        },
        //                        label: function (tooltipItem, data) {

        //                            if (tooltipItem.datasetIndex === 0) {
        //                                return "Completed: " + tooltipItem.yLabel;
        //                            } else if (tooltipItem.datasetIndex === 1) {
        //                                return "Not Completed: " + tooltipItem.yLabel;
        //                            }
        //                        },
        //                        beforeTitle: function () {
        //                            return "";
        //                        },
        //                        afterTitle: function () {
        //                            return "";
        //                        },
        //                        beforeBody: function () {
        //                            return "";
        //                        },
        //                        afterBody: function () {
        //                            return "";
        //                        },
        //                        beforeFooter: function () {
        //                            return "";
        //                        },
        //                        footer: function () {
        //                            return "";
        //                        },
        //                        afterFooter: function () {
        //                            return "";
        //                        },
        //                    }
        //                },
        //                scales: {
        //                    yAxes: [
        //                        {
        //                            scaleLabel: {
        //                                display: false,
        //                                labelString: '# of Failures Reported'
        //                            },
        //                            type: "linear",
        //                            // only linear but allow scale type registration. This allows extensions to exist solely for log scale for instance
        //                            display: true,
        //                            position: "left",
        //                            id: "y-axis-1",
        //                            ticks: {
        //                                suggestedMin: 0 // minimum will be 0, unless there is a lower value.
        //                                // OR //
        //                                //beginAtZero: true   // minimum value will be 0.,

        //                            }
        //                        }, {
        //                            scaleLabel: {
        //                                display: false,
        //                                labelString: 'Open'
        //                            },
        //                            type: "bar",
        //                            // only linear but allow scale type registration. This allows extensions to exist solely for log scale for instance
        //                            display: true,
        //                            position: "left",
        //                            id: "y-axis-1",
        //                            ticks: {
        //                                userCallback: function (value, index, values) {
        //                                    // Convert the number to a string and splite the string every 3 charaters from the end
        //                                    //value = value.toString();
        //                                    //value = value.split(/(?=(?:...)*$)/);

        //                                    //// Convert the array to a string and format the output
        //                                    //value = value.join('.');
        //                                    return value;
        //                                }
        //                            },
        //                            gridLines: {
        //                                drawOnChartArea: false
        //                            }
        //                        }
        //                    ],
        //                    xAxes: [
        //                        {
        //                            ticks: {
        //                                minRotation: 90,
        //                                maxRotation: 90,
        //                                autoSkip: false
        //                            }
        //                        }
        //                    ]
        //                }

        //            }
        //        });


        //})


        function getManagementReviews() {
            dataTable.ajax.reload();
        }

        $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

            deleteManagementReview(userId);
        });
        function deleteManagementReview(managementReview) {
            abp.message.confirm(
                '',
                app.localize('Doyouwanttocancelthismeetingandnotifytoinvitees'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementReviewsService.delete({
                            id: managementReview
                        }).done(function () {
                            getManagementReviews(true);
                            abp.notify.success(app.localize('Meetingiscancelled'));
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



        $('#ExportToExcelButton').click(function () {
            _managementReviewsService
                .getManagementReviewsToExcel({
                    filter: $('#ManagementReviewsTableFilter').val(),
                    minStartTimeFilter: getDateFilter($('#MinStartTimeFilterId')),
                    maxStartTimeFilter: getDateFilter($('#MaxStartTimeFilterId')),
                    meetingLocationFilter: $('#MeetingLocationFilterId').val(),
                    minEndTimeFilter: getDateFilter($('#MinEndTimeFilterId')),
                    maxEndTimeFilter: getDateFilter($('#MaxEndTimeFilterId')),
                    isNotifyFilter: $('#IsNotifyFilterId').val(),
                    isCompletedFilter: $('#IsCompletedFilterId').val(),
                    ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                    ltMonitoringFrequencyFrequencyNameFilter: $('#LTMonitoringFrequencyFrequencyNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        var _reportModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/GetMinutes',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
            modalClass: 'CreateOrEditReportModal'
        });
        var _reportModal1 = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/GetAgendaReport',
            modalClass: 'CreateOrEditReportModal'
        });

        $(document).on('click', '.viewMinutes', function (e) {
            debugger;
            e.preventDefault()

            var Id = $(this).attr("data-id");
            //debugger
            //var IsCompleted = $(this).attr("data-type");
            //if (IsCompleted == "false")
            //    _reportModal1.open({ id: Id });


            //else
            /*window.location = "/App/ManagementReviews/MeetingReport/" + Id;*/
            window.open("/App/ManagementReviews/MeetingReport/" + Id, '_blank');
            /*_reportModal.open({ id: Id });*/
        });
        $(document).on('click', '.renotify', function (e) {
            e.preventDefault()

            var Id = $(this).attr("data-id");
            abp.notify.success(app.localize('NotificationHasBeenSent'));

            //  _reportModal.open({ id: Id });
        });
        abp.event.on('app.createOrEditManagementReviewModalSaved', function () {
            getManagementReviews();
        });
        var _sendEmailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/SendEmail',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
            modalClass: 'SendEmailModal'
        });
        abp.event.on('app.SendEmail', function () {
            debugger
            _sendEmailModal.open();
        });

        $('#GetManagementReviewsButton').click(function (e) {
            e.preventDefault();
            getManagementReviews();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getManagementReviews();
            }
        });

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;



            if (target == "#js_pill_border_icon-2") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/ManagementReviews/GetStatsVC',
                    dataType: "html",
                    //  data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#js_pill_border_icon-2").html("");
                        $("#js_pill_border_icon-2").html(data);
                        // activate Nestable for list 1



                    },
                    error: function (data) {

                    },
                });


            }

        });

    });
})();