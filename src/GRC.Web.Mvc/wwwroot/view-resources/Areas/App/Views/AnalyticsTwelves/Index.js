(function () {
    $(function () {

        var _$analyticsTwelvesTable = $('#AnalyticsTwelvesTable');
        var _analyticsTwelvesService = abp.services.app.analyticsTwelves;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AnalyticsTwelves.Create'),
            edit: abp.auth.hasPermission('Pages.AnalyticsTwelves.Edit'),
            'delete': abp.auth.hasPermission('Pages.AnalyticsTwelves.Delete')
        };



        var _viewAnalyticsTwelveModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_Report.js',
            modalClass: 'ViewAnalyticsTwelveModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$analyticsTwelvesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _analyticsTwelvesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#AnalyticsTwelvesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        //minStartDateFilter:  getDateFilter($('#MinStartDateFilterId')),
                        //maxStartDateFilter:  getDateFilter($('#MaxStartDateFilterId')),
                        //minEndDateFilter:  getDateFilter($('#MinEndDateFilterId')),
                        //maxEndDateFilter:  getDateFilter($('#MaxEndDateFilterId')),
                        periodFilter: $('#PeriodFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                        hseSiteSiteNameFilter: $('#HSESiteSiteNameFilterId').val(),
                        analyticReportReportNameFilter: $('#AnalyticReportReportNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('ViewReport'),
                                action: function (data) {
                                    _viewAnalyticsTwelveModal.open({ Id: data.record.analyticsTwelve.id, IsModal: true });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/AnalyticsTwelves/CreateOrEdit/" + data.record.analyticsTwelve.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteAnalyticsTwelve(data.record.analyticsTwelve);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "analyticsTwelve.title",
                    name: "title"
                },
                {
                    targets: 2,
                    data: "analyticsTwelve.description",
                    name: "description"
                },
                //{
                //	targets: 3,
                //	 data: "analyticsTwelve.startDate",
                //	 name: "startDate" ,
                //render: function (startDate) {
                //	if (startDate) {
                //		return moment(startDate).format('L');
                //	}
                //	return "";
                //}

                //},
                //{
                //	targets: 4,
                //	 data: "analyticsTwelve.endDate",
                //	 name: "endDate" ,
                //render: function (endDate) {
                //	if (endDate) {
                //		return moment(endDate).format('L');
                //	}
                //	return "";
                //}

                //},
                //{
                //	targets: 5,
                //	 data: "analyticsTwelve.period",
                //	 name: "period"   
                //},
                {
                    targets: 3,
                    data: "userName",
                    name: "userFk.name",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.analyticsTwelve.userId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName);
                        return $container[0].outerHTML;
                    }

                },
                {
                    targets: 4,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                //{
                //	targets: 8,
                //	 data: "hseSiteSiteName" ,
                //	 name: "hseSiteFk.siteName" 
                //},
                //{
                //	targets: 9,
                //	 data: "analyticReportReportName" ,
                //	 name: "analyticReportFk.reportName" 
                //}
            ]
        });

        function getAnalyticsTwelves() {
            dataTable.ajax.reload();
        }

        function deleteAnalyticsTwelve(analyticsTwelve) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _analyticsTwelvesService.delete({
                            id: analyticsTwelve.id
                        }).done(function () {
                            getAnalyticsTwelves(true);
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



        $('#ExportToExcelButton').click(function () {
            _analyticsTwelvesService
                .getAnalyticsTwelvesToExcel({
                    filter: $('#AnalyticsTwelvesTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minStartDateFilter: getDateFilter($('#MinStartDateFilterId')),
                    maxStartDateFilter: getDateFilter($('#MaxStartDateFilterId')),
                    minEndDateFilter: getDateFilter($('#MinEndDateFilterId')),
                    maxEndDateFilter: getDateFilter($('#MaxEndDateFilterId')),
                    periodFilter: $('#PeriodFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                    hseSiteSiteNameFilter: $('#HSESiteSiteNameFilterId').val(),
                    analyticReportReportNameFilter: $('#AnalyticReportReportNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAnalyticsTwelveModalSaved', function () {
            getAnalyticsTwelves();
        });

        $('#GetAnalyticsTwelvesButton').click(function (e) {
            e.preventDefault();
            getAnalyticsTwelves();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getAnalyticsTwelves();
            }
        });
    });
})();