ï»¿(function () {
    $(function () {

        var _$objectiveResponsibilitiesTable = $('#ObjectiveResponsibilitiesTable');
        var _objectiveResponsibilitiesService = abp.services.app.objectiveResponsibilities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ObjectiveResponsibilities.Create'),
            edit: abp.auth.hasPermission('Pages.ObjectiveResponsibilities.Edit'),
            'delete': abp.auth.hasPermission('Pages.ObjectiveResponsibilities.Delete')
        };

               

		 var _viewObjectiveResponsibilityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveResponsibilities/ViewobjectiveResponsibilityModal',
            modalClass: 'ViewObjectiveResponsibilityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$objectiveResponsibilitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _objectiveResponsibilitiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ObjectiveResponsibilitiesTableFilter').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val(),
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
                                    window.location="/App/ObjectiveResponsibilities/ViewObjectiveResponsibility/" + data.record.objectiveResponsibility.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ObjectiveResponsibilities/CreateOrEdit/" + data.record.objectiveResponsibility.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteObjectiveResponsibility(data.record.objectiveResponsibility);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "objectiveDescription" ,
						 name: "objectiveFk.description" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getObjectiveResponsibilities() {
            dataTable.ajax.reload();
        }

        function deleteObjectiveResponsibility(objectiveResponsibility) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectiveResponsibilitiesService.delete({
                            id: objectiveResponsibility.id
                        }).done(function () {
                            getObjectiveResponsibilities(true);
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
            _objectiveResponsibilitiesService
                .getObjectiveResponsibilitiesToExcel({
				filter : $('#ObjectiveResponsibilitiesTableFilter').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditObjectiveResponsibilityModalSaved', function () {
            getObjectiveResponsibilities();
        });

		$('#GetObjectiveResponsibilitiesButton').click(function (e) {
            e.preventDefault();
            getObjectiveResponsibilities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getObjectiveResponsibilities();
		  }
		});
    });
})();