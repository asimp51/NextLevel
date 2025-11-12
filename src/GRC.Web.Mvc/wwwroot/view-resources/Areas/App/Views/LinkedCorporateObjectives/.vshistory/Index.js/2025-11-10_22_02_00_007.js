ï»¿(function () {
    $(function () {

        var _$linkedCorporateObjectivesTable = $('#LinkedCorporateObjectivesTable');
        var _linkedCorporateObjectivesService = abp.services.app.linkedCorporateObjectives;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.LinkedCorporateObjectives.Create'),
            edit: abp.auth.hasPermission('Pages.LinkedCorporateObjectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.LinkedCorporateObjectives.Delete')
        };

               

		 var _viewLinkedCorporateObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LinkedCorporateObjectives/ViewlinkedCorporateObjectiveModal',
            modalClass: 'ViewLinkedCorporateObjectiveModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$linkedCorporateObjectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _linkedCorporateObjectivesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LinkedCorporateObjectivesTableFilter').val(),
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
                                    window.location="/App/LinkedCorporateObjectives/ViewLinkedCorporateObjective/" + data.record.linkedCorporateObjective.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/LinkedCorporateObjectives/CreateOrEdit/" + data.record.linkedCorporateObjective.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLinkedCorporateObjective(data.record.linkedCorporateObjective);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "linkedCorporateObjective.linkedObjectiveId",
						 name: "linkedObjectiveId"   
					},
					{
						targets: 2,
						 data: "objectiveDescription" ,
						 name: "objectiveFk.description" 
					}
            ]
        });

        function getLinkedCorporateObjectives() {
            dataTable.ajax.reload();
        }

        function deleteLinkedCorporateObjective(linkedCorporateObjective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _linkedCorporateObjectivesService.delete({
                            id: linkedCorporateObjective.id
                        }).done(function () {
                            getLinkedCorporateObjectives(true);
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
            _linkedCorporateObjectivesService
                .getLinkedCorporateObjectivesToExcel({
				filter : $('#LinkedCorporateObjectivesTableFilter').val(),
					minLinkedObjectiveIdFilter: $('#MinLinkedObjectiveIdFilterId').val(),
					maxLinkedObjectiveIdFilter: $('#MaxLinkedObjectiveIdFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLinkedCorporateObjectiveModalSaved', function () {
            getLinkedCorporateObjectives();
        });

		$('#GetLinkedCorporateObjectivesButton').click(function (e) {
            e.preventDefault();
            getLinkedCorporateObjectives();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLinkedCorporateObjectives();
		  }
		});
    });
})();