ï»¿(function () {
    $(function () {

        var _$quartersTable = $('#QuartersTable');
        var _quartersService = abp.services.app.quarters;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Quarters.Create'),
            edit: abp.auth.hasPermission('Pages.Quarters.Edit'),
            'delete': abp.auth.hasPermission('Pages.Quarters.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Quarters/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Quarters/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditQuarterModal'
        });       

		 var _viewQuarterModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Quarters/ViewquarterModal',
            modalClass: 'ViewQuarterModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$quartersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _quartersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#QuartersTableFilter').val(),
					nameFilter: $('#NameFilterId').val()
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
                                    _viewQuarterModal.open({ id: data.record.quarter.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.quarter.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteQuarter(data.record.quarter);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "quarter.name",
						 name: "name"   
					}
            ]
        });

        function getQuarters() {
            dataTable.ajax.reload();
        }

        function deleteQuarter(quarter) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _quartersService.delete({
                            id: quarter.id
                        }).done(function () {
                            getQuarters(true);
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

        $('#CreateNewQuarterButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _quartersService
                .getQuartersToExcel({
				filter : $('#QuartersTableFilter').val(),
					nameFilter: $('#NameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditQuarterModalSaved', function () {
            getQuarters();
        });

		$('#GetQuartersButton').click(function (e) {
            e.preventDefault();
            getQuarters();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getQuarters();
		  }
		});
    });
})();