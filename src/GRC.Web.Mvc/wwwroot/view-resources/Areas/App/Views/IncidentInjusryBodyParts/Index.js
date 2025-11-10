ï»¿(function () {
    $(function () {

        var _$incidentInjusryBodyPartsTable = $('#IncidentInjusryBodyPartsTable');
        var _incidentInjusryBodyPartsService = abp.services.app.incidentInjusryBodyParts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentInjusryBodyParts.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentInjusryBodyParts.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentInjusryBodyParts.Delete')
        };

               

		 var _viewIncidentInjusryBodyPartModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjusryBodyParts/ViewincidentInjusryBodyPartModal',
            modalClass: 'ViewIncidentInjusryBodyPartModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentInjusryBodyPartsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentInjusryBodyPartsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentInjusryBodyPartsTableFilter').val(),
					incidentInjuryDescriptionFilter: $('#IncidentInjuryDescriptionFilterId').val(),
					bodyPartBodyNameFilter: $('#BodyPartBodyNameFilterId').val()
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
                                    window.location="/App/IncidentInjusryBodyParts/ViewIncidentInjusryBodyPart/" + data.record.incidentInjusryBodyPart.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentInjusryBodyParts/CreateOrEdit/" + data.record.incidentInjusryBodyPart.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentInjusryBodyPart(data.record.incidentInjusryBodyPart);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentInjuryDescription" ,
						 name: "incidentInjuryFk.description" 
					},
					{
						targets: 2,
						 data: "bodyPartBodyName" ,
						 name: "bodyPartFk.bodyName" 
					}
            ]
        });

        function getIncidentInjusryBodyParts() {
            dataTable.ajax.reload();
        }

        function deleteIncidentInjusryBodyPart(incidentInjusryBodyPart) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentInjusryBodyPartsService.delete({
                            id: incidentInjusryBodyPart.id
                        }).done(function () {
                            getIncidentInjusryBodyParts(true);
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
            _incidentInjusryBodyPartsService
                .getIncidentInjusryBodyPartsToExcel({
				filter : $('#IncidentInjusryBodyPartsTableFilter').val(),
					incidentInjuryDescriptionFilter: $('#IncidentInjuryDescriptionFilterId').val(),
					bodyPartBodyNameFilter: $('#BodyPartBodyNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentInjusryBodyPartModalSaved', function () {
            getIncidentInjusryBodyParts();
        });

		$('#GetIncidentInjusryBodyPartsButton').click(function (e) {
            e.preventDefault();
            getIncidentInjusryBodyParts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentInjusryBodyParts();
		  }
		});
    });
})();