(function () {
    $(function () {

        var _$meetingAgendasTable = $('#MeetingAgendasTable');
        var _meetingAgendasService = abp.services.app.meetingAgendas;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.MeetingAgendas.Create'),
            edit: abp.auth.hasPermission('Pages.MeetingAgendas.Edit'),
            'delete': abp.auth.hasPermission('Pages.MeetingAgendas.Delete')
        };

               

		 var _viewMeetingAgendaModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAgendas/ViewmeetingAgendaModal',
            modalClass: 'ViewMeetingAgendaModal'
        });

      
    

		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$meetingAgendasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _meetingAgendasService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#MeetingAgendasTableFilter').val(),
					meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
					ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val()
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
                                    window.location="/App/MeetingAgendas/ViewMeetingAgenda/" + data.record.meetingAgenda.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/MeetingAgendas/CreateOrEdit/" + data.record.meetingAgenda.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteMeetingAgenda(data.record.meetingAgenda);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "meetingAgenda.meetingAgenda",
						 name: "meetingAgenda"   
					},
					{
						targets: 2,
						 data: "ltMeetingTypeMeetingTypeName" ,
						 name: "ltMeetingTypeFk.meetingTypeName" 
					}
            ]
        });

        function getMeetingAgendas() {
            dataTable.ajax.reload();
        }

        function deleteMeetingAgenda(meetingAgenda) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _meetingAgendasService.delete({
                            id: meetingAgenda.id
                        }).done(function () {
                            getMeetingAgendas(true);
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
            _meetingAgendasService
                .getMeetingAgendasToExcel({
				filter : $('#MeetingAgendasTableFilter').val(),
					meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
					ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditMeetingAgendaModalSaved', function () {
            getMeetingAgendas();
        });

		$('#GetMeetingAgendasButton').click(function (e) {
            e.preventDefault();
            getMeetingAgendas();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getMeetingAgendas();
		  }
		});
    });
})();