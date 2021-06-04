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