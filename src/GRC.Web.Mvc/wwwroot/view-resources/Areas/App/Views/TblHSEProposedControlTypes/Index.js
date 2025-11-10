ï»¿(function () {
    $(function () {

        var _$tblHSEProposedControlTypesTable = $('#TblHSEProposedControlTypesTable');
        var _tblHSEProposedControlTypesService = abp.services.app.tblHSEProposedControlTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEProposedControlTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEProposedControlTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEProposedControlTypes.Delete')
        };

               

		 var _viewTblHSEProposedControlTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEProposedControlTypes/ViewtblHSEProposedControlTypeModal',
            modalClass: 'ViewTblHSEProposedControlTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEProposedControlTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEProposedControlTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEProposedControlTypesTableFilter').val(),
					proposedControlTypeNameFilter: $('#ProposedControlTypeNameFilterId').val()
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
                                    window.location="/App/TblHSEProposedControlTypes/ViewTblHSEProposedControlType/" + data.record.tblHSEProposedControlType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEProposedControlTypes/CreateOrEdit/" + data.record.tblHSEProposedControlType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEProposedControlType(data.record.tblHSEProposedControlType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEProposedControlType.proposedControlTypeName",
						 name: "proposedControlTypeName"   
					}
            ]
        });

        function getTblHSEProposedControlTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEProposedControlType(tblHSEProposedControlType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEProposedControlTypesService.delete({
                            id: tblHSEProposedControlType.id
                        }).done(function () {
                            getTblHSEProposedControlTypes(true);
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
            _tblHSEProposedControlTypesService
                .getTblHSEProposedControlTypesToExcel({
				filter : $('#TblHSEProposedControlTypesTableFilter').val(),
					proposedControlTypeNameFilter: $('#ProposedControlTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEProposedControlTypeModalSaved', function () {
            getTblHSEProposedControlTypes();
        });

		$('#GetTblHSEProposedControlTypesButton').click(function (e) {
            e.preventDefault();
            getTblHSEProposedControlTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEProposedControlTypes();
		  }
		});
    });
})();