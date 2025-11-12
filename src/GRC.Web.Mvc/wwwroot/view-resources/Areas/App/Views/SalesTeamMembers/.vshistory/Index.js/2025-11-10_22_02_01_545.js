ï»¿(function () {
    $(function () {

        var _$salesTeamMembersTable = $('#SalesTeamMembersTable');
        var _salesTeamMembersService = abp.services.app.salesTeamMembers;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesTeamMembers.Create'),
            edit: abp.auth.hasPermission('Pages.SalesTeamMembers.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesTeamMembers.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SalesTeamMembers/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTeamMembers/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesTeamMemberModal'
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

        var dataTable = _$salesTeamMembersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesTeamMembersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesTeamMembersTableFilter').val(),
					roleFilter: $('#RoleFilterId').val(),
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
                            _createOrEditModal.open({ id: data.record.salesTeamMember.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSalesTeamMember(data.record.salesTeamMember);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesTeamMember.role",
						 name: "role"   
					},
					{
						targets: 3,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 4,
						 data: "salesTeamName" ,
						 name: "salesTeamFk.name" 
					}
            ]
        });

        function getSalesTeamMembers() {
            dataTable.ajax.reload();
        }

        function deleteSalesTeamMember(salesTeamMember) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesTeamMembersService.delete({
                            id: salesTeamMember.id
                        }).done(function () {
                            getSalesTeamMembers(true);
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

        $('#CreateNewSalesTeamMemberButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesTeamMemberModalSaved', function () {
            getSalesTeamMembers();
        });

		$('#GetSalesTeamMembersButton').click(function (e) {
            e.preventDefault();
            getSalesTeamMembers();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesTeamMembers();
		  }
		});
		
		
		
    });
})();
