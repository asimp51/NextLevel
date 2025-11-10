ï»¿(function () {
    $(function () {

        var _$estimatesLossValuesTable = $('#EstimatesLossValuesTable');
        var _estimatesLossValuesService = abp.services.app.estimatesLossValues;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.EstimatesLossValues.Create'),
            edit: abp.auth.hasPermission('Pages.EstimatesLossValues.Edit'),
            'delete': abp.auth.hasPermission('Pages.EstimatesLossValues.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/EstimatesLossValues/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/EstimatesLossValues/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditEstimatesLossValueModal'
                });
                   

		 var _viewEstimatesLossValueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EstimatesLossValues/ViewestimatesLossValueModal',
            modalClass: 'ViewEstimatesLossValueModal'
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

        var dataTable = _$estimatesLossValuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _estimatesLossValuesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#EstimatesLossValuesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minAmountFilter: $('#MinAmountFilterId').val(),
					maxAmountFilter: $('#MaxAmountFilterId').val()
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
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewEstimatesLossValueModal.open({ id: data.record.estimatesLossValue.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.estimatesLossValue.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteEstimatesLossValue(data.record.estimatesLossValue);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "estimatesLossValue.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "estimatesLossValue.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "estimatesLossValue.amount",
						 name: "amount"   
					}
            ]
        });

        function getEstimatesLossValues() {
            dataTable.ajax.reload();
        }

        function deleteEstimatesLossValue(estimatesLossValue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _estimatesLossValuesService.delete({
                            id: estimatesLossValue.id
                        }).done(function () {
                            getEstimatesLossValues(true);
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

        $('#CreateNewEstimatesLossValueButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditEstimatesLossValueModalSaved', function () {
            getEstimatesLossValues();
        });

		$('#GetEstimatesLossValuesButton').click(function (e) {
            e.preventDefault();
            getEstimatesLossValues();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getEstimatesLossValues();
		  }
		});
		
		
		
    });
})();
