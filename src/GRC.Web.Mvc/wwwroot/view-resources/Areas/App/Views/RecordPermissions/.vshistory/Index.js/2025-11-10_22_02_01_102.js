ï»¿(function () {
    $(function () {

        var _$recordPermissionsTable = $('#RecordPermissionsTable');
        var _recordPermissionsService = abp.services.app.recordPermissions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.RecordPermissions.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.RecordPermissions.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.RecordPermissions.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/RecordPermissions/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RecordPermissions/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditRecordPermissionModal'
                });
                   

		 var _viewRecordPermissionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RecordPermissions/ViewrecordPermissionModal',
            modalClass: 'ViewRecordPermissionModal'
        });

		
		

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

        var dataTable = _$recordPermissionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _recordPermissionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RecordPermissionsTableFilter').val(),
					minRecordIdFilter: $('#MinRecordIdFilterId').val(),
					maxRecordIdFilter: $('#MaxRecordIdFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					viewFilter: $('#ViewFilterId').val(),
					editFilter: $('#EditFilterId').val(),
					createFilter: $('#CreateFilterId').val(),
					deleteFilter: $('#DeleteFilterId').val(),
					notifiedUsersFilter: $('#NotifiedUsersFilterId').val(),
					filledFilter: $('#FilledFilterId').val(),
					editedFilter: $('#EditedFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewRecordPermissionModal.open({ id: data.record.recordPermission.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.recordPermission.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRecordPermission(data.record.recordPermission);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "recordPermission.recordId",
						 name: "recordId"   
					},
					{
						targets: 3,
						 data: "recordPermission.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 4,
						 data: "recordPermission.view",
						 name: "view"  ,
						render: function (view) {
							if (view) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 5,
						 data: "recordPermission.edit",
						 name: "edit"  ,
						render: function (edit) {
							if (edit) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 6,
						 data: "recordPermission.create",
						 name: "create"  ,
						render: function (create) {
							if (create) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 7,
						 data: "recordPermission.delete",
						 name: "delete"  ,
						render: function (delete) {
							if (delete) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 8,
						 data: "recordPermission.notifiedUsers",
						 name: "notifiedUsers"   
					},
					{
						targets: 9,
						 data: "recordPermission.filled",
						 name: "filled"  ,
						render: function (filled) {
							if (filled) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 10,
						 data: "recordPermission.edited",
						 name: "edited"  ,
						render: function (edited) {
							if (edited) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 11,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getRecordPermissions() {
            dataTable.ajax.reload();
        }

        function deleteRecordPermission(recordPermission) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _recordPermissionsService.delete({
                            id: recordPermission.id
                        }).done(function () {
                            getRecordPermissions(true);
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

        $('#CreateNewRecordPermissionButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _recordPermissionsService
                .getRecordPermissionsToExcel({
				filter : $('#RecordPermissionsTableFilter').val(),
					minRecordIdFilter: $('#MinRecordIdFilterId').val(),
					maxRecordIdFilter: $('#MaxRecordIdFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					viewFilter: $('#ViewFilterId').val(),
					editFilter: $('#EditFilterId').val(),
					createFilter: $('#CreateFilterId').val(),
					deleteFilter: $('#DeleteFilterId').val(),
					notifiedUsersFilter: $('#NotifiedUsersFilterId').val(),
					filledFilter: $('#FilledFilterId').val(),
					editedFilter: $('#EditedFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRecordPermissionModalSaved', function () {
            getRecordPermissions();
        });

		$('#GetRecordPermissionsButton').click(function (e) {
            e.preventDefault();
            getRecordPermissions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRecordPermissions();
		  }
		});
		
		
		
    });
})();
