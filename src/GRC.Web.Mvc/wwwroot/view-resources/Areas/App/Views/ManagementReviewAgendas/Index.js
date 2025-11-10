ï»¿(function () {
    $(function () {

        var _$managementReviewAgendasTable = $('#ManagementReviewAgendasTable');
        var _managementReviewAgendasService = abp.services.app.managementReviewAgendas;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ManagementReviewAgendas.Create'),
            edit: abp.auth.hasPermission('Pages.ManagementReviewAgendas.Edit'),
            'delete': abp.auth.hasPermission('Pages.ManagementReviewAgendas.Delete')
        };

               

		 var _viewManagementReviewAgendaModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviewAgendas/ViewmanagementReviewAgendaModal',
            modalClass: 'ViewManagementReviewAgendaModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$managementReviewAgendasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _managementReviewAgendasService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ManagementReviewAgendasTableFilter').val(),
					minManagementReviewIdFilter: $('#MinManagementReviewIdFilterId').val(),
					maxManagementReviewIdFilter: $('#MaxManagementReviewIdFilterId').val(),
					meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val()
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
                                    window.location="/App/ManagementReviewAgendas/ViewManagementReviewAgenda/" + data.record.managementReviewAgenda.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ManagementReviewAgendas/CreateOrEdit/" + data.record.managementReviewAgenda.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteManagementReviewAgenda(data.record.managementReviewAgenda);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "managementReviewAgenda.managementReviewId",
						 name: "managementReviewId"   
					},
					{
						targets: 2,
						 data: "managementReviewAgenda.meetingAgenda",
						 name: "meetingAgenda"   
					},
					{
						targets: 3,
						 data: "managementReviewAgenda.progress",
						 name: "progress"   
					}
            ]
        });

        function getManagementReviewAgendas() {
            dataTable.ajax.reload();
        }

        function deleteManagementReviewAgenda(managementReviewAgenda) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementReviewAgendasService.delete({
                            id: managementReviewAgenda.id
                        }).done(function () {
                            getManagementReviewAgendas(true);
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
            _managementReviewAgendasService
                .getManagementReviewAgendasToExcel({
				filter : $('#ManagementReviewAgendasTableFilter').val(),
					minManagementReviewIdFilter: $('#MinManagementReviewIdFilterId').val(),
					maxManagementReviewIdFilter: $('#MaxManagementReviewIdFilterId').val(),
					meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditManagementReviewAgendaModalSaved', function () {
            getManagementReviewAgendas();
        });

		$('#GetManagementReviewAgendasButton').click(function (e) {
            e.preventDefault();
            getManagementReviewAgendas();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getManagementReviewAgendas();
		  }
		});
    });
})();