ï»¿(function () {
    $(function () {

        var _$incidentHarmsTable = $('#IncidentHarmsTable');
        var _incidentHarmsService = abp.services.app.incidentHarms;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentHarms.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentHarms.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentHarms.Delete')
        };

               

		 var _viewIncidentHarmModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentHarms/ViewincidentHarmModal',
            modalClass: 'ViewIncidentHarmModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentHarmsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentHarmsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentHarmsTableFilter').val(),
					minHarmIdFilter: $('#MinHarmIdFilterId').val(),
					maxHarmIdFilter: $('#MaxHarmIdFilterId').val(),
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
                                    window.location="/App/IncidentHarms/ViewIncidentHarm/" + data.record.incidentHarm.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentHarms/CreateOrEdit/" + data.record.incidentHarm.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentHarm(data.record.incidentHarm);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentHarm.harmId",
						 name: "harmId"   
					},
					{
						targets: 2,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getIncidentHarms() {
            dataTable.ajax.reload();
        }

        function deleteIncidentHarm(incidentHarm) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentHarmsService.delete({
                            id: incidentHarm.id
                        }).done(function () {
                            getIncidentHarms(true);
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
            _incidentHarmsService
                .getIncidentHarmsToExcel({
				filter : $('#IncidentHarmsTableFilter').val(),
					minHarmIdFilter: $('#MinHarmIdFilterId').val(),
					maxHarmIdFilter: $('#MaxHarmIdFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentHarmModalSaved', function () {
            getIncidentHarms();
        });

		$('#GetIncidentHarmsButton').click(function (e) {
            e.preventDefault();
            getIncidentHarms();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentHarms();
		  }
		});
    });
})();