(function () {
    $(function () {

        var _$organizationalChartsTable = $('#OrganizationalChartsTable');
        var _organizationalChartsService = abp.services.app.organizationalCharts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.OrganizationalCharts.Create'),
            edit: abp.auth.hasPermission('Pages.OrganizationalCharts.Edit'),
            'delete': abp.auth.hasPermission('Pages.OrganizationalCharts.Delete')
        };


        var _viewOrganizationalChartModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/OrganizationalCharts/VieworganizationalChartModal',
            modalClass: 'ViewOrganizationalChartModal'
        });
        var _createOrEditModalS = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESites/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSESites/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditHSESiteModal'
        });
        var _CreateOrganizationalChartModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/OrganizationalCharts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/OrganizationalCharts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditOrganizationalChartModal'
        });

        $(document).on("click", '#CreateNewOrganizationalCharts', function () {
            _CreateOrganizationalChartModal.open();
        });



        google.charts.load('current', { packages: ["orgchart"] });
        google.charts.setOnLoadCallback(drawChart);
        var html = `<div class="card">

                                    <div class="card-body">
                                       <div class="d-flex flex-row pb-3 pt-2  border-top-0 border-left-0 border-right-0">
                                            <div class="d-inline-block align-middle status status-success mr-3">
                                                <span class="profile-image rounded-circle d-block" style="background-image:url('img/demo/avatars/avatar-admin.png'); background-size: cover;"></span>
                                            </div>
                                            <h5 class="mb-0 flex-1 text-dark fw-500">
                                                Dr. Codex Lantern
                                                <small class="m-0 l-h-n">
                                                    Chief of Surgery
                                                </small>
                                            </h5>
                                            
                                        </div>
                                    </div>
                                </div>`;


        function drawChart() {

            $.ajax({
                dataType: "json",
                type: "post",
                url: abp.appPath + "App/OrganizationalCharts/ViewOrganizationalChart",
                // data: { id: $("#ParentLeadid").val(), Type: data.Type },
                async: false,
                success: function (data) {
                    debugger;
                    var chartdata = new google.visualization.DataTable();
                    chartdata.addColumn('string', 'Name');
                    chartdata.addColumn('string', 'Manager');
                    chartdata.addColumn('string', 'ToolTip');
                    if (data.result.length != 0) {
                        $("#chart_div").html("");


                        for (var i = 0; i < data.result.length; i++) {
                            var id = data.result[i].Id.toString();
                            var user = data.result[i].UserId;
                            var fullName = data.result[i].FullName;
                            var designation = data.result[i].DesignationTitle.toString();
                            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + user + "&profilePictureId=" + data.result[i].ProfilePictureId;
                            var parentId = data.result[i].ParentId != 0 ? data.result[i].ParentId.toString() : '';
                            chartdata.addRows([[{
                                v: id,
                                f: fullName + '<div>(<span>' + designation + '</span>)</div><img class="img-fluid img-thumbnail" src="' + profilePicture + '" />'
                            }, parentId, designation]]);
                        }
                    }
                    else {
                        // For each orgchart box, provide the name, manager, and tooltip to show.
                        chartdata.addRows([
                            [{
                                'v': 'Mike', 'f': '<button id="CreateNewOrganizationalCharts"  >' + app.localize("CreateNewOrganizationalChart") + '</button>'
                            }, '', ''],
                            //[{ 'v': 'Jim', 'f': html }, 'Mike', 'VP'],
                            //['Alice', 'Mike', ''],
                            //['Bob', 'Jim', 'Bob Sponge'],
                            //['Carol', 'Bob', '']
                        ]);
                        // data.setRowProperty(3, 'style', 'border: 1px solid green');

                    }
                    // Create the chart.
                    var chart = new google.visualization.OrgChart(document.getElementById('chart_div'));
                    // Draw the chart, setting the allowHtml option to true for the tooltips.
                    chart.draw(chartdata, { 'allowHtml': true, 'allowCollapse': true });
                }
            });

        }
        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$organizationalChartsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _organizationalChartsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#OrganizationalChartsTableFilter').val(),
                        minParentIdFilter: $('#MinParentIdFilterId').val(),
                        maxParentIdFilter: $('#MaxParentIdFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val()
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
                                    window.location = "/App/OrganizationalCharts/ViewOrganizationalChart/" + data.record.organizationalChart.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/OrganizationalCharts/CreateOrEdit/" + data.record.organizationalChart.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteOrganizationalChart(data.record.organizationalChart);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "organizationalChart.parentId",
                    name: "parentId"
                },
                {
                    targets: 2,
                    data: "userName",
                    name: "userFk.name"
                }
            ]
        });

        function getOrganizationalCharts() {
            dataTable.ajax.reload();


        }

        function deleteOrganizationalChart(organizationalChart) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _organizationalChartsService.delete({
                            id: organizationalChart.id
                        }).done(function () {
                            getOrganizationalCharts(true);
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
            _organizationalChartsService
                .getOrganizationalChartsToExcel({
                    filter: $('#OrganizationalChartsTableFilter').val(),
                    minParentIdFilter: $('#MinParentIdFilterId').val(),
                    maxParentIdFilter: $('#MaxParentIdFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditOrganizationalChartModalSaved', function () {
            drawChart();
        });

        $('#GetOrganizationalChartsButton').click(function (e) {
            e.preventDefault();
            getOrganizationalCharts();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getOrganizationalCharts();
            }
        });
    });
})(jQuery);