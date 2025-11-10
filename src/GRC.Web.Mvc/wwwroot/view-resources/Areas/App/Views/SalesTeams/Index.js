ï»¿(function () {
    $(function () {

        var _$salesTeamsTable = $('#SalesTeamsTable');
        var _salesTeamsService = abp.services.app.salesTeams;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesTeams.Create'),
            edit: abp.auth.hasPermission('Pages.SalesTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesTeams.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SalesTeams/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTeams/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesTeamModal'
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

        var dataTable = _$salesTeamsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesTeamsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesTeamsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val(),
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
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.salesTeam.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSalesTeam(data.record.salesTeam);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesTeam.name",
						 name: "name"   
					},
					{
						targets: 3,
						 data: "salesTeam.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "salesTeam.isActive",
						 name: "isActive"  ,
						render: function (isActive) {
							if (isActive) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 5,
						 data: "userName" ,
						 name: "managerFk.name" 
					}
            ]
        });

        function getSalesTeams() {
            dataTable.ajax.reload();
        }

        function deleteSalesTeam(salesTeam) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesTeamsService.delete({
                            id: salesTeam.id
                        }).done(function () {
                            getSalesTeams(true);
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

        $('#CreateNewSalesTeamButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesTeamModalSaved', function () {
            getSalesTeams();
        });

		$('#GetSalesTeamsButton').click(function (e) {
            e.preventDefault();
            getSalesTeams();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesTeams();
		  }
		});
		
		
		
    });
})();
