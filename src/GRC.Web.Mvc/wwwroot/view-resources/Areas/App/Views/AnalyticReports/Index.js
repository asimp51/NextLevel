(function () {
    $(function () {

        var _$analyticReportsTable = $('#AnalyticReportsTable');
        var _analyticReportsService = abp.services.app.analyticReports;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AnalyticReports.Create'),
            edit: abp.auth.hasPermission('Pages.AnalyticReports.Edit'),
            'delete': abp.auth.hasPermission('Pages.AnalyticReports.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReports/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReports/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAnalyticReportModal'
        });       

		 var _viewAnalyticReportModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReports/ViewanalyticReportModal',
            modalClass: 'ViewAnalyticReportModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$analyticReportsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _analyticReportsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AnalyticReportsTableFilter').val(),
					reportNameFilter: $('#ReportNameFilterId').val(),
					startPeriodFilter: $('#StartPeriodFilterId').val(),
					minFromFilter:  getDateFilter($('#MinFromFilterId')),
					maxFromFilter:  getDateFilter($('#MaxFromFilterId')),
					minToFilter:  getDateFilter($('#MinToFilterId')),
					maxToFilter:  getDateFilter($('#MaxToFilterId')),
					userNameFilter: $('#UserNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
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
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewAnalyticReportModal.open({ id: data.record.analyticReport.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.analyticReport.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAnalyticReport(data.record.analyticReport);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "analyticReport.reportName",
						 name: "reportName"   
					},
					{
						targets: 2,
						 data: "analyticReport.startPeriod",
						 name: "startPeriod"   
					},
					{
						targets: 3,
						 data: "analyticReport.from",
						 name: "from" ,
					render: function (from) {
						if (from) {
							return moment(from).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "analyticReport.to",
						 name: "to" ,
					render: function (to) {
						if (to) {
							return moment(to).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 6,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					}
            ]
        });

        function getAnalyticReports() {
            dataTable.ajax.reload();
        }

        function deleteAnalyticReport(analyticReport) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _analyticReportsService.delete({
                            id: analyticReport.id
                        }).done(function () {
                            getAnalyticReports(true);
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

        $('#CreateNewAnalyticReportButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _analyticReportsService
                .getAnalyticReportsToExcel({
				filter : $('#AnalyticReportsTableFilter').val(),
					reportNameFilter: $('#ReportNameFilterId').val(),
					startPeriodFilter: $('#StartPeriodFilterId').val(),
					minFromFilter:  getDateFilter($('#MinFromFilterId')),
					maxFromFilter:  getDateFilter($('#MaxFromFilterId')),
					minToFilter:  getDateFilter($('#MinToFilterId')),
					maxToFilter:  getDateFilter($('#MaxToFilterId')),
					userNameFilter: $('#UserNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAnalyticReportModalSaved', function () {
            getAnalyticReports();
        });

		$('#GetAnalyticReportsButton').click(function (e) {
            e.preventDefault();
            getAnalyticReports();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAnalyticReports();
		  }
		});
    });
})();