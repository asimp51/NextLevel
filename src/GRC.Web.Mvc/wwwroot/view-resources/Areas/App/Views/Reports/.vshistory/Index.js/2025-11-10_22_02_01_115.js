ï»¿(function () {
    $(function () {

        var _$reportsTable = $('#ReportsTable');
        var _reportsService = abp.services.app.reports;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.Reports.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.Reports.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.Reports.Delete')
        };

               

		 var _viewReportModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Reports/ViewreportModal',
            modalClass: 'ViewReportModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$reportsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _reportsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ReportsTableFilter').val(),
					minReportLayoutFilter: $('#MinReportLayoutFilterId').val(),
					maxReportLayoutFilter: $('#MaxReportLayoutFilterId').val(),
					titleFilter: $('#TitleFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    window.location="/App/Reports/ViewReport/" + data.record.report.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Reports/CreateOrEdit/" + data.record.report.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteReport(data.record.report);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "report.reportLayout",
						 name: "reportLayout"   
					},
					{
						targets: 3,
						 data: "report.title",
						 name: "title"   
					},
					{
						targets: 4,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getReports() {
            dataTable.ajax.reload();
        }

        function deleteReport(report) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _reportsService.delete({
                            id: report.id
                        }).done(function () {
                            getReports(true);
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
            _reportsService
                .getReportsToExcel({
				filter : $('#ReportsTableFilter').val(),
					minReportLayoutFilter: $('#MinReportLayoutFilterId').val(),
					maxReportLayoutFilter: $('#MaxReportLayoutFilterId').val(),
					titleFilter: $('#TitleFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditReportModalSaved', function () {
            getReports();
        });

		$('#GetReportsButton').click(function (e) {
            e.preventDefault();
            getReports();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getReports();
		  }
		});
		
		
		
    });
})();
