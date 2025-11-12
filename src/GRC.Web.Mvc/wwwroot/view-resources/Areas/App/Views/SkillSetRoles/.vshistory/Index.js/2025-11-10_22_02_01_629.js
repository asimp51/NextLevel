ï»¿(function () {
    $(function () {

        var _$skillSetRolesTable = $('#SkillSetRolesTable');
        var _skillSetRolesService = abp.services.app.skillSetRoles;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillSetRoles.Create'),
            edit: abp.auth.hasPermission('Pages.SkillSetRoles.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillSetRoles.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SkillSetRoles/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetRoles/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSkillSetRoleModal'
                });
                   

		 var _viewSkillSetRoleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetRoles/ViewskillSetRoleModal',
            modalClass: 'ViewSkillSetRoleModal'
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

        var dataTable = _$skillSetRolesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _skillSetRolesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SkillSetRolesTableFilter').val(),
					skillSetTitleFilter: $('#SkillSetTitleFilterId').val(),
					roleNameFilter: $('#RoleNameFilterId').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val(),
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
                                    _viewSkillSetRoleModal.open({ id: data.record.skillSetRole.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.skillSetRole.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSkillSetRole(data.record.skillSetRole);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "skillSetTitle" ,
						 name: "skillSetFk.title" 
					},
					{
						targets: 3,
						 data: "roleName" ,
						 name: "roleFk.name" 
					},
					{
						targets: 4,
						 data: "ltDesignationDesignationTitle" ,
						 name: "ltDesignationFk.designationTitle" 
					},
					{
						targets: 5,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getSkillSetRoles() {
            dataTable.ajax.reload();
        }

        function deleteSkillSetRole(skillSetRole) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillSetRolesService.delete({
                            id: skillSetRole.id
                        }).done(function () {
                            getSkillSetRoles(true);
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

        $('#CreateNewSkillSetRoleButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _skillSetRolesService
                .getSkillSetRolesToExcel({
				filter : $('#SkillSetRolesTableFilter').val(),
					skillSetTitleFilter: $('#SkillSetTitleFilterId').val(),
					roleNameFilter: $('#RoleNameFilterId').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillSetRoleModalSaved', function () {
            getSkillSetRoles();
        });

		$('#GetSkillSetRolesButton').click(function (e) {
            e.preventDefault();
            getSkillSetRoles();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSkillSetRoles();
		  }
		});
		
		
		
    });
})();
