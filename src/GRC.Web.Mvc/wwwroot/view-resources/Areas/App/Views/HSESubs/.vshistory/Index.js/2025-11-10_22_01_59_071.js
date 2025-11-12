ï»¿(function () {
    $(function () {

        var _$hseSubsTable = $('#HSESubsTable');
        var _hseSubsService = abp.services.app.hseSubs;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HSESubs.Create'),
            edit: abp.auth.hasPermission('Pages.HSESubs.Edit'),
            'delete': abp.auth.hasPermission('Pages.HSESubs.Delete')
        };

               

		 var _viewHSESubModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESubs/ViewhseSubModal',
            modalClass: 'ViewHSESubModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$hseSubsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hseSubsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#HSESubsTableFilter').val(),
					minHSEMainIdFilter: $('#MinHSEMainIdFilterId').val(),
					maxHSEMainIdFilter: $('#MaxHSEMainIdFilterId').val(),
					unitFilter: $('#UnitFilterId').val(),
					hseCategoryNameFilter: $('#HSECategoryNameFilterId').val()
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
                                    window.location="/App/HSESubs/ViewHSESub/" + data.record.hseSub.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/HSESubs/CreateOrEdit/" + data.record.hseSub.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteHSESub(data.record.hseSub);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "hseSub.hseMainId",
						 name: "hseMainId"   
					},
					{
						targets: 2,
						 data: "hseSub.unit",
						 name: "unit"   
					},
					{
						targets: 3,
						 data: "hseCategoryName" ,
						 name: "hseCategoryFk.name" 
					}
            ]
        });

        function getHSESubs() {
            dataTable.ajax.reload();
        }

        function deleteHSESub(hseSub) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseSubsService.delete({
                            id: hseSub.id
                        }).done(function () {
                            getHSESubs(true);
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
            _hseSubsService
                .getHSESubsToExcel({
				filter : $('#HSESubsTableFilter').val(),
					minHSEMainIdFilter: $('#MinHSEMainIdFilterId').val(),
					maxHSEMainIdFilter: $('#MaxHSEMainIdFilterId').val(),
					unitFilter: $('#UnitFilterId').val(),
					hseCategoryNameFilter: $('#HSECategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHSESubModalSaved', function () {
            getHSESubs();
        });

		$('#GetHSESubsButton').click(function (e) {
            e.preventDefault();
            getHSESubs();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getHSESubs();
		  }
		});
    });
})();