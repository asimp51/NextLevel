ï»¿(function () {
    $(function () {

        var _$salesWeeklyPlanItemsTable = $('#SalesWeeklyPlanItemsTable');
        var _salesWeeklyPlanItemsService = abp.services.app.salesWeeklyPlanItems;
		var _entityTypeFullName = 'GRC.SalesVisitManager.SalesWeeklyPlanItem';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesWeeklyPlanItems.Create'),
            edit: abp.auth.hasPermission('Pages.SalesWeeklyPlanItems.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesWeeklyPlanItems.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SalesWeeklyPlanItems/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlanItems/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesWeeklyPlanItemModal'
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

        var dataTable = _$salesWeeklyPlanItemsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesWeeklyPlanItemsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesWeeklyPlanItemsTableFilter').val(),
					minPlannedDateFilter:  getDateFilter($('#MinPlannedDateFilterId')),
					maxPlannedDateFilter:  getMaxDateFilter($('#MaxPlannedDateFilterId')),
					minPlannedTimeFilter:  getDateFilter($('#MinPlannedTimeFilterId')),
					maxPlannedTimeFilter:  getMaxDateFilter($('#MaxPlannedTimeFilterId')),
					minVisitTypeFilter: $('#MinVisitTypeFilterId').val(),
					maxVisitTypeFilter: $('#MaxVisitTypeFilterId').val(),
					isCompletedFilter: $('#IsCompletedFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					salesVisitNotesFilter: $('#SalesVisitNotesFilterId').val(),
					salesWeeklyPlanNotesFilter: $('#SalesWeeklyPlanNotesFilterId').val(),
					salesCompanyNameFilter: $('#SalesCompanyNameFilterId').val()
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
                            _createOrEditModal.open({ id: data.record.salesWeeklyPlanItem.id });                                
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
                                    entityId: data.record.salesWeeklyPlanItem.id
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
                                deleteSalesWeeklyPlanItem(data.record.salesWeeklyPlanItem);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesWeeklyPlanItem.plannedDate",
						 name: "plannedDate" ,
					render: function (plannedDate) {
						if (plannedDate) {
							return moment(plannedDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 3,
						 data: "salesWeeklyPlanItem.plannedTime",
						 name: "plannedTime" ,
					render: function (plannedTime) {
						if (plannedTime) {
							return moment(plannedTime).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "salesWeeklyPlanItem.visitType",
						 name: "visitType"   
					},
					{
						targets: 5,
						 data: "salesWeeklyPlanItem.isCompleted",
						 name: "isCompleted"  ,
						render: function (isCompleted) {
							if (isCompleted) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 6,
						 data: "salesWeeklyPlanItem.notes",
						 name: "notes"   
					},
					{
						targets: 7,
						 data: "salesVisitNotes" ,
						 name: "salesVisitFk.notes" 
					},
					{
						targets: 8,
						 data: "salesWeeklyPlanNotes" ,
						 name: "salesWeeklyPlanFk.notes" 
					},
					{
						targets: 9,
						 data: "salesCompanyName" ,
						 name: "salesCompanyFk.name" 
					}
            ]
        });

        function getSalesWeeklyPlanItems() {
            dataTable.ajax.reload();
        }

        function deleteSalesWeeklyPlanItem(salesWeeklyPlanItem) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesWeeklyPlanItemsService.delete({
                            id: salesWeeklyPlanItem.id
                        }).done(function () {
                            getSalesWeeklyPlanItems(true);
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

        $('#CreateNewSalesWeeklyPlanItemButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesWeeklyPlanItemModalSaved', function () {
            getSalesWeeklyPlanItems();
        });

		$('#GetSalesWeeklyPlanItemsButton').click(function (e) {
            e.preventDefault();
            getSalesWeeklyPlanItems();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesWeeklyPlanItems();
		  }
		});
		
		
		
    });
})();
