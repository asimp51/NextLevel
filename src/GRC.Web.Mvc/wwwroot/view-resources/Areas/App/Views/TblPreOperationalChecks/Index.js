ï»¿(function () {
    $(function () {

        var _$tblPreOperationalChecksTable = $('#TblPreOperationalChecksTable');
        var _tblPreOperationalChecksService = abp.services.app.tblPreOperationalChecks;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblPreOperationalChecks.Create'),
            edit: abp.auth.hasPermission('Pages.TblPreOperationalChecks.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblPreOperationalChecks.Delete')
        };

               

		 var _viewTblPreOperationalCheckModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblPreOperationalChecks/ViewtblPreOperationalCheckModal',
            modalClass: 'ViewTblPreOperationalCheckModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblPreOperationalChecksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblPreOperationalChecksService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblPreOperationalChecksTableFilter').val(),
					itemnameFilter: $('#ItemnameFilterId').val()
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
                                    window.location="/App/TblPreOperationalChecks/ViewTblPreOperationalCheck/" + data.record.tblPreOperationalCheck.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblPreOperationalChecks/CreateOrEdit/" + data.record.tblPreOperationalCheck.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblPreOperationalCheck(data.record.tblPreOperationalCheck);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblPreOperationalCheck.itemname",
						 name: "itemname"   
					}
            ]
        });

        function getTblPreOperationalChecks() {
            dataTable.ajax.reload();
        }

        function deleteTblPreOperationalCheck(tblPreOperationalCheck) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblPreOperationalChecksService.delete({
                            id: tblPreOperationalCheck.id
                        }).done(function () {
                            getTblPreOperationalChecks(true);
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
            _tblPreOperationalChecksService
                .getTblPreOperationalChecksToExcel({
				filter : $('#TblPreOperationalChecksTableFilter').val(),
					itemnameFilter: $('#ItemnameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblPreOperationalCheckModalSaved', function () {
            getTblPreOperationalChecks();
        });

		$('#GetTblPreOperationalChecksButton').click(function (e) {
            e.preventDefault();
            getTblPreOperationalChecks();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblPreOperationalChecks();
		  }
		});
    });
})();