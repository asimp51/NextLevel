ï»¿(function () {
    $(function () {

        var _$disposalMethodsTable = $('#DisposalMethodsTable');
        var _disposalMethodsService = abp.services.app.disposalMethods;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DisposalMethods.Create'),
            edit: abp.auth.hasPermission('Pages.DisposalMethods.Edit'),
            'delete': abp.auth.hasPermission('Pages.DisposalMethods.Delete')
        };

               

		 var _viewDisposalMethodModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DisposalMethods/ViewdisposalMethodModal',
            modalClass: 'ViewDisposalMethodModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$disposalMethodsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _disposalMethodsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DisposalMethodsTableFilter').val(),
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
                                    window.location="/App/DisposalMethods/ViewDisposalMethod/" + data.record.disposalMethod.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DisposalMethods/CreateOrEdit/" + data.record.disposalMethod.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDisposalMethod(data.record.disposalMethod);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "disposalMethod.disposalMethodName",
						 name: "disposalMethodName"   
					}
            ]
        });

        function getDisposalMethods() {
            dataTable.ajax.reload();
        }

        function deleteDisposalMethod(disposalMethod) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _disposalMethodsService.delete({
                            id: disposalMethod.id
                        }).done(function () {
                            getDisposalMethods(true);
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
            _disposalMethodsService
                .getDisposalMethodsToExcel({
				filter : $('#DisposalMethodsTableFilter').val(),
					disposalMethodNameFilter: $('#DisposalMethodNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDisposalMethodModalSaved', function () {
            getDisposalMethods();
        });

		$('#GetDisposalMethodsButton').click(function (e) {
            e.preventDefault();
            getDisposalMethods();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDisposalMethods();
		  }
		});
    });
})();