(function () {
    $(function () {

        var _$managementReviewsTable = $('#ManagementReviewsTable');
        var _managementReviewsService = abp.services.app.managementReviews;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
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
            processing: true,
            listAction: {
                ajaxFunction: _managementReviewsService.getAll,
                inputFilter: function () {
                    return {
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
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 6,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            //{
                            //                          text: app.localize('View'),
                            //                          action: function (data) {
                            //                              window.location="/App/ManagementReviews/ViewManagementReview/" + data.record.managementReview.id;
                            //                          }
                            //                  },
                            {
                                text: app.localize('Gotomeeting'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/ManagementReviews/CreateOrEdit/" + data.record.managementReview.id;
                                }
                            },
                            {
                                text: app.localize('ViewMinutes'),
                                visible: function () {
                                    return _permissions.delete;
                                }
                            },
                            {
                                text: app.localize('Renotify'),
                                visible: function () {
                                    return _permissions.delete;
                                }

                            },
                            {
                                text: app.localize('Cancel'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteManagementReview(data.record.managementReview);
                                }
                            }

                        ]
                    }
                },
                {
                    targets: 0,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 1,
                    data: "ltMeetingTypeMeetingTypeName",
                    name: "meetingTypeFk.meetingTypeName"
                },
                {
                    targets: 2,
                    data: "managementReview.meetingLocation",
                    name: "meetingLocation"
                },
                {
                    targets: 3,
                    data: "managementReview.startTime",
                    name: "startTime",
                    render: function (startTime) {
                        if (startTime) {
                            return moment(startTime).format('DD/MM/YYYY hh:mm');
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
                    targets: 4,
                    data: "managementReview.isNotify",
                    name: "isNotify",
                    render: function (isNotify) {
                        if (isNotify) {
                            return '<div class="text-center"><i class="fa fa-check fa-lg kt--font-success" title="True"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle fa-lg" title="False"></i></div>';
                    }

                },
                {
                    targets: 5,
                    data: "managementReview.isCompleted",
                    name: "isCompleted",
                    render: function (isCompleted) {
                        if (isCompleted) {
                            return '<div class="text-center"><i class="fa fa-check fa-lg kt--font-success" title="True"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle fa-lg" title="False"></i></div>';
                    }

                },
            ]
        });

        var chartdata = _managementReviewsService.getChartDataWithStatus({
            id: 0
        }).done(function (data) {
            debugger;

            // var randomScalingFacto = one;
            var randomScalingFactor = function () { 22 };
            //var randomScalingFactor1 = function () { return two };
            //var randomScalingFactor2 = function () { return three };
            // var barChartData = chartdata;
            var randomScalingFactor = function () {
                return (Math.random() > 0.5 ? 1.0 : -1.0) * Math.round(Math.random() * 100);
            };
            var randomColorFactor = function () {
                return Math.round(Math.random() * 255);
            };
            var randomColor = function () {
                return 'rgba(' +
                    randomColorFactor() +
                    ',' +
                    randomColorFactor() +
                    ',' +
                    randomColorFactor() +
                    ',.7)';
            };

            var barChartData = chartdata;



            var ctx = document.getElementById("lineChart").getContext("2d");

            Chart.Bar(ctx,
                {
                    data: barChartData,
                    options: {
                        responsive: true,
                        hoverMode: 'label',
                        hoverAnimationDuration: 400,
                        stacked: false,
                        tooltips: {
                            mode: "label",
                            callbacks: {
                                title: function (tooltipItem, data) {

                                    return tooltipItem[0].xLabel;
                                },
                                label: function (tooltipItem, data) {

                                    if (tooltipItem.datasetIndex === 0) {
                                        return "Completed: " + tooltipItem.yLabel;
                                    } else if (tooltipItem.datasetIndex === 1) {
                                        return "Not Completed: " + tooltipItem.yLabel;
                                    }
                                },
                                beforeTitle: function () {
                                    return "";
                                },
                                afterTitle: function () {
                                    return "";
                                },
                                beforeBody: function () {
                                    return "";
                                },
                                afterBody: function () {
                                    return "";
                                },
                                beforeFooter: function () {
                                    return "";
                                },
                                footer: function () {
                                    return "";
                                },
                                afterFooter: function () {
                                    return "";
                                },
                            }
                        },
                        scales: {
                            yAxes: [
                                {
                                    scaleLabel: {
                                        display: false,
                                        labelString: '# of Failures Reported'
                                    },
                                    type: "linear",
                                    // only linear but allow scale type registration. This allows extensions to exist solely for log scale for instance
                                    display: true,
                                    position: "left",
                                    id: "y-axis-1",
                                    ticks: {
                                        suggestedMin: 0 // minimum will be 0, unless there is a lower value.
                                        // OR //
                                        //beginAtZero: true   // minimum value will be 0.,

                                    }
                                }, {
                                    scaleLabel: {
                                        display: false,
                                        labelString: 'Open'
                                    },
                                    type: "linear",
                                    // only linear but allow scale type registration. This allows extensions to exist solely for log scale for instance
                                    display: true,
                                    position: "left",
                                    id: "y-axis-1",
                                    ticks: {
                                        userCallback: function (value, index, values) {
                                            // Convert the number to a string and splite the string every 3 charaters from the end
                                            //value = value.toString();
                                            //value = value.split(/(?=(?:...)*$)/);

                                            //// Convert the array to a string and format the output
                                            //value = value.join('.');
                                            return value;
                                        }
                                    },
                                    gridLines: {
                                        drawOnChartArea: false
                                    }
                                }
                            ],
                            xAxes: [
                                {
                                    ticks: {
                                        minRotation: 90,
                                        maxRotation: 90,
                                        autoSkip: false
                                    }
                                }
                            ]
                        }

                    }
                });


        })


        function getManagementReviews() {
            dataTable.ajax.reload();
        }

        function deleteManagementReview(managementReview) {
            abp.message.confirm(
                '',
                app.localize('Doyouwanttocancelthismeetingandnotifytoinvitees'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementReviewsService.delete({
                            id: managementReview.id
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

        abp.event.on('app.createOrEditManagementReviewModalSaved', function () {
            getManagementReviews();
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
    });
})();