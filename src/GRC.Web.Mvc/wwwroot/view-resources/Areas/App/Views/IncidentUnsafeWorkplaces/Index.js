ï»¿(function () {
    $(function () {

        var _$incidentUnsafeWorkplacesTable = $('#IncidentUnsafeWorkplacesTable');
        var _incidentUnsafeWorkplacesService = abp.services.app.incidentUnsafeWorkplaces;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentUnsafeWorkplaces.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentUnsafeWorkplaces.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentUnsafeWorkplaces.Delete')
        };

               

		 var _viewIncidentUnsafeWorkplaceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeWorkplaces/ViewincidentUnsafeWorkplaceModal',
            modalClass: 'ViewIncidentUnsafeWorkplaceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentUnsafeWorkplacesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentUnsafeWorkplacesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentUnsafeWorkplacesTableFilter').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val(),
					incidentUnsafeConditionNameFilter: $('#IncidentUnsafeConditionNameFilterId').val()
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
                                    window.location="/App/IncidentUnsafeWorkplaces/ViewIncidentUnsafeWorkplace/" + data.record.incidentUnsafeWorkplace.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentUnsafeWorkplaces/CreateOrEdit/" + data.record.incidentUnsafeWorkplace.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentUnsafeWorkplace(data.record.incidentUnsafeWorkplace);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					},
					{
						targets: 2,
						 data: "incidentUnsafeConditionName" ,
						 name: "incidentUnsafeConditionFk.name" 
					}
            ]
        });

        function getIncidentUnsafeWorkplaces() {
            dataTable.ajax.reload();
        }

        function deleteIncidentUnsafeWorkplace(incidentUnsafeWorkplace) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentUnsafeWorkplacesService.delete({
                            id: incidentUnsafeWorkplace.id
                        }).done(function () {
                            getIncidentUnsafeWorkplaces(true);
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
            _incidentUnsafeWorkplacesService
                .getIncidentUnsafeWorkplacesToExcel({
				filter : $('#IncidentUnsafeWorkplacesTableFilter').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val(),
					incidentUnsafeConditionNameFilter: $('#IncidentUnsafeConditionNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentUnsafeWorkplaceModalSaved', function () {
            getIncidentUnsafeWorkplaces();
        });

		$('#GetIncidentUnsafeWorkplacesButton').click(function (e) {
            e.preventDefault();
            getIncidentUnsafeWorkplaces();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentUnsafeWorkplaces();
		  }
		});
    });
})();