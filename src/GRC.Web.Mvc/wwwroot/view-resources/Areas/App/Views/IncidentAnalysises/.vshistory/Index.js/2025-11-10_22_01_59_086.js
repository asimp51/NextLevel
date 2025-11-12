ï»¿(function () {
    $(function () {

        var _$incidentAnalysisesTable = $('#IncidentAnalysisesTable');
        var _incidentAnalysisesService = abp.services.app.incidentAnalysises;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentAnalysises.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentAnalysises.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentAnalysises.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAnalysises/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentAnalysises/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentAnalysisModal'
        });       

		 var _viewIncidentAnalysisModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentAnalysises/ViewincidentAnalysisModal',
            modalClass: 'ViewIncidentAnalysisModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentAnalysisesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentAnalysisesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentAnalysisesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					fontIconFilter: $('#FontIconFilterId').val(),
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
                                    _viewIncidentAnalysisModal.open({ id: data.record.incidentAnalysis.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentAnalysis.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentAnalysis(data.record.incidentAnalysis);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentAnalysis.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "incidentAnalysis.fontIcon",
						 name: "fontIcon"   
					},
					{
						targets: 3,
						 data: "incidentAnalysis.description",
						 name: "description"   
					}
            ]
        });

        function getIncidentAnalysises() {
            dataTable.ajax.reload();
        }

        function deleteIncidentAnalysis(incidentAnalysis) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentAnalysisesService.delete({
                            id: incidentAnalysis.id
                        }).done(function () {
                            getIncidentAnalysises(true);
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

        $('#CreateNewIncidentAnalysisButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentAnalysisesService
                .getIncidentAnalysisesToExcel({
				filter : $('#IncidentAnalysisesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					fontIconFilter: $('#FontIconFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentAnalysisModalSaved', function () {
            getIncidentAnalysises();
        });

		$('#GetIncidentAnalysisesButton').click(function (e) {
            e.preventDefault();
            getIncidentAnalysises();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentAnalysises();
		  }
		});
    });
})();