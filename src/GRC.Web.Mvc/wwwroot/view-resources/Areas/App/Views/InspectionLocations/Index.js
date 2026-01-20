(function () {
    $(function () {

        var _$inspectionLocationsTable = $('#InspectionLocationsTable');
        var _inspectionLocationsService = abp.services.app.inspectionLocations;
		var _entityTypeFullName = 'GRC.Inspection.InspectionLocation';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InspectionLocations.Create'),
            edit: abp.auth.hasPermission('Pages.InspectionLocations.Edit'),
            'delete': abp.auth.hasPermission('Pages.InspectionLocations.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/InspectionLocations/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InspectionLocations/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditInspectionLocationModal'
                });
                   


		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$inspectionLocationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _inspectionLocationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InspectionLocationsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.inspectionLocation.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            iconStyle: 'fas fa-history mr-2',
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.inspectionLocation.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInspectionLocation(data.record.inspectionLocation);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "inspectionLocation.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "inspectionLocation.description",
						 name: "description"   
					}
            ]
        });

        function getInspectionLocations() {
            dataTable.ajax.reload();
        }

        function deleteInspectionLocation(inspectionLocation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _inspectionLocationsService.delete({
                            id: inspectionLocation.id
                        }).done(function () {
                            getInspectionLocations(true);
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

        $('#CreateNewInspectionLocationButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditInspectionLocationModalSaved', function () {
            getInspectionLocations();
        });

		$('#GetInspectionLocationsButton').click(function (e) {
            e.preventDefault();
            getInspectionLocations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInspectionLocations();
		  }
		});
		
		
		
    });
})();
