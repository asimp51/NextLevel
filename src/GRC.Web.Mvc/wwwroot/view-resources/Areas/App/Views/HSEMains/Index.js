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
            viewUrl: abp.appPath + 'App/HSEMains/Filter',
            modalClass: 'FilterStats'
        });
        var _searchHSEMainModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSEMains/ViewhseMainModal',
            modalClass: 'ViewHSEMainModal'
        });

        function getHSEStats() {
            $.ajax({
                url: abp.appPath + "App/HSEMains/GetStatsVC",
                type: 'POST',
                datatype: 'html',
                //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#statViewC").html("");
                    $("#statViewC").html(data);


                }

            });
        }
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

                        $("#statViewC").html("");
                        $("#statViewC").html(data);


                    }

                });

            }
        });





        var dataTable = _$hseMainsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _hseMainsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#HSEMainsTableFilter').val(),
                        //   minReportingPeriodFilter: getDateFilter($('#MinReportingPeriodFilterId')),
                        //   maxReportingPeriodFilter: getDateFilter($('#MaxReportingPeriodFilterId')),
                        hseSiteSiteNameFilter: $('#HSESiteSiteNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    width: 120,
                //    targets: 0,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        cssClass: 'btn btn-brand dropdown-toggle',
                //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //        items: [
                //            {
                //                text: app.localize('View'),
                //                action: function (data) {
                //                    window.location = "/App/HSEMains/ViewHSEMain/" + data.record.hseMain.id;
                //                }
                //            },
                //            {
                //                text: app.localize('Edit'),
                //                visible: function () {
                //                    return _permissions.edit;
                //                },
                //                action: function (data) {
                //                    window.location = "/App/HSEMains/CreateOrEdit/" + data.record.hseMain.id;
                //                }
                //            },
                //            {
                //                text: app.localize('Delete'),
                //                visible: function () {
                //                    return _permissions.delete;
                //                },
                //                action: function (data) {
                //                    deleteHSEMain(data.record.hseMain);
                //                }
                //            }]
                //    }
                //},
                {
                    targets: 0,
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {

                        return `
                            <div class='d-flex demo'>
                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-danger btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.hseMain.id}">
                                 <i class=\"fal fa-trash\"></i>
                             </a>
                            <a  class='btn btn-sm btn-outline-primary btn-icon btn-inline-block mr-1 editdata' href='/App/HSEMains/CreateOrEdit/${full.hseMain.id}' title='Edit'>
                                 <i class=\"fal fa-edit\"></i>
                            </a>
                                              
                        </div>`;

                    }
                },

                {
                    targets: 1,
                    data: "hseMain.reportingPeriod",
                    name: "reportingPeriod",
                    render: function (reportingPeriod) {
                        if (reportingPeriod) {
                            return moment(reportingPeriod).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 2,
                    data: "hseMain.reportingPeriodEnd",
                    name: "reportingPeriodEnd",
                    render: function (reportingPeriod) {
                        if (reportingPeriod) {
                            return moment(reportingPeriod).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 3,
                    data: "hseSiteSiteName",
                    name: "hseSiteFk.siteName"
                }
            ]
        });

        function getHSEMains() {
            dataTable.ajax.reload();
        }

        $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

            deleteHSEMain(userId);
        });
        function deleteHSEMain(hseMain) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseMainsService.delete({
                            id: hseMain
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



        abp.event.on('app.UpdateStatVC', function (data) {
            UpdateStatVC(data);
        });

        function UpdateStatVC(data) {
            debugger;
            abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/HSEMains/GetStatsVC",
                type: 'POST',
                datatype: 'html',
                data: { startDate: data.startDate, endDate: data.endDate, sites: data.sites, categories: data.categories },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#statViewC").html("");
                    $("#statViewC").html(data);

                }

            });

        };
        $('#GetHSEStatsButton').click(function () {

            _viewHSEMainModal.open();

        });
        $(document).on('click', '#SearchHSEStatsButton,#RefreshHSEStatsButton', function () {
            debugger
            var startdate = $("#MinReportingPeriodFilterId").val();
            var enddate = $("#MaxReportingPeriodFilterId").val();
            var sites = $("#HSESiteNameFilterId").val();
            var categories = $("#HSECategoryNameFilterId").val();
            _viewHSEMainModal.close();
            abp.event.trigger('app.UpdateStatVC', { startDate: startdate, endDate: enddate, sites: sites, categories: categories });

        });
        //$('#MinReportingPeriodFilterId,#MaxReportingPeriodFilterId').focusout(function () {
        //    var html;
        //    if ($("#MinReportingPeriodFilterId").val() != "") {

        //    }
        //    if ($("#MaxReportingPeriodFilterId").val() != "") {

        //    }
        //});
        //$('#HSESiteNameFilterId,#HSECategoryNameFilterId').change(function () {


        //});

        $('#ExportToExcelButton').click(function () {
            _hseMainsService
                .getHSEMainsToExcel({
                    filter: $('#HSEMainsTableFilter').val(),
                    minReportingPeriodFilter: getDateFilter($('#MinReportingPeriodFilterId')),
                    maxReportingPeriodFilter: getDateFilter($('#MaxReportingPeriodFilterId')),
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

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getHSEMains();
            }
        });
    });
})();