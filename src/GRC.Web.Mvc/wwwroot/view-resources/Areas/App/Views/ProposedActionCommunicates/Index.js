ï»¿(function () {
    $(function () {

        var _$proposedActionCommunicatesTable = $('#ProposedActionCommunicatesTable');
        var _proposedActionCommunicatesService = abp.services.app.proposedActionCommunicates;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProposedActionCommunicates.Create'),
            edit: abp.auth.hasPermission('Pages.ProposedActionCommunicates.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProposedActionCommunicates.Delete')
        };

               

		 var _viewProposedActionCommunicateModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProposedActionCommunicates/ViewproposedActionCommunicateModal',
            modalClass: 'ViewProposedActionCommunicateModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$proposedActionCommunicatesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _proposedActionCommunicatesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProposedActionCommunicatesTableFilter').val(),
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
                                    window.location="/App/ProposedActionCommunicates/ViewProposedActionCommunicate/" + data.record.proposedActionCommunicate.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ProposedActionCommunicates/CreateOrEdit/" + data.record.proposedActionCommunicate.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProposedActionCommunicate(data.record.proposedActionCommunicate);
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

        function getProposedActionCommunicates() {
            dataTable.ajax.reload();
        }

        function deleteProposedActionCommunicate(proposedActionCommunicate) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _proposedActionCommunicatesService.delete({
                            id: proposedActionCommunicate.id
                        }).done(function () {
                            getProposedActionCommunicates(true);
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
            _proposedActionCommunicatesService
                .getProposedActionCommunicatesToExcel({
				filter : $('#ProposedActionCommunicatesTableFilter').val(),
					correctiveActionNCDescriptionFilter: $('#CorrectiveActionNCDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProposedActionCommunicateModalSaved', function () {
            getProposedActionCommunicates();
        });

		$('#GetProposedActionCommunicatesButton').click(function (e) {
            e.preventDefault();
            getProposedActionCommunicates();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProposedActionCommunicates();
		  }
		});
    });
})();