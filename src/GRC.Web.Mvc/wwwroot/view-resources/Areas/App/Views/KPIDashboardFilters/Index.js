ï»¿(function () {
    $(function () {

        var _$kpiDashboardFiltersTable = $('#KPIDashboardFiltersTable');
        var _kpiDashboardFiltersService = abp.services.app.kpiDashboardFilters;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KPIDashboardFilters.Create'),
            edit: abp.auth.hasPermission('Pages.KPIDashboardFilters.Edit'),
            'delete': abp.auth.hasPermission('Pages.KPIDashboardFilters.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/KPIDashboardFilters/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIDashboardFilters/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditKPIDashboardFilterModal'
                });
                   

		 var _viewKPIDashboardFilterModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIDashboardFilters/ViewkpiDashboardFilterModal',
            modalClass: 'ViewKPIDashboardFilterModal'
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

        var dataTable = _$kpiDashboardFiltersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _kpiDashboardFiltersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KPIDashboardFiltersTableFilter').val(),
					minFirstStartDateFilter:  getDateFilter($('#MinFirstStartDateFilterId')),
					maxFirstStartDateFilter:  getMaxDateFilter($('#MaxFirstStartDateFilterId')),
					minSecondStartDateFilter:  getDateFilter($('#MinSecondStartDateFilterId')),
					maxSecondStartDateFilter:  getMaxDateFilter($('#MaxSecondStartDateFilterId')),
					minFirstEndDateFilter:  getDateFilter($('#MinFirstEndDateFilterId')),
					maxFirstEndDateFilter:  getMaxDateFilter($('#MaxFirstEndDateFilterId')),
					minSecondEndDateFilter:  getDateFilter($('#MinSecondEndDateFilterId')),
					maxSecondEndDateFilter:  getMaxDateFilter($('#MaxSecondEndDateFilterId')),
					userListFilter: $('#UserListFilterId').val(),
					minChartTypeFilter: $('#MinChartTypeFilterId').val(),
					maxChartTypeFilter: $('#MaxChartTypeFilterId').val(),
					minFrequencyFilter: $('#MinFrequencyFilterId').val(),
					maxFrequencyFilter: $('#MaxFrequencyFilterId').val(),
					minFirstKPIIdFilter: $('#MinFirstKPIIdFilterId').val(),
					maxFirstKPIIdFilter: $('#MaxFirstKPIIdFilterId').val(),
					minSecondKPIIdFilter: $('#MinSecondKPIIdFilterId').val(),
					maxSecondKPIIdFilter: $('#MaxSecondKPIIdFilterId').val(),
					showTargetFilter: $('#ShowTargetFilterId').val(),
					showAverageFilter: $('#ShowAverageFilterId').val(),
					showValueFilter: $('#ShowValueFilterId').val(),
					showComulativeFilter: $('#ShowComulativeFilterId').val(),
					invertFilter: $('#InvertFilterId').val()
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
                                    _viewKPIDashboardFilterModal.open({ id: data.record.kpiDashboardFilter.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.kpiDashboardFilter.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteKPIDashboardFilter(data.record.kpiDashboardFilter);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "kpiDashboardFilter.firstStartDate",
						 name: "firstStartDate" ,
					render: function (firstStartDate) {
						if (firstStartDate) {
							return moment(firstStartDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 3,
						 data: "kpiDashboardFilter.secondStartDate",
						 name: "secondStartDate" ,
					render: function (secondStartDate) {
						if (secondStartDate) {
							return moment(secondStartDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "kpiDashboardFilter.firstEndDate",
						 name: "firstEndDate" ,
					render: function (firstEndDate) {
						if (firstEndDate) {
							return moment(firstEndDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "kpiDashboardFilter.secondEndDate",
						 name: "secondEndDate" ,
					render: function (secondEndDate) {
						if (secondEndDate) {
							return moment(secondEndDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 6,
						 data: "kpiDashboardFilter.userList",
						 name: "userList"   
					},
					{
						targets: 7,
						 data: "kpiDashboardFilter.chartType",
						 name: "chartType"   
					},
					{
						targets: 8,
						 data: "kpiDashboardFilter.frequency",
						 name: "frequency"   
					},
					{
						targets: 9,
						 data: "kpiDashboardFilter.firstKPIId",
						 name: "firstKPIId"   
					},
					{
						targets: 10,
						 data: "kpiDashboardFilter.secondKPIId",
						 name: "secondKPIId"   
					},
					{
						targets: 11,
						 data: "kpiDashboardFilter.showTarget",
						 name: "showTarget"  ,
						render: function (showTarget) {
							if (showTarget) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 12,
						 data: "kpiDashboardFilter.showAverage",
						 name: "showAverage"  ,
						render: function (showAverage) {
							if (showAverage) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 13,
						 data: "kpiDashboardFilter.showValue",
						 name: "showValue"  ,
						render: function (showValue) {
							if (showValue) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 14,
						 data: "kpiDashboardFilter.showComulative",
						 name: "showComulative"   
					},
					{
						targets: 15,
						 data: "kpiDashboardFilter.invert",
						 name: "invert"  ,
						render: function (invert) {
							if (invert) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					}
            ]
        });

        function getKPIDashboardFilters() {
            dataTable.ajax.reload();
        }

        function deleteKPIDashboardFilter(kpiDashboardFilter) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpiDashboardFiltersService.delete({
                            id: kpiDashboardFilter.id
                        }).done(function () {
                            getKPIDashboardFilters(true);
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

        $('#CreateNewKPIDashboardFilterButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _kpiDashboardFiltersService
                .getKPIDashboardFiltersToExcel({
				filter : $('#KPIDashboardFiltersTableFilter').val(),
					minFirstStartDateFilter:  getDateFilter($('#MinFirstStartDateFilterId')),
					maxFirstStartDateFilter:  getMaxDateFilter($('#MaxFirstStartDateFilterId')),
					minSecondStartDateFilter:  getDateFilter($('#MinSecondStartDateFilterId')),
					maxSecondStartDateFilter:  getMaxDateFilter($('#MaxSecondStartDateFilterId')),
					minFirstEndDateFilter:  getDateFilter($('#MinFirstEndDateFilterId')),
					maxFirstEndDateFilter:  getMaxDateFilter($('#MaxFirstEndDateFilterId')),
					minSecondEndDateFilter:  getDateFilter($('#MinSecondEndDateFilterId')),
					maxSecondEndDateFilter:  getMaxDateFilter($('#MaxSecondEndDateFilterId')),
					userListFilter: $('#UserListFilterId').val(),
					minChartTypeFilter: $('#MinChartTypeFilterId').val(),
					maxChartTypeFilter: $('#MaxChartTypeFilterId').val(),
					minFrequencyFilter: $('#MinFrequencyFilterId').val(),
					maxFrequencyFilter: $('#MaxFrequencyFilterId').val(),
					minFirstKPIIdFilter: $('#MinFirstKPIIdFilterId').val(),
					maxFirstKPIIdFilter: $('#MaxFirstKPIIdFilterId').val(),
					minSecondKPIIdFilter: $('#MinSecondKPIIdFilterId').val(),
					maxSecondKPIIdFilter: $('#MaxSecondKPIIdFilterId').val(),
					showTargetFilter: $('#ShowTargetFilterId').val(),
					showAverageFilter: $('#ShowAverageFilterId').val(),
					showValueFilter: $('#ShowValueFilterId').val(),
					showComulativeFilter: $('#ShowComulativeFilterId').val(),
					invertFilter: $('#InvertFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditKPIDashboardFilterModalSaved', function () {
            getKPIDashboardFilters();
        });

		$('#GetKPIDashboardFiltersButton').click(function (e) {
            e.preventDefault();
            getKPIDashboardFilters();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKPIDashboardFilters();
		  }
		});
		
		
		
    });
})();
