ï»¿(function () {
    $(function () {

        var _$countriesTable = $('#CountriesTable');
        var _countriesService = abp.services.app.countries;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Countries.Create'),
            edit: abp.auth.hasPermission('Pages.Countries.Edit'),
            'delete': abp.auth.hasPermission('Pages.Countries.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Countries/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Countries/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditCountryModal'
        });       

		 var _viewCountryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Countries/ViewcountryModal',
            modalClass: 'ViewCountryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$countriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _countriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#CountriesTableFilter').val(),
					nameFilter: $('#nameFilterId').val(),
					codeFilter: $('#codeFilterId').val(),
					dial_codeFilter: $('#dial_codeFilterId').val(),
					currency_nameFilter: $('#currency_nameFilterId').val(),
					currency_symbolFilter: $('#currency_symbolFilterId').val(),
					currency_codeFilter: $('#currency_codeFilterId').val()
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
                                    _viewCountryModal.open({ id: data.record.country.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.country.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteCountry(data.record.country);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "country.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "country.code",
						 name: "code"   
					},
					{
						targets: 3,
						 data: "country.dial_code",
						 name: "dial_code"   
					},
					{
						targets: 4,
						 data: "country.currency_name",
						 name: "currency_name"   
					},
					{
						targets: 5,
						 data: "country.currency_symbol",
						 name: "currency_symbol"   
					},
					{
						targets: 6,
						 data: "country.currency_code",
						 name: "currency_code"   
					}
            ]
        });

        function getCountries() {
            dataTable.ajax.reload();
        }

        function deleteCountry(country) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _countriesService.delete({
                            id: country.id
                        }).done(function () {
                            getCountries(true);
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

        $('#CreateNewCountryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _countriesService
                .getCountriesToExcel({
				filter : $('#CountriesTableFilter').val(),
					nameFilter: $('#nameFilterId').val(),
					codeFilter: $('#codeFilterId').val(),
					dial_codeFilter: $('#dial_codeFilterId').val(),
					currency_nameFilter: $('#currency_nameFilterId').val(),
					currency_symbolFilter: $('#currency_symbolFilterId').val(),
					currency_codeFilter: $('#currency_codeFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCountryModalSaved', function () {
            getCountries();
        });

		$('#GetCountriesButton').click(function (e) {
            e.preventDefault();
            getCountries();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getCountries();
		  }
		});
    });
})();