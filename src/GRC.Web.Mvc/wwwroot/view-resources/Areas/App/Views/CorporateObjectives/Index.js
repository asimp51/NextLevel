ï»¿(function () {
    $(function () {

        var _$corporateObjectivesTable = $('#CorporateObjectivesTable');
        var _corporateObjectivesService = abp.services.app.corporateObjectives;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.CorporateObjectives.Create'),
            edit: abp.auth.hasPermission('Pages.CorporateObjectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.CorporateObjectives.Delete')
        };

               

		 var _viewCorporateObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorporateObjectives/ViewcorporateObjectiveModal',
            modalClass: 'ViewCorporateObjectiveModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$corporateObjectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _corporateObjectivesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#CorporateObjectivesTableFilter').val(),
					objectiveFilter: $('#ObjectiveFilterId').val()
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
                                    window.location="/App/CorporateObjectives/ViewCorporateObjective/" + data.record.corporateObjective.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/CorporateObjectives/CreateOrEdit/" + data.record.corporateObjective.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteCorporateObjective(data.record.corporateObjective);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "corporateObjective.objective",
						 name: "objective"   
					}
            ]
        });

        function getCorporateObjectives() {
            dataTable.ajax.reload();
        }

        function deleteCorporateObjective(corporateObjective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _corporateObjectivesService.delete({
                            id: corporateObjective.id
                        }).done(function () {
                            getCorporateObjectives(true);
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
            _corporateObjectivesService
                .getCorporateObjectivesToExcel({
				filter : $('#CorporateObjectivesTableFilter').val(),
					objectiveFilter: $('#ObjectiveFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCorporateObjectiveModalSaved', function () {
            getCorporateObjectives();
        });

		$('#GetCorporateObjectivesButton').click(function (e) {
            e.preventDefault();
            getCorporateObjectives();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getCorporateObjectives();
		  }
		});
    });
})();