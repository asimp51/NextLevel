(function () {
    $(function () {

        var _$salesAreasTable = $('#SalesAreasTable');
        var _salesAreasService = abp.services.app.salesAreas;
		var _entityTypeFullName = 'GRC.SalesVisitManager.SalesArea';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesAreas.Create'),
            edit: abp.auth.hasPermission('Pages.SalesAreas.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesAreas.Delete')
        };

         var _createOrEditModal = new app.XLModalManager({
                    viewUrl: abp.appPath + 'App/SalesAreas/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesAreas/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesAreaModal'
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

        var dataTable = _$salesAreasTable.DataTable({
            paging: true,
            bFilter: false,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesAreasService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesAreasTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val()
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
                            _createOrEditModal.open({ id: data.record.salesArea.id });                                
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
                                    entityId: data.record.salesArea.id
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
                                deleteSalesArea(data.record.salesArea);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesArea.name",
						 name: "name"   
					},
					{
						targets: 3,
						 data: "countryName",
						 name: "countryName",
						 defaultContent: ''
					},
					{
						targets: 4,
						 data: "salesArea.isActive",
						 name: "isActive", visible: false,
						render: function (isActive) {
							if (isActive) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					}
            ]
        });

        function getSalesAreas() {
            dataTable.ajax.reload();
        }

        function deleteSalesArea(salesArea) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesAreasService.delete({
                            id: salesArea.id
                        }).done(function () {
                            getSalesAreas(true);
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

        $('#CreateNewSalesAreaButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesAreaModalSaved', function () {
            getSalesAreas();
        });

		$('#GetSalesAreasButton').click(function (e) {
            e.preventDefault();
            getSalesAreas();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesAreas();
		  }
		});
		
		
		
    });
})();
