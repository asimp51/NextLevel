(function () {
    $(function () {

        var _$incidentTreatmentsTable = $('#IncidentTreatmentsTable');
        var _incidentTreatmentsService = abp.services.app.incidentTreatments;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentTreatments.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentTreatments.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentTreatments.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentTreatments/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentTreatments/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentTreatmentModal'
        });       

		 var _viewIncidentTreatmentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentTreatments/ViewincidentTreatmentModal',
            modalClass: 'ViewIncidentTreatmentModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentTreatmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentTreatmentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentTreatmentsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					fontIconFilter: $('#FontIconFilterId').val()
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
                                    _viewIncidentTreatmentModal.open({ id: data.record.incidentTreatment.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentTreatment.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentTreatment(data.record.incidentTreatment);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentTreatment.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "incidentTreatment.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "incidentTreatment.fontIcon",
						 name: "fontIcon"   
					}
            ]
        });

        function getIncidentTreatments() {
            dataTable.ajax.reload();
        }

        function deleteIncidentTreatment(incidentTreatment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentTreatmentsService.delete({
                            id: incidentTreatment.id
                        }).done(function () {
                            getIncidentTreatments(true);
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

        $('#CreateNewIncidentTreatmentButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentTreatmentsService
                .getIncidentTreatmentsToExcel({
				filter : $('#IncidentTreatmentsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					fontIconFilter: $('#FontIconFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentTreatmentModalSaved', function () {
            getIncidentTreatments();
        });

		$('#GetIncidentTreatmentsButton').click(function (e) {
            e.preventDefault();
            getIncidentTreatments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentTreatments();
		  }
		});
    });
})();