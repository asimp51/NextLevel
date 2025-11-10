ï»¿(function () {
    $(function () {

        var _$tblQMSMediaTypesTable = $('#TblQMSMediaTypesTable');
        var _tblQMSMediaTypesService = abp.services.app.tblQMSMediaTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSMediaTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSMediaTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSMediaTypes.Delete')
        };

               

		 var _viewTblQMSMediaTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSMediaTypes/ViewtblQMSMediaTypeModal',
            modalClass: 'ViewTblQMSMediaTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSMediaTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSMediaTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSMediaTypesTableFilter').val(),
					mediaTypeNameFilter: $('#MediaTypeNameFilterId').val()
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
                                    window.location="/App/TblQMSMediaTypes/ViewTblQMSMediaType/" + data.record.tblQMSMediaType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSMediaTypes/CreateOrEdit/" + data.record.tblQMSMediaType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSMediaType(data.record.tblQMSMediaType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSMediaType.mediaTypeName",
						 name: "mediaTypeName"   
					}
            ]
        });

        function getTblQMSMediaTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSMediaType(tblQMSMediaType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSMediaTypesService.delete({
                            id: tblQMSMediaType.id
                        }).done(function () {
                            getTblQMSMediaTypes(true);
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
            _tblQMSMediaTypesService
                .getTblQMSMediaTypesToExcel({
				filter : $('#TblQMSMediaTypesTableFilter').val(),
					mediaTypeNameFilter: $('#MediaTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSMediaTypeModalSaved', function () {
            getTblQMSMediaTypes();
        });

		$('#GetTblQMSMediaTypesButton').click(function (e) {
            e.preventDefault();
            getTblQMSMediaTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSMediaTypes();
		  }
		});
    });
})();