(function () {
    $(function () {

        var _$agendaMinutesTable = $('#AgendaMinutesTable');
        var _agendaMinutesService = abp.services.app.agendaMinutes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AgendaMinutes.Create'),
            edit: abp.auth.hasPermission('Pages.AgendaMinutes.Edit'),
            'delete': abp.auth.hasPermission('Pages.AgendaMinutes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaMinutes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaMinutes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaMinuteModal'
        });       

		 var _viewAgendaMinuteModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaMinutes/ViewagendaMinuteModal',
            modalClass: 'ViewAgendaMinuteModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$agendaMinutesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _agendaMinutesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AgendaMinutesTableFilter').val(),
					notesFilter: $('#NotesFilterId').val(),
					minAgendaIdFilter: $('#MinAgendaIdFilterId').val(),
					maxAgendaIdFilter: $('#MaxAgendaIdFilterId').val()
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
                                    _viewAgendaMinuteModal.open({ id: data.record.agendaMinute.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.agendaMinute.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAgendaMinute(data.record.agendaMinute);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "agendaMinute.notes",
						 name: "notes"   
					},
					{
						targets: 2,
						 data: "agendaMinute.agendaId",
						 name: "agendaId"   
					}
            ]
        });

        function getAgendaMinutes() {
            dataTable.ajax.reload();
        }

        function deleteAgendaMinute(agendaMinute) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _agendaMinutesService.delete({
                            id: agendaMinute.id
                        }).done(function () {
                            getAgendaMinutes(true);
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

        $('#CreateNewAgendaMinuteButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _agendaMinutesService
                .getAgendaMinutesToExcel({
				filter : $('#AgendaMinutesTableFilter').val(),
					notesFilter: $('#NotesFilterId').val(),
					minAgendaIdFilter: $('#MinAgendaIdFilterId').val(),
					maxAgendaIdFilter: $('#MaxAgendaIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAgendaMinuteModalSaved', function () {
            getAgendaMinutes();
        });

		$('#GetAgendaMinutesButton').click(function (e) {
            e.preventDefault();
            getAgendaMinutes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAgendaMinutes();
		  }
		});
    });
})();