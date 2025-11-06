(function () {
    $(function () {

        var _$applicationRemindersTable = $('#ApplicationRemindersTable');
        var _applicationRemindersService = abp.services.app.applicationReminders;
		var _entityTypeFullName = 'GRC.Common.ApplicationReminder';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ApplicationReminders.Create'),
            edit: abp.auth.hasPermission('Pages.ApplicationReminders.Edit'),
            'delete': abp.auth.hasPermission('Pages.ApplicationReminders.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationReminders/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ApplicationReminders/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditApplicationReminderModal'
        });       

		 var _viewApplicationReminderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationReminders/ViewapplicationReminderModal',
            modalClass: 'ViewApplicationReminderModal'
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

        var dataTable = _$applicationRemindersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _applicationRemindersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ApplicationRemindersTableFilter').val(),
					minReminderDateFilter:  getDateFilter($('#MinReminderDateFilterId')),
					maxReminderDateFilter:  getDateFilter($('#MaxReminderDateFilterId')),
					messageFilter: $('#MessageFilterId').val(),
					minIsSingleFilter: $('#MinIsSingleFilterId').val(),
					maxIsSingleFilter: $('#MaxIsSingleFilterId').val(),
					minRecordIdFilter: $('#MinRecordIdFilterId').val(),
					maxRecordIdFilter: $('#MaxRecordIdFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					emailFilter: $('#EmailFilterId').val(),
					tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val()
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
                                    _viewApplicationReminderModal.open({ id: data.record.applicationReminder.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.applicationReminder.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.applicationReminder.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteApplicationReminder(data.record.applicationReminder);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "applicationReminder.reminderDate",
						 name: "reminderDate" ,
					render: function (reminderDate) {
						if (reminderDate) {
							return moment(reminderDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 2,
						 data: "applicationReminder.message",
						 name: "message"   
					},
					{
						targets: 3,
						 data: "applicationReminder.isSingle",
						 name: "isSingle"   
					},
					{
						targets: 4,
						 data: "applicationReminder.recordId",
						 name: "recordId"   
					},
					{
						targets: 5,
						 data: "applicationReminder.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 6,
						 data: "applicationReminder.email",
						 name: "email"   
					},
					{
						targets: 7,
						 data: "tblTeamTeamName" ,
						 name: "tblTeamFk.teamName" 
					}
            ]
        });

        function getApplicationReminders() {
            dataTable.ajax.reload();
        }

        function deleteApplicationReminder(applicationReminder) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _applicationRemindersService.delete({
                            id: applicationReminder.id
                        }).done(function () {
                            getApplicationReminders(true);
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

        $('#CreateNewApplicationReminderButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _applicationRemindersService
                .getApplicationRemindersToExcel({
				filter : $('#ApplicationRemindersTableFilter').val(),
					minReminderDateFilter:  getDateFilter($('#MinReminderDateFilterId')),
					maxReminderDateFilter:  getDateFilter($('#MaxReminderDateFilterId')),
					messageFilter: $('#MessageFilterId').val(),
					minIsSingleFilter: $('#MinIsSingleFilterId').val(),
					maxIsSingleFilter: $('#MaxIsSingleFilterId').val(),
					minRecordIdFilter: $('#MinRecordIdFilterId').val(),
					maxRecordIdFilter: $('#MaxRecordIdFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					emailFilter: $('#EmailFilterId').val(),
					tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditApplicationReminderModalSaved', function () {
            getApplicationReminders();
        });

		$('#GetApplicationRemindersButton').click(function (e) {
            e.preventDefault();
            getApplicationReminders();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getApplicationReminders();
		  }
		});
    });
})();