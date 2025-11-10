ï»¿(function () {
    $(function () {

        var _$correctiveActionCommunicatesTable = $('#CorrectiveActionCommunicatesTable');
        var _correctiveActionCommunicatesService = abp.services.app.correctiveActionCommunicates;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.CorrectiveActionCommunicates.Create'),
            edit: abp.auth.hasPermission('Pages.CorrectiveActionCommunicates.Edit'),
            'delete': abp.auth.hasPermission('Pages.CorrectiveActionCommunicates.Delete')
        };

               

		 var _viewCorrectiveActionCommunicateModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActionCommunicates/ViewcorrectiveActionCommunicateModal',
            modalClass: 'ViewCorrectiveActionCommunicateModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$correctiveActionCommunicatesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _correctiveActionCommunicatesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#CorrectiveActionCommunicatesTableFilter').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val()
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
                                    window.location="/App/CorrectiveActionCommunicates/ViewCorrectiveActionCommunicate/" + data.record.correctiveActionCommunicate.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/CorrectiveActionCommunicates/CreateOrEdit/" + data.record.correctiveActionCommunicate.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteCorrectiveActionCommunicate(data.record.correctiveActionCommunicate);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 2,
						 data: "correctiveActionNCDescription" ,
						 name: "correctiveActionFk.ncDescription" 
					}
            ]
        });

        function getCorrectiveActionCommunicates() {
            dataTable.ajax.reload();
        }

        function deleteCorrectiveActionCommunicate(correctiveActionCommunicate) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _correctiveActionCommunicatesService.delete({
                            id: correctiveActionCommunicate.id
                        }).done(function () {
                            getCorrectiveActionCommunicates(true);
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
            _correctiveActionCommunicatesService
                .getCorrectiveActionCommunicatesToExcel({
				filter : $('#CorrectiveActionCommunicatesTableFilter').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCorrectiveActionCommunicateModalSaved', function () {
            getCorrectiveActionCommunicates();
        });

		$('#GetCorrectiveActionCommunicatesButton').click(function (e) {
            e.preventDefault();
            getCorrectiveActionCommunicates();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getCorrectiveActionCommunicates();
		  }
		});
    });
})();