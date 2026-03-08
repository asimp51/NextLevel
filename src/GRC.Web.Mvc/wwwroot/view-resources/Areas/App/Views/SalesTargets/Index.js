(function () {
    $(function () {

        var _$salesTargetsTable = $('#SalesTargetsTable');
        var _salesTargetsService = abp.services.app.salesTargets;
		var _entityTypeFullName = 'GRC.SalesVisitManager.SalesTarget';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesTargets.Create'),
            edit: abp.auth.hasPermission('Pages.SalesTargets.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesTargets.Delete')
        };

         var _createOrEditModal = new app.XLModalManager({
                    viewUrl: abp.appPath + 'App/SalesTargets/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTargets/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesTargetModal'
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

        var dataTable = _$salesTargetsTable.DataTable({
            paging: true,
            bFilter: false,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesTargetsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesTargetsTableFilter').val(),
					minToFilter:  getDateFilter($('#MinToFilterId')),
					maxToFilter:  getMaxDateFilter($('#MaxToFilterId')),
					minFromFilter:  getDateFilter($('#MinFromFilterId')),
					maxFromFilter:  getMaxDateFilter($('#MaxFromFilterId')),
					minPeriodFilter:  getDateFilter($('#MinPeriodFilterId')),
					maxPeriodFilter:  getMaxDateFilter($('#MaxPeriodFilterId')),
					minTargetTypeFilter: $('#MinTargetTypeFilterId').val(),
					maxTargetTypeFilter: $('#MaxTargetTypeFilterId').val(),
					minVisitTargetFilter: $('#MinVisitTargetFilterId').val(),
					maxVisitTargetFilter: $('#MaxVisitTargetFilterId').val(),
					minLeadTargetFilter: $('#MinLeadTargetFilterId').val(),
					maxLeadTargetFilter: $('#MaxLeadTargetFilterId').val(),
					minRevenueTargetFilter: $('#MinRevenueTargetFilterId').val(),
					maxRevenueTargetFilter: $('#MaxRevenueTargetFilterId').val(),
					minVisitAchievedFilter: $('#MinVisitAchievedFilterId').val(),
					maxVisitAchievedFilter: $('#MaxVisitAchievedFilterId').val(),
					minLeadAchievedFilter: $('#MinLeadAchievedFilterId').val(),
					maxLeadAchievedFilter: $('#MaxLeadAchievedFilterId').val(),
					minRevenueAchievedFilter: $('#MinRevenueAchievedFilterId').val(),
					maxRevenueAchievedFilter: $('#MaxRevenueAchievedFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					salesTeamNameFilter: $('#SalesTeamNameFilterId').val()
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
                            _createOrEditModal.open({ id: data.record.salesTarget.id });                                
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
                                    entityId: data.record.salesTarget.id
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
                                deleteSalesTarget(data.record.salesTarget);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesTarget.to",
						 name: "to" ,
					render: function (to) {
						if (to) {
							return moment(to).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 3,
						 data: "salesTarget.from",
						 name: "from" ,
					render: function (from) {
						if (from) {
							return moment(from).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "salesTarget.period",
						 name: "period" ,
					render: function (period) {
						if (period) {
							return moment(period).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "salesTarget.targetType",
						 name: "targetType"   
					},
					{
						targets: 6,
						 data: "salesTarget.visitTarget",
						 name: "visitTarget"   
					},
					{
						targets: 7,
						 data: "salesTarget.leadTarget",
						 name: "leadTarget"   
					},
					{
						targets: 8,
						 data: "salesTarget.revenueTarget",
						 name: "revenueTarget"   
					},
					{
						targets: 9,
						 data: "salesTarget.visitAchieved",
						 name: "visitAchieved"   
					},
					{
						targets: 10,
						 data: "salesTarget.leadAchieved",
						 name: "leadAchieved"   
					},
					{
						targets: 11,
						 data: "salesTarget.revenueAchieved",
						 name: "revenueAchieved"   
					},
					{
						targets: 12,
						 data: "salesTarget.status",
						 name: "status"   
					},
					{
						targets: 13,
						 data: "salesTarget.notes",
						 name: "notes"   
					},
					{
						targets: 14,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 15,
						 data: "salesTeamName" ,
						 name: "salesTeamFk.name" 
					}
            ]
        });

        function getSalesTargets() {
            dataTable.ajax.reload();
        }

        function deleteSalesTarget(salesTarget) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesTargetsService.delete({
                            id: salesTarget.id
                        }).done(function () {
                            getSalesTargets(true);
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

        $('#CreateNewSalesTargetButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesTargetModalSaved', function () {
            getSalesTargets();
        });

		$('#GetSalesTargetsButton').click(function (e) {
            e.preventDefault();
            getSalesTargets();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesTargets();
		  }
		});
		
		
		
    });
})();
