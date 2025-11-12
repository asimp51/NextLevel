ï»¿(function () {
    $(function () {

        var _$rcaProposedPersonsTable = $('#RCAProposedPersonsTable');
        var _rcaProposedPersonsService = abp.services.app.rcaProposedPersons;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RCAProposedPersons.Create'),
            edit: abp.auth.hasPermission('Pages.RCAProposedPersons.Edit'),
            'delete': abp.auth.hasPermission('Pages.RCAProposedPersons.Delete')
        };

               

		 var _viewRCAProposedPersonModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RCAProposedPersons/ViewrcaProposedPersonModal',
            modalClass: 'ViewRCAProposedPersonModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$rcaProposedPersonsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _rcaProposedPersonsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RCAProposedPersonsTableFilter').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                    window.location="/App/RCAProposedPersons/ViewRCAProposedPerson/" + data.record.rcaProposedPerson.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/RCAProposedPersons/CreateOrEdit/" + data.record.rcaProposedPerson.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRCAProposedPerson(data.record.rcaProposedPerson);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "correctiveActionNCDescription" ,
						 name: "correctiveActionFk.ncDescription" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getRCAProposedPersons() {
            dataTable.ajax.reload();
        }

        function deleteRCAProposedPerson(rcaProposedPerson) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _rcaProposedPersonsService.delete({
                            id: rcaProposedPerson.id
                        }).done(function () {
                            getRCAProposedPersons(true);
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
            _rcaProposedPersonsService
                .getRCAProposedPersonsToExcel({
				filter : $('#RCAProposedPersonsTableFilter').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRCAProposedPersonModalSaved', function () {
            getRCAProposedPersons();
        });

		$('#GetRCAProposedPersonsButton').click(function (e) {
            e.preventDefault();
            getRCAProposedPersons();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRCAProposedPersons();
		  }
		});
    });
})();