ï»¿(function () {
    $(function () {

        var _$tblPostOperationalChecksTable = $('#TblPostOperationalChecksTable');
        var _tblPostOperationalChecksService = abp.services.app.tblPostOperationalChecks;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblPostOperationalChecks.Create'),
            edit: abp.auth.hasPermission('Pages.TblPostOperationalChecks.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblPostOperationalChecks.Delete')
        };

               

		 var _viewTblPostOperationalCheckModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblPostOperationalChecks/ViewtblPostOperationalCheckModal',
            modalClass: 'ViewTblPostOperationalCheckModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblPostOperationalChecksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblPostOperationalChecksService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblPostOperationalChecksTableFilter').val(),
					itemNameFilter: $('#ItemNameFilterId').val()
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
                                    window.location="/App/TblPostOperationalChecks/ViewTblPostOperationalCheck/" + data.record.tblPostOperationalCheck.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblPostOperationalChecks/CreateOrEdit/" + data.record.tblPostOperationalCheck.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblPostOperationalCheck(data.record.tblPostOperationalCheck);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblPostOperationalCheck.itemName",
						 name: "itemName"   
					}
            ]
        });

        function getTblPostOperationalChecks() {
            dataTable.ajax.reload();
        }

        function deleteTblPostOperationalCheck(tblPostOperationalCheck) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblPostOperationalChecksService.delete({
                            id: tblPostOperationalCheck.id
                        }).done(function () {
                            getTblPostOperationalChecks(true);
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
            _tblPostOperationalChecksService
                .getTblPostOperationalChecksToExcel({
				filter : $('#TblPostOperationalChecksTableFilter').val(),
					itemNameFilter: $('#ItemNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblPostOperationalCheckModalSaved', function () {
            getTblPostOperationalChecks();
        });

		$('#GetTblPostOperationalChecksButton').click(function (e) {
            e.preventDefault();
            getTblPostOperationalChecks();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblPostOperationalChecks();
		  }
		});
    });
})();