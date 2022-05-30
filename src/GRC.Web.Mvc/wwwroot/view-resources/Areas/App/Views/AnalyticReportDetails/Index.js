(function () {
    $(function () {

        var _$analyticReportDetailsTable = $('#AnalyticReportDetailsTable');
        var _analyticReportDetailsService = abp.services.app.analyticReportDetails;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AnalyticReportDetails.Create'),
            edit: abp.auth.hasPermission('Pages.AnalyticReportDetails.Edit'),
            'delete': abp.auth.hasPermission('Pages.AnalyticReportDetails.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReportDetails/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReportDetails/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAnalyticReportDetailModal'
        });       

		 var _viewAnalyticReportDetailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReportDetails/ViewanalyticReportDetailModal',
            modalClass: 'ViewAnalyticReportDetailModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$analyticReportDetailsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _analyticReportDetailsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AnalyticReportDetailsTableFilter').val(),
					analyticReportReportNameFilter: $('#AnalyticReportReportNameFilterId').val(),
					anayticsCategoryDisplayNameFilter: $('#AnayticsCategoryDisplayNameFilterId').val()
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
                                    _viewAnalyticReportDetailModal.open({ id: data.record.analyticReportDetail.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.analyticReportDetail.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAnalyticReportDetail(data.record.analyticReportDetail);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "analyticReportReportName" ,
						 name: "analyticReportFk.reportName" 
					},
					{
						targets: 2,
						 data: "anayticsCategoryDisplayName" ,
						 name: "anayticsCategoryFk.displayName" 
					}
            ]
        });

        function getAnalyticReportDetails() {
            dataTable.ajax.reload();
        }

        function deleteAnalyticReportDetail(analyticReportDetail) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _analyticReportDetailsService.delete({
                            id: analyticReportDetail.id
                        }).done(function () {
                            getAnalyticReportDetails(true);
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

        $('#CreateNewAnalyticReportDetailButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _analyticReportDetailsService
                .getAnalyticReportDetailsToExcel({
				filter : $('#AnalyticReportDetailsTableFilter').val(),
					analyticReportReportNameFilter: $('#AnalyticReportReportNameFilterId').val(),
					anayticsCategoryDisplayNameFilter: $('#AnayticsCategoryDisplayNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAnalyticReportDetailModalSaved', function () {
            getAnalyticReportDetails();
        });

		$('#GetAnalyticReportDetailsButton').click(function (e) {
            e.preventDefault();
            getAnalyticReportDetails();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAnalyticReportDetails();
		  }
		});
    });
})();