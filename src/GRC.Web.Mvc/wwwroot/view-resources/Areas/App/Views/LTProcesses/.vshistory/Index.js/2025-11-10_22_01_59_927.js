ï»¿(function () {
    $(function () {

        var _$ltProcessesTable = $('#LTProcessesTable');
        var _ltProcessesService = abp.services.app.lTProcesses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.LTProcesses.Create'),
            edit: abp.auth.hasPermission('Pages.LTProcesses.Edit'),
            'delete': abp.auth.hasPermission('Pages.LTProcesses.Delete')
        };

               

		 var _viewLTProcessModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTProcesses/ViewltProcessModal',
            modalClass: 'ViewLTProcessModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$ltProcessesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ltProcessesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LTProcessesTableFilter').val(),
					minDeparmentIdFilter: $('#MinDeparmentIdFilterId').val(),
					maxDeparmentIdFilter: $('#MaxDeparmentIdFilterId').val(),
					processNameFilter: $('#ProcessNameFilterId').val()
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
                                    window.location="/App/LTProcesses/ViewLTProcess/" + data.record.ltProcess.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/LTProcesses/CreateOrEdit/" + data.record.ltProcess.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLTProcess(data.record.ltProcess);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "ltProcess.deparmentId",
						 name: "deparmentId"   
					},
					{
						targets: 2,
						 data: "ltProcess.processName",
						 name: "processName"   
					}
            ]
        });

        function getLTProcesses() {
            dataTable.ajax.reload();
        }

        function deleteLTProcess(ltProcess) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltProcessesService.delete({
                            id: ltProcess.id
                        }).done(function () {
                            getLTProcesses(true);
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
            _ltProcessesService
                .getLTProcessesToExcel({
				filter : $('#LTProcessesTableFilter').val(),
					minDeparmentIdFilter: $('#MinDeparmentIdFilterId').val(),
					maxDeparmentIdFilter: $('#MaxDeparmentIdFilterId').val(),
					processNameFilter: $('#ProcessNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTProcessModalSaved', function () {
            getLTProcesses();
        });

		$('#GetLTProcessesButton').click(function (e) {
            e.preventDefault();
            getLTProcesses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLTProcesses();
		  }
		});
    });
})();