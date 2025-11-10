ï»¿(function () {
    $(function () {

        var _$incidentinjuryNaturesTable = $('#IncidentinjuryNaturesTable');
        var _incidentinjuryNaturesService = abp.services.app.incidentinjuryNatures;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentinjuryNatures.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentinjuryNatures.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentinjuryNatures.Delete')
        };

               

		 var _viewIncidentinjuryNatureModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentinjuryNatures/ViewincidentinjuryNatureModal',
            modalClass: 'ViewIncidentinjuryNatureModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentinjuryNaturesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentinjuryNaturesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentinjuryNaturesTableFilter').val(),
					injuryNatureInjuryNatureNameFilter: $('#InjuryNatureInjuryNatureNameFilterId').val(),
					incidentInjuryEmployeeNameFilter: $('#IncidentInjuryEmployeeNameFilterId').val()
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
                                    window.location="/App/IncidentinjuryNatures/ViewIncidentinjuryNature/" + data.record.incidentinjuryNature.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentinjuryNatures/CreateOrEdit/" + data.record.incidentinjuryNature.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentinjuryNature(data.record.incidentinjuryNature);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "injuryNatureInjuryNatureName" ,
						 name: "injuryNatureFk.injuryNatureName" 
					},
					{
						targets: 2,
						 data: "incidentInjuryEmployeeName" ,
						 name: "incidentInjuryFk.employeeName" 
					}
            ]
        });

        function getIncidentinjuryNatures() {
            dataTable.ajax.reload();
        }

        function deleteIncidentinjuryNature(incidentinjuryNature) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentinjuryNaturesService.delete({
                            id: incidentinjuryNature.id
                        }).done(function () {
                            getIncidentinjuryNatures(true);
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
            _incidentinjuryNaturesService
                .getIncidentinjuryNaturesToExcel({
				filter : $('#IncidentinjuryNaturesTableFilter').val(),
					injuryNatureInjuryNatureNameFilter: $('#InjuryNatureInjuryNatureNameFilterId').val(),
					incidentInjuryEmployeeNameFilter: $('#IncidentInjuryEmployeeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentinjuryNatureModalSaved', function () {
            getIncidentinjuryNatures();
        });

		$('#GetIncidentinjuryNaturesButton').click(function (e) {
            e.preventDefault();
            getIncidentinjuryNatures();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentinjuryNatures();
		  }
		});
    });
})();