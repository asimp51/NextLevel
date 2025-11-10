ï»¿(function () {
    $(function () {

        var _$tblFSItemsTable = $('#TblFSItemsTable');
        var _tblFSItemsService = abp.services.app.tblFSItems;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblFSItems.Create'),
            edit: abp.auth.hasPermission('Pages.TblFSItems.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblFSItems.Delete')
        };

               

		 var _viewTblFSItemModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblFSItems/ViewtblFSItemModal',
            modalClass: 'ViewTblFSItemModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblFSItemsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblFSItemsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblFSItemsTableFilter').val(),
					itemFilter: $('#ItemFilterId').val()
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
                                    window.location="/App/TblFSItems/ViewTblFSItem/" + data.record.tblFSItem.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblFSItems/CreateOrEdit/" + data.record.tblFSItem.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblFSItem(data.record.tblFSItem);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblFSItem.item",
						 name: "item"   
					}
            ]
        });

        function getTblFSItems() {
            dataTable.ajax.reload();
        }

        function deleteTblFSItem(tblFSItem) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblFSItemsService.delete({
                            id: tblFSItem.id
                        }).done(function () {
                            getTblFSItems(true);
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
            _tblFSItemsService
                .getTblFSItemsToExcel({
				filter : $('#TblFSItemsTableFilter').val(),
					itemFilter: $('#ItemFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblFSItemModalSaved', function () {
            getTblFSItems();
        });

		$('#GetTblFSItemsButton').click(function (e) {
            e.preventDefault();
            getTblFSItems();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblFSItems();
		  }
		});
    });
})();