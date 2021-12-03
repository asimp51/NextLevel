(function () {
    $(function () {

        var _$hseMainsTable = $('#HSEMainsTable');
        var _hseMainsService = abp.services.app.hSEMains;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HSEMains.Create'),
            edit: abp.auth.hasPermission('Pages.HSEMains.Edit'),
            'delete': abp.auth.hasPermission('Pages.HSEMains.Delete')
        };

               

		 var _viewHSEMainModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSEMains/ViewhseMainModal',
            modalClass: 'ViewHSEMainModal'
        });

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;
            if (target == "#js_pill_border_icon-2") {
                $.ajax({
                    url: abp.appPath + "App/HSEMains/GetStatsVC",
                    type: 'POST',
                    datatype: 'html',
                    //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#js_pill_border_icon-2").html("");
                        $("#js_pill_border_icon-2").html(data);


                    }

                });

            }
        });

		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$hseMainsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hseMainsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#HSEMainsTableFilter').val(),
					minReportingPeriodFilter:  getDateFilter($('#MinReportingPeriodFilterId')),
					maxReportingPeriodFilter:  getDateFilter($('#MaxReportingPeriodFilterId')),
					hseSiteSiteNameFilter: $('#HSESiteSiteNameFilterId').val()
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
                                    window.location="/App/HSEMains/ViewHSEMain/" + data.record.hseMain.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/HSEMains/CreateOrEdit/" + data.record.hseMain.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteHSEMain(data.record.hseMain);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "hseMain.reportingPeriod",
						 name: "reportingPeriod" ,
					render: function (reportingPeriod) {
						if (reportingPeriod) {
							return moment(reportingPeriod).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 2,
						 data: "hseSiteSiteName" ,
						 name: "hseSiteFk.siteName" 
					}
            ]
        });

        function getHSEMains() {
            dataTable.ajax.reload();
        }

        function deleteHSEMain(hseMain) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseMainsService.delete({
                            id: hseMain.id
                        }).done(function () {
                            getHSEMains(true);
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
            _hseMainsService
                .getHSEMainsToExcel({
				filter : $('#HSEMainsTableFilter').val(),
					minReportingPeriodFilter:  getDateFilter($('#MinReportingPeriodFilterId')),
					maxReportingPeriodFilter:  getDateFilter($('#MaxReportingPeriodFilterId')),
					hseSiteSiteNameFilter: $('#HSESiteSiteNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHSEMainModalSaved', function () {
            getHSEMains();
        });

		$('#GetHSEMainsButton').click(function (e) {
            e.preventDefault();
            getHSEMains();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getHSEMains();
		  }
		});
    });
})();