ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyContactListsTable = $('#TblHSEEmergencyContactListsTable');
        var _tblHSEEmergencyContactListsService = abp.services.app.tblHSEEmergencyContactLists;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyContactLists.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyContactLists.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyContactLists.Delete')
        };

               

		 var _viewTblHSEEmergencyContactListModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyContactLists/ViewtblHSEEmergencyContactListModal',
            modalClass: 'ViewTblHSEEmergencyContactListModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyContactListsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyContactListsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyContactListsTableFilter').val(),
					emergencyContactListNameFilter: $('#EmergencyContactListNameFilterId').val(),
					contactNumberFilter: $('#ContactNumberFilterId').val(),
					tblHSEEmergencyTypeEmergencyTypeNameFilter: $('#TblHSEEmergencyTypeEmergencyTypeNameFilterId').val(),
					tblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter: $('#TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyContactLists/ViewTblHSEEmergencyContactList/" + data.record.tblHSEEmergencyContactList.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyContactLists/CreateOrEdit/" + data.record.tblHSEEmergencyContactList.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyContactList(data.record.tblHSEEmergencyContactList);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyContactList.emergencyContactListName",
						 name: "emergencyContactListName"   
					},
					{
						targets: 2,
						 data: "tblHSEEmergencyContactList.contactNumber",
						 name: "contactNumber"   
					},
					{
						targets: 3,
						 data: "tblHSEEmergencyTypeEmergencyTypeName" ,
						 name: "emergencyTypeFk.emergencyTypeName" 
					},
					{
						targets: 4,
						 data: "tblHSEEmergencyContactCategoryEmergencyContactCategoryName" ,
						 name: "emergencyContactCategoryFk.emergencyContactCategoryName" 
					}
            ]
        });

        function getTblHSEEmergencyContactLists() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyContactList(tblHSEEmergencyContactList) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyContactListsService.delete({
                            id: tblHSEEmergencyContactList.id
                        }).done(function () {
                            getTblHSEEmergencyContactLists(true);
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
            _tblHSEEmergencyContactListsService
                .getTblHSEEmergencyContactListsToExcel({
				filter : $('#TblHSEEmergencyContactListsTableFilter').val(),
					emergencyContactListNameFilter: $('#EmergencyContactListNameFilterId').val(),
					contactNumberFilter: $('#ContactNumberFilterId').val(),
					tblHSEEmergencyTypeEmergencyTypeNameFilter: $('#TblHSEEmergencyTypeEmergencyTypeNameFilterId').val(),
					tblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter: $('#TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyContactListModalSaved', function () {
            getTblHSEEmergencyContactLists();
        });

		$('#GetTblHSEEmergencyContactListsButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyContactLists();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyContactLists();
		  }
		});
    });
})();