ï»¿(function () {
    $(function () {

        var _$incidentClassificationsTable = $('#IncidentClassificationsTable');
        var _incidentClassificationsService = abp.services.app.incidentClassifications;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentClassifications.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentClassifications.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentClassifications.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentClassifications/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentClassifications/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentClassificationModal'
        });       

		 var _viewIncidentClassificationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentClassifications/ViewincidentClassificationModal',
            modalClass: 'ViewIncidentClassificationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentClassificationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentClassificationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentClassificationsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewIncidentClassificationModal.open({ id: data.record.incidentClassification.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentClassification.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentClassification(data.record.incidentClassification);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentClassification.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "incidentClassification.description",
						 name: "description"   
					}
            ]
        });

        function getIncidentClassifications() {
            dataTable.ajax.reload();
        }

        function deleteIncidentClassification(incidentClassification) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentClassificationsService.delete({
                            id: incidentClassification.id
                        }).done(function () {
                            getIncidentClassifications(true);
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

        $('#CreateNewIncidentClassificationButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentClassificationsService
                .getIncidentClassificationsToExcel({
				filter : $('#IncidentClassificationsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentClassificationModalSaved', function () {
            getIncidentClassifications();
        });

		$('#GetIncidentClassificationsButton').click(function (e) {
            e.preventDefault();
            getIncidentClassifications();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentClassifications();
		  }
		});
    });
})();