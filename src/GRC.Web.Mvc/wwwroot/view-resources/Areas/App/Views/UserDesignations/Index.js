ï»¿(function () {
    $(function () {

        var _$userDesignationsTable = $('#UserDesignationsTable');
        var _userDesignationsService = abp.services.app.userDesignations;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.UserDesignations.Create'),
            edit: abp.auth.hasPermission('Pages.UserDesignations.Edit'),
            'delete': abp.auth.hasPermission('Pages.UserDesignations.Delete')
        };

               

		 var _viewUserDesignationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/UserDesignations/ViewuserDesignationModal',
            modalClass: 'ViewUserDesignationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$userDesignationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _userDesignationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#UserDesignationsTableFilter').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                    window.location="/App/UserDesignations/ViewUserDesignation/" + data.record.userDesignation.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/UserDesignations/CreateOrEdit/" + data.record.userDesignation.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteUserDesignation(data.record.userDesignation);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "ltDesignationDesignationTitle" ,
						 name: "designationFk.designationTitle" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getUserDesignations() {
            dataTable.ajax.reload();
        }

        function deleteUserDesignation(userDesignation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _userDesignationsService.delete({
                            id: userDesignation.id
                        }).done(function () {
                            getUserDesignations(true);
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

                

		$('#ExportToExcelButton').click(function () {
            _userDesignationsService
                .getUserDesignationsToExcel({
				filter : $('#UserDesignationsTableFilter').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditUserDesignationModalSaved', function () {
            getUserDesignations();
        });

		$('#GetUserDesignationsButton').click(function (e) {
            e.preventDefault();
            getUserDesignations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getUserDesignations();
		  }
		});
    });
})();