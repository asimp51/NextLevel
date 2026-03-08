(function () {
    $(function () {

        var _$salesRemindersTable = $('#SalesRemindersTable');
        var _salesRemindersService = abp.services.app.salesReminders;
		var _entityTypeFullName = 'GRC.SalesVisitManager.SalesReminder';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesReminders.Create'),
            edit: abp.auth.hasPermission('Pages.SalesReminders.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesReminders.Delete')
        };

         var _createOrEditModal = new app.XLModalManager({
                    viewUrl: abp.appPath + 'App/SalesReminders/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesReminders/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesReminderModal'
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

        var dataTable = _$salesRemindersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesRemindersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesRemindersTableFilter').val(),
					minReminderTypeFilter: $('#MinReminderTypeFilterId').val(),
					maxReminderTypeFilter: $('#MaxReminderTypeFilterId').val(),
					minReminderDateFilter:  getDateFilter($('#MinReminderDateFilterId')),
					maxReminderDateFilter:  getMaxDateFilter($('#MaxReminderDateFilterId')),
					messageFilter: $('#MessageFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					minPriorityFilter: $('#MinPriorityFilterId').val(),
					maxPriorityFilter: $('#MaxPriorityFilterId').val(),
					minIsSingleFilter: $('#MinIsSingleFilterId').val(),
					maxIsSingleFilter: $('#MaxIsSingleFilterId').val(),
					emailFilter: $('#EmailFilterId').val(),
					minRecurrenceTypeFilter: $('#MinRecurrenceTypeFilterId').val(),
					maxRecurrenceTypeFilter: $('#MaxRecurrenceTypeFilterId').val(),
					minRecurrenceEndDateFilter:  getDateFilter($('#MinRecurrenceEndDateFilterId')),
					maxRecurrenceEndDateFilter:  getMaxDateFilter($('#MaxRecurrenceEndDateFilterId')),
					minSnoozedUntilFilter:  getDateFilter($('#MinSnoozedUntilFilterId')),
					maxSnoozedUntilFilter:  getMaxDateFilter($('#MaxSnoozedUntilFilterId')),
					minCompletedDateFilter:  getDateFilter($('#MinCompletedDateFilterId')),
					maxCompletedDateFilter:  getMaxDateFilter($('#MaxCompletedDateFilterId')),
					salesVisitNotesFilter: $('#SalesVisitNotesFilterId').val(),
					salesCompanyNameFilter: $('#SalesCompanyNameFilterId').val(),
					salesWeeklyPlanPlanNameFilter: $('#SalesWeeklyPlanPlanNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					salesTeamNameFilter: $('#SalesTeamNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val()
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
                            _createOrEditModal.open({ id: data.record.salesReminder.id });                                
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
                                    entityId: data.record.salesReminder.id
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
                                deleteSalesReminder(data.record.salesReminder);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesReminder.reminderType",
						 name: "reminderType"   
					},
					{
						targets: 3,
						 data: "salesReminder.reminderDate",
						 name: "reminderDate" ,
					render: function (reminderDate) {
						if (reminderDate) {
							return moment(reminderDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "salesReminder.message",
						 name: "message"   
					},
					{
						targets: 5,
						 data: "salesReminder.status",
						 name: "status"   
					},
					{
						targets: 6,
						 data: "salesReminder.priority",
						 name: "priority"   
					},
					{
						targets: 7,
						 data: "salesReminder.isSingle",
						 name: "isSingle"   
					},
					{
						targets: 8,
						 data: "salesReminder.email",
						 name: "email"   
					},
					{
						targets: 9,
						 data: "salesReminder.recurrenceType",
						 name: "recurrenceType"   
					},
					{
						targets: 10,
						 data: "salesReminder.recurrenceEndDate",
						 name: "recurrenceEndDate" ,
					render: function (recurrenceEndDate) {
						if (recurrenceEndDate) {
							return moment(recurrenceEndDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 11,
						 data: "salesReminder.snoozedUntil",
						 name: "snoozedUntil" ,
					render: function (snoozedUntil) {
						if (snoozedUntil) {
							return moment(snoozedUntil).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 12,
						 data: "salesReminder.completedDate",
						 name: "completedDate" ,
					render: function (completedDate) {
						if (completedDate) {
							return moment(completedDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 13,
						 data: "salesVisitNotes" ,
						 name: "salesVisitFk.notes" 
					},
					{
						targets: 14,
						 data: "salesCompanyName" ,
						 name: "salesCompanyFk.name" 
					},
					{
						targets: 15,
						 data: "salesWeeklyPlanPlanName" ,
						 name: "salesWeeklyPlanFk.planName" 
					},
					{
						targets: 16,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 17,
						 data: "salesTeamName" ,
						 name: "salesTeamFk.name" 
					},
					{
						targets: 18,
						 data: "userName2" ,
						 name: "completedByUserFk.name" 
					}
            ]
        });

        function getSalesReminders() {
            dataTable.ajax.reload();
        }

        function deleteSalesReminder(salesReminder) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesRemindersService.delete({
                            id: salesReminder.id
                        }).done(function () {
                            getSalesReminders(true);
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

        $('#CreateNewSalesReminderButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesReminderModalSaved', function () {
            getSalesReminders();
        });

		$('#GetSalesRemindersButton').click(function (e) {
            e.preventDefault();
            getSalesReminders();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesReminders();
		  }
		});
		
		
		
    });
})();
