ï»¿(function () {
    $(function () {

        var _$tblQMSDisposalMethodsTable = $('#TblQMSDisposalMethodsTable');
        var _tblQMSDisposalMethodsService = abp.services.app.tblQMSDisposalMethods;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSDisposalMethods.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSDisposalMethods.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSDisposalMethods.Delete')
        };

               

		 var _viewTblQMSDisposalMethodModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSDisposalMethods/ViewtblQMSDisposalMethodModal',
            modalClass: 'ViewTblQMSDisposalMethodModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSDisposalMethodsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSDisposalMethodsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSDisposalMethodsTableFilter').val(),
					disposalMethodNameFilter: $('#DisposalMethodNameFilterId').val()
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
                                    window.location="/App/TblQMSDisposalMethods/ViewTblQMSDisposalMethod/" + data.record.tblQMSDisposalMethod.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSDisposalMethods/CreateOrEdit/" + data.record.tblQMSDisposalMethod.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSDisposalMethod(data.record.tblQMSDisposalMethod);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSDisposalMethod.disposalMethodName",
						 name: "disposalMethodName"   
					}
            ]
        });

        function getTblQMSDisposalMethods() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSDisposalMethod(tblQMSDisposalMethod) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSDisposalMethodsService.delete({
                            id: tblQMSDisposalMethod.id
                        }).done(function () {
                            getTblQMSDisposalMethods(true);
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
            _tblQMSDisposalMethodsService
                .getTblQMSDisposalMethodsToExcel({
				filter : $('#TblQMSDisposalMethodsTableFilter').val(),
					disposalMethodNameFilter: $('#DisposalMethodNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSDisposalMethodModalSaved', function () {
            getTblQMSDisposalMethods();
        });

		$('#GetTblQMSDisposalMethodsButton').click(function (e) {
            e.preventDefault();
            getTblQMSDisposalMethods();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSDisposalMethods();
		  }
		});
    });
})();