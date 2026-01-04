(function () {
    $(function () {

        var _$analyticsTwelveDetailsTable = $('#AnalyticsTwelveDetailsTable');
        var _analyticsTwelveDetailsService = abp.services.app.analyticsTwelveDetails;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AnalyticsTwelveDetails.Create'),
            edit: abp.auth.hasPermission('Pages.AnalyticsTwelveDetails.Edit'),
            'delete': abp.auth.hasPermission('Pages.AnalyticsTwelveDetails.Delete')
        };

               

		 var _viewAnalyticsTwelveDetailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelveDetails/ViewanalyticsTwelveDetailModal',
            modalClass: 'ViewAnalyticsTwelveDetailModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$analyticsTwelveDetailsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _analyticsTwelveDetailsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AnalyticsTwelveDetailsTableFilter').val(),
					minCountFilter: $('#MinCountFilterId').val(),
					maxCountFilter: $('#MaxCountFilterId').val(),
					valueFilter: $('#ValueFilterId').val(),
					analyticsTwelveTitleFilter: $('#AnalyticsTwelveTitleFilterId').val(),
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
                                    window.location="/App/AnalyticsTwelveDetails/ViewAnalyticsTwelveDetail/" + data.record.analyticsTwelveDetail.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/AnalyticsTwelveDetails/CreateOrEdit/" + data.record.analyticsTwelveDetail.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAnalyticsTwelveDetail(data.record.analyticsTwelveDetail);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "analyticsTwelveDetail.count",
						 name: "count"   
					},
					{
						targets: 2,
						 data: "analyticsTwelveDetail.value",
						 name: "value"   
					},
					{
						targets: 3,
						 data: "analyticsTwelveTitle" ,
						 name: "analyticsTwelveFk.title" 
					},
					{
						targets: 4,
						 data: "anayticsCategoryDisplayName" ,
						 name: "anayticsCategoryFk.displayName" 
					}
            ]
        });

        function getAnalyticsTwelveDetails() {
            dataTable.ajax.reload();
        }

        function deleteAnalyticsTwelveDetail(analyticsTwelveDetail) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _analyticsTwelveDetailsService.delete({
                            id: analyticsTwelveDetail.id
                        }).done(function () {
                            getAnalyticsTwelveDetails(true);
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
            _analyticsTwelveDetailsService
                .getAnalyticsTwelveDetailsToExcel({
				filter : $('#AnalyticsTwelveDetailsTableFilter').val(),
					minCountFilter: $('#MinCountFilterId').val(),
					maxCountFilter: $('#MaxCountFilterId').val(),
					valueFilter: $('#ValueFilterId').val(),
					analyticsTwelveTitleFilter: $('#AnalyticsTwelveTitleFilterId').val(),
					anayticsCategoryDisplayNameFilter: $('#AnayticsCategoryDisplayNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAnalyticsTwelveDetailModalSaved', function () {
            getAnalyticsTwelveDetails();
        });

		$('#GetAnalyticsTwelveDetailsButton').click(function (e) {
            e.preventDefault();
            getAnalyticsTwelveDetails();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAnalyticsTwelveDetails();
		  }
		});
    });
})();