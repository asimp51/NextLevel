ï»¿(function () {
    $(function () {

        var _$tblHSEWorkPermitStatusesTable = $('#TblHSEWorkPermitStatusesTable');
        var _tblHSEWorkPermitStatusesService = abp.services.app.tblHSEWorkPermitStatuses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEWorkPermitStatuses.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEWorkPermitStatuses.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEWorkPermitStatuses.Delete')
        };

               

		 var _viewTblHSEWorkPermitStatusModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEWorkPermitStatuses/ViewtblHSEWorkPermitStatusModal',
            modalClass: 'ViewTblHSEWorkPermitStatusModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEWorkPermitStatusesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEWorkPermitStatusesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEWorkPermitStatusesTableFilter').val(),
					workPermitStatusNameFilter: $('#WorkPermitStatusNameFilterId').val()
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
                                    window.location="/App/TblHSEWorkPermitStatuses/ViewTblHSEWorkPermitStatus/" + data.record.tblHSEWorkPermitStatus.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEWorkPermitStatuses/CreateOrEdit/" + data.record.tblHSEWorkPermitStatus.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEWorkPermitStatus(data.record.tblHSEWorkPermitStatus);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEWorkPermitStatus.workPermitStatusName",
						 name: "workPermitStatusName"   
					}
            ]
        });

        function getTblHSEWorkPermitStatuses() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEWorkPermitStatus(tblHSEWorkPermitStatus) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEWorkPermitStatusesService.delete({
                            id: tblHSEWorkPermitStatus.id
                        }).done(function () {
                            getTblHSEWorkPermitStatuses(true);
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
            _tblHSEWorkPermitStatusesService
                .getTblHSEWorkPermitStatusesToExcel({
				filter : $('#TblHSEWorkPermitStatusesTableFilter').val(),
					workPermitStatusNameFilter: $('#WorkPermitStatusNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEWorkPermitStatusModalSaved', function () {
            getTblHSEWorkPermitStatuses();
        });

		$('#GetTblHSEWorkPermitStatusesButton').click(function (e) {
            e.preventDefault();
            getTblHSEWorkPermitStatuses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEWorkPermitStatuses();
		  }
		});
    });
})();