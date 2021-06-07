(function () {
    $(function () {

        var _$tblTeamsTable = $('#TblTeamsTable');
        var _tblTeamsService = abp.services.app.tblTeams;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblTeams.Create'),
            edit: abp.auth.hasPermission('Pages.TblTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblTeams.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeams/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });       

		 var _viewTblTeamModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeams/ViewtblTeamModal',
            modalClass: 'ViewTblTeamModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblTeamsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblTeamsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblTeamsTableFilter').val(),
					teamNameFilter: $('#TeamNameFilterId').val()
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
                                    _viewTblTeamModal.open({ id: data.record.tblTeam.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.tblTeam.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblTeam(data.record.tblTeam);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblTeam.teamName",
						 name: "teamName"   
					}
            ]
        });

        function getTblTeams() {
            dataTable.ajax.reload();
        }

        function deleteTblTeam(tblTeam) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblTeamsService.delete({
                            id: tblTeam.id
                        }).done(function () {
                            getTblTeams(true);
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

        $('#CreateNewTblTeamButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _tblTeamsService
                .getTblTeamsToExcel({
				filter : $('#TblTeamsTableFilter').val(),
					teamNameFilter: $('#TeamNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblTeamModalSaved', function () {
            getTblTeams();
        });

		$('#GetTblTeamsButton').click(function (e) {
            e.preventDefault();
            getTblTeams();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblTeams();
		  }
		});
    });
})();