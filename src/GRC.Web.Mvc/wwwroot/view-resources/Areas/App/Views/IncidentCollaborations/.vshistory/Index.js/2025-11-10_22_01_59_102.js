ï»¿(function () {
    $(function () {

        var _$incidentCollaborationsTable = $('#IncidentCollaborationsTable');
        var _incidentCollaborationsService = abp.services.app.incidentCollaborations;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentCollaborations.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentCollaborations.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentCollaborations.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCollaborations/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentCollaborations/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentCollaborationModal'
        });       

		 var _viewIncidentCollaborationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCollaborations/ViewincidentCollaborationModal',
            modalClass: 'ViewIncidentCollaborationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentCollaborationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentCollaborationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentCollaborationsTableFilter').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val(),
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
                                    _viewIncidentCollaborationModal.open({ id: data.record.incidentCollaboration.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentCollaboration.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentCollaboration(data.record.incidentCollaboration);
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
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getIncidentCollaborations() {
            dataTable.ajax.reload();
        }

        function deleteIncidentCollaboration(incidentCollaboration) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentCollaborationsService.delete({
                            id: incidentCollaboration.id
                        }).done(function () {
                            getIncidentCollaborations(true);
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

        $('#CreateNewIncidentCollaborationButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentCollaborationsService
                .getIncidentCollaborationsToExcel({
				filter : $('#IncidentCollaborationsTableFilter').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentCollaborationModalSaved', function () {
            getIncidentCollaborations();
        });

		$('#GetIncidentCollaborationsButton').click(function (e) {
            e.preventDefault();
            getIncidentCollaborations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentCollaborations();
		  }
		});
    });
})();