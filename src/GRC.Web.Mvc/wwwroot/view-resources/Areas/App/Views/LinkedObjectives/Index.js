ï»¿(function () {
    $(function () {

        var _$linkedObjectivesTable = $('#LinkedObjectivesTable');
        var _linkedObjectivesService = abp.services.app.linkedObjectives;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.LinkedObjectives.Create'),
            edit: abp.auth.hasPermission('Pages.LinkedObjectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.LinkedObjectives.Delete')
        };

               

		 var _viewLinkedObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LinkedObjectives/ViewlinkedObjectiveModal',
            modalClass: 'ViewLinkedObjectiveModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$linkedObjectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _linkedObjectivesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LinkedObjectivesTableFilter').val(),
					minLinkedObjectiveIdFilter: $('#MinLinkedObjectiveIdFilterId').val(),
					maxLinkedObjectiveIdFilter: $('#MaxLinkedObjectiveIdFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val()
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
                                    window.location="/App/LinkedObjectives/ViewLinkedObjective/" + data.record.linkedObjective.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/LinkedObjectives/CreateOrEdit/" + data.record.linkedObjective.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLinkedObjective(data.record.linkedObjective);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "linkedObjective.linkedObjectiveId",
						 name: "linkedObjectiveId"   
					},
					{
						targets: 2,
						 data: "objectiveDescription" ,
						 name: "objectiveFk.description" 
					}
            ]
        });

        function getLinkedObjectives() {
            dataTable.ajax.reload();
        }

        function deleteLinkedObjective(linkedObjective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _linkedObjectivesService.delete({
                            id: linkedObjective.id
                        }).done(function () {
                            getLinkedObjectives(true);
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
            _linkedObjectivesService
                .getLinkedObjectivesToExcel({
				filter : $('#LinkedObjectivesTableFilter').val(),
					minLinkedObjectiveIdFilter: $('#MinLinkedObjectiveIdFilterId').val(),
					maxLinkedObjectiveIdFilter: $('#MaxLinkedObjectiveIdFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLinkedObjectiveModalSaved', function () {
            getLinkedObjectives();
        });

		$('#GetLinkedObjectivesButton').click(function (e) {
            e.preventDefault();
            getLinkedObjectives();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLinkedObjectives();
		  }
		});
    });
})();