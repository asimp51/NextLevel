ï»¿(function () {
    $(function () {

        var _$tblTeamMembersTable = $('#TblTeamMembersTable');
        var _tblTeamMembersService = abp.services.app.tblTeamMembers;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblTeamMembers.Create'),
            edit: abp.auth.hasPermission('Pages.TblTeamMembers.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblTeamMembers.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeamMembers/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeamMembers/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamMemberModal'
        });       

		 var _viewTblTeamMemberModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeamMembers/ViewtblTeamMemberModal',
            modalClass: 'ViewTblTeamMemberModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblTeamMembersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblTeamMembersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblTeamMembersTableFilter').val(),
					minUserIdFilter: $('#MinUserIdFilterId').val(),
					maxUserIdFilter: $('#MaxUserIdFilterId').val(),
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
                                    _viewTblTeamMemberModal.open({ id: data.record.tblTeamMember.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.tblTeamMember.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblTeamMember(data.record.tblTeamMember);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblTeamMember.userId",
						 name: "userId"   
					},
					{
						targets: 2,
						 data: "tblTeamTeamName" ,
						 name: "tblTeamFk.teamName" 
					}
            ]
        });

        function getTblTeamMembers() {
            dataTable.ajax.reload();
        }

        function deleteTblTeamMember(tblTeamMember) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblTeamMembersService.delete({
                            id: tblTeamMember.id
                        }).done(function () {
                            getTblTeamMembers(true);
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

        $('#CreateNewTblTeamMemberButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _tblTeamMembersService
                .getTblTeamMembersToExcel({
				filter : $('#TblTeamMembersTableFilter').val(),
					minUserIdFilter: $('#MinUserIdFilterId').val(),
					maxUserIdFilter: $('#MaxUserIdFilterId').val(),
					tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblTeamMemberModalSaved', function () {
            getTblTeamMembers();
        });

		$('#GetTblTeamMembersButton').click(function (e) {
            e.preventDefault();
            getTblTeamMembers();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblTeamMembers();
		  }
		});
    });
})();