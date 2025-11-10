ï»¿(function () {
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

        var _UserDetailModal = new app.ToolModalManager({
            viewUrl: abp.appPath + 'App/OrganizationalCharts/ViewDetail',
            //scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/OrganizationalCharts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditOrganizationalChartModal'
        });

        $(document).on("click", '#CreateNewOrganizationalCharts', function () {
            _CreateOrganizationalChartModal.open();
        });
        $(document).on("click", "#download", function () {
            abp.ui.setBusy();
            debugger
            var HTML_Width = $(".google-visualization-orgchart-table").width();
            var HTML_Height = $(".google-visualization-orgchart-table").height();
            var top_left_margin = 15;
            var PDF_Width = HTML_Width + (top_left_margin * 2);
            var PDF_Height = (PDF_Width * 1.5) + (top_left_margin * 2);
            var canvas_image_width = HTML_Width;
            var canvas_image_height = HTML_Height;

            var totalPDFPages = Math.ceil(HTML_Height / PDF_Height) - 1;

            debugger
            html2canvas(document.querySelector(".google-visualization-orgchart-table"), {
                allowTaint: false,
                foreignObjectRendering: false,
                scale: 2,
                taintTest: false,
            }).then(function (canvas) {
                canvas.getContext('2d');

                console.log(canvas.height + "  " + canvas.width);


                var imgData = canvas.toDataURL("image/jpeg");
                var pdf = new jsPDF('p', 'pt', [PDF_Width, PDF_Height]);
                pdf.setFillColor(245);
                pdf.rect(0, 0, 210, 700, "F");
                pdf.addImage(imgData, 'JPG', top_left_margin, top_left_margin, canvas_image_width, canvas_image_height);


                //for (var i = 1; i <= totalPDFPages; i++) {
                //    pdf.addPage(PDF_Width, PDF_Height);
                //    pdf.addImage(imgData, 'JPG', top_left_margin, -(PDF_Height * i) + (top_left_margin * 4), canvas_image_width, canvas_image_height);
                //}

                pdf.save("OrganizationChart.pdf");
            });

            //html2canvas(document.getElementById("chart_div"),
            //    {
            //        allowTaint: true,
            //   //     useCORS: true
            //    }).then(function (canvas) {
            //        var anchorTag = document.createElement("a");
            //        document.body.appendChild(anchorTag);
            //      //  document.getElementById("previewImg").appendChild(canvas);
            //        anchorTag.download = "OrganizationChart.png";
            //        anchorTag.href = canvas.toDataURL();
            //        anchorTag.target = '_blank';
            //        anchorTag.click();
            //    });

            abp.ui.clearBusy();
        });
        $(document).on("click", '.add', function () {
            _CreateOrganizationalChartModal.open({ parentId: this.id });
        });
        $(document).on("click", '.delete', function () {
            deleteOrganizationalChart(this.id);

        });
        $(document).on("click", '.view', function () {
            _UserDetailModal.open({ id: this.id });
        });

        google.charts.load('current', { packages: ["orgchart"] });
        google.charts.setOnLoadCallback(drawChart);

        const element = document.getElementById('chart_div')
        //const panzoom = Panzoom(element, {
        //    // options here
        //});

        $("#chart_div").contentZoomSlider({
            toolContainer: ".zoom-tool-bar"
        });


        const zoomInButton = document.getElementById('zoom-in');
        const zoomOutButton = document.getElementById('zoom-out');
        const resetButton = document.getElementById('reset');
        const panzoom = Panzoom(element);
        const parent = element.parentElement
        // No function bind needed
        parent.addEventListener('wheel', panzoom.zoomWithWheel);
        zoomInButton.addEventListener('click', panzoom.zoomIn)
        zoomOutButton.addEventListener('click', panzoom.zoomOut)
        resetButton.addEventListener('click', panzoom.reset)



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
                    if (data.result != null && data.result.length != 0) {
                        $("#chart_div").html("");


                        for (var i = 0; i < data.result.length; i++) {
                            var id = data.result[i].Id.toString();
                            var user = data.result[i].UserId;
                            var fullName = data.result[i].FullName;
                            var designation = data.result[i].DesignationTitle.toString();
                            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + user + "&profilePictureId=" + data.result[i].ProfilePictureId;
                            var parentId = data.result[i].ParentId != null ? data.result[i].ParentId.toString() : '';
                            var html = `<div class="card-body">
                                        <div class="d-flex flex-row pb-3 pt-2  border-top-0 border-left-0 border-right-0">
                                            <div class="d-inline-block align-middle">
                                                <span class="profile-image  d-block" style="background-image:url('${profilePicture}'); background-size: cover;"></span>
                                            </div>
                                            <h5 class="mb-0 flex-1 text-dark fw-500" style="white-space:nowrap">
                                                ${fullName}
                                                <small class="m-0 l-h-n" style="white-space:nowrap">
                                                    ${designation}
                                                </small>
                                            </h5>

                                        </div>

                                        <div class="d-flex">
<a id="${id}" href="javascript:void(0);" class="add"><i class= "fal fa-plus-square" ></i></a>
<a id="${user}" href="javascript:void(0);" class="view"><i class= "fal fa-eye" ></i></a>
<a id="${id}" href="javascript:void(0);" class="delete"><i class= "fal fa-trash-alt" ></i></a>
                                           
                                        </div>
                                    </div>`;
                            //var html =    `<div class="rounded-pill bg-white shadow-sm p-2 border-faded mr-3 d-flex flex-row align-items-center justify-content-center flex-shrink-0">
                            //    <img src="${profilePicture}" alt="${fullName}"  class="img-thumbnail img-responsive rounded-circle" style="width:5rem; height: 5rem;">
                            //    <div class="ml-2 mr-3">
                            //        <h5 class="m-0" style="white-space:nowrap">
                            //            ${fullName} (${designation})
                            //            <small class="m-0 fw-300">
                            //                Lead Author
                            //            </small>
                            //        </h5>
                            //        <a href="https://twitter.com/@myplaneticket" class="text-info fs-sm" target="_blank">@myplaneticket</a> -
                            //        <a href="https://wrapbootstrap.com/user/myorange" class="text-info fs-sm" target="_blank" title="Contact Sunny"><i class="fal fa-envelope"></i></a>
                            //    </div>
                            //</div>`;
                            //<a href="javascript:void(0);" class="d-inline-flex align-items-center text-dark">
                            //                   <i class="fal fa-heart fs-xs mr-1"></i> <span>37 Likes</span>
                            //               </a>
                            //               <a href="javascript:void(0);" class="d-inline-flex align-items-center text-dark">
                            //                   <i class="fal fa-comment fs-xs mr-1"></i> <span>1 Comment</span>
                            //               </a>
                            chartdata.addRows([[{
                                v: id,
                                f: html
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
                    $("#orgChart").contentZoomSlider({
                        toolContainer: ".zoom-tool-bar"
                    });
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
                            id: organizationalChart
                        }).done(function () {
                            abp.event.trigger('app.createOrEditOrganizationalChartModalSaved');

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