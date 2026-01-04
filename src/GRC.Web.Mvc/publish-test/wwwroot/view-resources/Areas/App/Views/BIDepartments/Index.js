(function () {
    $(function () {

        var _$biDepartmentsTable = $('#BIDepartmentsTable');
        var _biDepartmentsService = abp.services.app.biDepartments;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BIDepartments.Create'),
            edit: abp.auth.hasPermission('Pages.BIDepartments.Edit'),
            'delete': abp.auth.hasPermission('Pages.BIDepartments.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/BIDepartments/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditBIDepartmentModal'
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

        var dataTable = _$biDepartmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _biDepartmentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BIDepartmentsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					locationFilter: $('#LocationFilterId').val(),
					minStaffCountFilter: $('#MinStaffCountFilterId').val(),
					maxStaffCountFilter: $('#MaxStaffCountFilterId').val(),
					businessImpactTitleFilter: $('#BusinessImpactTitleFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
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
                            _createOrEditModal.open({ id: data.record.biDepartment.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteBIDepartment(data.record.biDepartment);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "biDepartment.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "biDepartment.location",
						 name: "location"   
					},
					{
						targets: 4,
						 data: "biDepartment.staffCount",
						 name: "staffCount"   
					},
					{
						targets: 5,
						 data: "businessImpactTitle" ,
						 name: "businessImpactFk.title" 
					},
					{
						targets: 6,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					},
					{
						targets: 7,
						 data: "userName" ,
						 name: "primaryUserFk.name" 
					},
					{
						targets: 8,
						 data: "userName2" ,
						 name: "secondaryUserFk.name" 
					}
            ]
        });

        function getBIDepartments() {
            dataTable.ajax.reload();
        }

        function deleteBIDepartment(biDepartment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _biDepartmentsService.delete({
                            id: biDepartment.id
                        }).done(function () {
                            getBIDepartments(true);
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

        $('#CreateNewBIDepartmentButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditBIDepartmentModalSaved', function () {
            getBIDepartments();
        });

		$('#GetBIDepartmentsButton').click(function (e) {
            e.preventDefault();
            getBIDepartments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBIDepartments();
		  }
		});
		
		
		
    });
})();
