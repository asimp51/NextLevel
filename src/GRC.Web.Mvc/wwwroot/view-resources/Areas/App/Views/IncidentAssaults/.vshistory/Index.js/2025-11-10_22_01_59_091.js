ï»¿(function () {
    $(function () {

        var _$incidentAssaultsTable = $('#IncidentAssaultsTable');
        var _incidentAssaultsService = abp.services.app.incidentAssaults;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentAssaults.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentAssaults.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentAssaults.Delete')
        };

               

		 var _viewIncidentAssaultModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAssaults/ViewincidentAssaultModal',
            modalClass: 'ViewIncidentAssaultModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentAssaultsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentAssaultsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentAssaultsTableFilter').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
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
                                    window.location="/App/IncidentAssaults/ViewIncidentAssault/" + data.record.incidentAssault.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentAssaults/CreateOrEdit/" + data.record.incidentAssault.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentAssault(data.record.incidentAssault);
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
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					},
					{
						targets: 3,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getIncidentAssaults() {
            dataTable.ajax.reload();
        }

        function deleteIncidentAssault(incidentAssault) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentAssaultsService.delete({
                            id: incidentAssault.id
                        }).done(function () {
                            getIncidentAssaults(true);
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
            _incidentAssaultsService
                .getIncidentAssaultsToExcel({
				filter : $('#IncidentAssaultsTableFilter').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentAssaultModalSaved', function () {
            getIncidentAssaults();
        });

		$('#GetIncidentAssaultsButton').click(function (e) {
            e.preventDefault();
            getIncidentAssaults();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentAssaults();
		  }
		});
    });
})();