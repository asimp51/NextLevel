(function () {
    $(function () {

        var _$kpIsTable = $('#KPIsTable');
        var _kpIsService = abp.services.app.kPIs;
        var _entityTypeFullName = 'GRC.KPIManagement.KPI';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.KPIs.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.KPIs.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.KPIs.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditKPIModal'
        });



        var _createOrEditAIModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/GenerateKPIAIModal',
            //     scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_CreateOrEditModal.js',
            modalClass: 'CreateAIKPIModal'
        });

        $(document).on("click", '#GenerateKPIButton', function () {
            debugger
            _createOrEditAIModal.open();
        });
        $(document).on("click", '.button-cancel', function () {
            debugger
            $("#search").show();
            $("#loading").hide();
            $("#result").hide();
        });
        $(document).on("click", '.button-save', function () {
            debugger
            //$("#search").show();
            //$("#loading").hide();
            //$("#result").hide();
            debugger
            const checkedKPIs = getCheckedKPIs();

            if (checkedKPIs.length === 0) {
                alert('Please select at least one KPI');
                return;
            }

            //  _modalManager.setBusy(true);
            _kpIsService.addKpis(
                checkedKPIs
            ).done(function () {
                abp.notify.success(app.localize('SavedSuccessfully'));
                _createOrEditAIModal.close();
                getKPIs();
                abp.event.trigger('app.createOrEditKPIModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });

        });


        $(document).on("click", '.generate,.suggestion', function (e) {
            debugger;
            e.stopImmediatePropagation();
            $("#search").hide();
            $("#loading").show();

            var value = $(this).hasClass('generate')
                ? $('input[name="query"]').val()
                : $(this).text().trim();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/KPIs/GetKPIAIModal',
                dataType: "html",
                data: { Kpi: value },
                async: true,
                success: function (response) {
                    debugger
                    const cleanHtml = parseHtmlResponse(response);

                    $("#loading").hide();
                    $("#result").show();
                    $("#kpilist").html("");
                    $("#kpilist").html(cleanHtml);

                    $('#kpilist').slimScroll(
                        {
                            position: 'right',
                            height: '300px',
                            railVisible: true,
                            alwaysVisible: false,
                            //    start:'bottom'
                        });

                    //$('.panel').each(function () {
                    //    const panelId = $(this).attr('id');
                    //    const title = $(this).find('h2').text().trim();
                    //    // ... other processing
                    //});





                },
                error: function (data) {

                },
            });
        });


        function parseHtmlResponse(response) {
            try {
                // Parse the JSON response
                const jsonData = typeof response === 'string' ? JSON.parse(response) : response;

                // Extract the result string containing the HTML
                const resultString = jsonData.result;

                // Find the HTML content between ```html and ``` markers
                const htmlMatch = resultString.match(/```html([\s\S]*?)```/);

                if (htmlMatch && htmlMatch[1]) {
                    // Get the matched HTML content
                    const htmlContent = htmlMatch[1].trim();

                    // Return the clean HTML
                    return htmlContent;
                } else {
                    // Fallback: if no markers found, try to extract just the divs
                    const divsMatch = resultString.match(/(<div[\s\S]*<\/div>)/);
                    return divsMatch ? divsMatch[0] : 'No HTML content found';
                }
            } catch (e) {
                console.error('Error parsing response:', e);
                return '';
            }
        }


        var _viewKPIModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/ViewkpiModal',
            modalClass: 'ViewKPIModal'
        });

        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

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

        var collapsedGroups = {};

        var dataTable = _$kpIsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,
            pageLength: 15,
            order: [[8, 'asc']],
            listAction: {
                ajaxFunction: _kpIsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#KPIsTableFilter').val(),
                        kPINameFilter: $('#KPINameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minFrequencyFilter: $('#MinFrequencyFilterId').val(),
                        maxFrequencyFilter: $('#MaxFrequencyFilterId').val(),
                        minMetricFilter: $('#MinMetricFilterId').val(),
                        maxMetricFilter: $('#MaxMetricFilterId').val(),
                        minVisualizationFilter: $('#MinVisualizationFilterId').val(),
                        maxVisualizationFilter: $('#MaxVisualizationFilterId').val(),
                        minStartValueFilter: $('#MinStartValueFilterId').val(),
                        maxStartValueFilter: $('#MaxStartValueFilterId').val(),
                        minTargetValueFilter: $('#MinTargetValueFilterId').val(),
                        maxTargetValueFilter: $('#MaxTargetValueFilterId').val(),
                        minThresholdsStartFilter: $('#MinThresholdsStartFilterId').val(),
                        maxThresholdsStartFilter: $('#MaxThresholdsStartFilterId').val(),
                        minThresholdsEndFilter: $('#MinThresholdsEndFilterId').val(),
                        maxThresholdsEndFilter: $('#MaxThresholdsEndFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                    };
                }
            },
            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Kp" + aData.kpi.id);
            },
            rowGroup: {
                // Uses the 'row group' plugin
                dataSrc: "categoryName",
                startRender: function (rows, group) {
                    var collapsed = !!collapsedGroups[group];
                    rows.nodes().each(function (r) {
                        r.style.display = collapsed ? 'none' : '';

                        //r.style.display = 'none';
                        //if (collapsed) {
                        //    r.style.display = '';
                        //}
                    });

                    // Add category name to the <tr>. NOTE: Hardcoded colspan
                    return $('<tr/>')
                        .append('<td colspan="9" style="font-weight:700;color:#000">' + (group == "" ? "No Category" : group) + ' (' + rows.count() + ')</td>')
                        .attr('data-name', group)
                        .toggleClass('collapsed', collapsed);
                }
            },


            columnDefs: [

                {
                    //   width: 120,
                    targets: 9,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    render: function (data, type, full, meta) {
                        return '\
                	<div class="input-group-append">\
                                           <ul class="dropdown-menu">\
                                       <li display="'+ _permissions.edit + '"><a id="' + full.kpi.id + '" class="EditKPIButton"><i class="fas fa-edit pr-2"></i>' + app.localize('Edit') + '</a></li>\
                                         <li display="'+ _permissions.delete + '"><a  class="deleteKPI" id=' + full.kpi.id + '><i class="fas fa-trash-alt pr-2"></i>' + app.localize('Delete') + '</a></li>\
                                        </ul >\
                                    <button class="btn1 btn-xs dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="false" aria-expanded="false">\
                                    <i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>\
                                       </button></div >\
                ';
                    },
                },


                {
                    targets: 0,
                    data: "kpi.kpiName",
                    name: "kpiName"
                },
                {
                    targets: 1,
                    data: "kpi.formula",
                    name: "formula",
                    render: function (formula) {
                        if (formula)
                            return '<span title="Calculated KPI"><i class="fas fa-calculator-alt"></i></span> ';
                        else
                            return '<span title="Granular KPIs allow users to contribute their own values towards the total"><i class="fas fa-user-circle"></i></span>'
                    }
                },
                {
                    targets: 2,
                    data: "kpi.frequency",
                    name: "frequency",
                    render: (data, type, row, meta) => {
                        var Type = {
                            1:
                            {
                                'title': 'Daily',
                                'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            2:
                            {
                                'title': 'Weekly',
                                'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            3:
                            {
                                'title': 'Monthly',
                                'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            4:
                            {
                                'title': 'Quarterly',
                                'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            5:
                            {
                                'title': 'Yearly',
                                'class': 'label kt-badge kt-badge--dark kt-badge--inline'
                            },



                        };

                        return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                    }
                },
                {
                    targets: 3,
                    data: "kpi.metric",
                    name: "metric",
                    render: (data, type, row, meta) => {
                        var Metric = {
                            1:
                            {
                                'title': '%',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            2:
                            {
                                'title': '$',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            3:
                            {
                                'title': 'â‚¬',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            4:
                            {
                                'title': 'Â£',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            5:
                            {
                                'title': 'Â¥',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            6:
                            {
                                'title': 'USD',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            7:
                            {
                                'title': 'EUR',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            8:
                            {
                                'title': 'GBP',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            9:
                            {
                                'title': 'dollars',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            10:
                            {
                                'title': 'euros',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            11:
                            {
                                'title': 'pounds',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            12:
                            {
                                'title': 'answers',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            13:
                            {
                                'title': 'articles',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            14:
                            {
                                'title': 'clients',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            15:
                            {
                                'title': 'items',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            16:
                            {
                                'title': 'meetings#',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            17:
                            {
                                'title': 'NPS',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            18:
                            {
                                'title': 'people',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            19:
                            {
                                'title': 'persons',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            20:
                            {
                                'title': 'posts',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            21:
                            {
                                'title': 'projects',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            22:
                            {
                                'title': 'signups',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            23:
                            {
                                'title': 'trials',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            24:
                            {
                                'title': 'visitors',
                                //'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            25:
                            {
                                'title': 'Other',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },

                        }
                        if (typeof Metric[data] === 'undefined') {
                            return data;
                        }
                        else if (Metric[data].title == "Other") {
                            return row.kpi.metricName;
                        }
                        return '<span class="' + Metric[data].class + '">' + Metric[data].title + '</span>';
                    }
                },
                {
                    targets: 4,
                    data: "kpi.direction",
                    name: "direction",
                    render: (data, type, row, meta) => {
                        var Type = {
                            1:
                            {
                                'title': 'Up',
                                'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            2:
                            {
                                'title': 'Down',
                                'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },
                            3:
                            {
                                'title': 'None',
                                'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },




                        };
                        if (typeof Type[data] === 'undefined') {
                            return data;
                        }
                        return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                    }
                },
                {
                    targets: 5,
                    data: "kpi.targetValue",
                    name: "targetValue"
                },

                {
                    targets: 6,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 7,
                    data: "userName3",
                    name: "userName3",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        if (row.kpi.assignedTo == null) {
                            var profilePicture = "/Profile/GetFriendProfilePicture";
                            if (profilePicture) {
                                var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                                var $img = $("<img/>")
                                    .addClass("profile-image-sm rounded-circle mr-2")
                                    .attr("src", profilePicture);

                                $link.append($img);
                                $container.append($link);
                            }

                            $container.append(userName2);
                            return $container[0].outerHTML;
                        }
                        else {
                            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.kpi.assignedTo;

                            if (profilePicture) {
                                var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                                var $img = $("<img/>")
                                    .addClass("profile-image-sm rounded-circle mr-2")
                                    .attr("src", profilePicture);

                                $link.append($img);
                                $container.append($link);
                            }

                            $container.append(userName2);
                            return $container[0].outerHTML;
                        }

                    }
                },
                //                	{
                //	targets: 7,
                //	data: "userName3",
                //	name: "userName3",
                //	render: function (userName2, type, row, meta) {
                //		var $container = $("<span/>");
                //		var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.kpi.creatorUserId;

                //		if (profilePicture) {
                //			var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                //			var $img = $("<img/>")
                //				.addClass("profile-image-sm rounded-circle mr-2")
                //				.attr("src", profilePicture);

                //			$link.append($img);
                //			$container.append($link);
                //		}

                //		$container.append(userName2);
                //		return $container[0].outerHTML;
                //	}
                //},
                //{
                //	targets: 8,
                //	data: "kpi.creationTime",
                //	render: function (creationTime) {
                //		return moment.utc(creationTime).local().format('L');

                //		//return moment(creationTime).format('L LT');
                //	}
                //            },
                {
                    targets: 8,
                    data: "categoryName",
                    name: "kPICategoryFk.name",
                    visible: false
                },
            ]
        });
        $('#KPIsTable tbody').on('click', 'tr.dtrg-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });
        $("#edit").click(function () {
            var text = $("label").text();
            $("label").replaceWith("<input value='" + text + "' />");
        });

        $("#save").click(function () {
            var text = $("input ").val();
            $("input ").replaceWith("<label>" + text + "</label>");
        });

        function getKPIs() {
            dataTable.ajax.reload();
        }

        $(document).on("click", '.deleteKPI', function () {
            debugger
            deleteKPI(this.id)
        });
        function deleteKPI(kpi) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpIsService.delete({
                            id: kpi
                        }).done(function () {
                            getKPIs(true);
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

        $('#CreateNewKPIButton').click(function () {
            _createOrEditModal.open();
        });
        $(document).on("click", '.EditKPIButton', function () {
            debugger
            _createOrEditModal.open({ id: this.id });
        });

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab

            if (target == "#js_pill_border_icon-12") {
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/KPIs/GetAllKPI',
                    dataType: "html",
                    //  data: { RiskId: id },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#Board").html("");
                        $("#Board").html(data);
                        // record= data;


                    },
                    error: function (data) {

                    },
                });


            }

            if (target == "#js_pill_border_icon-13") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/KPIs/GetDashboard',
                    dataType: "html",
                    //  data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#DashBoard").html("");
                        $("#DashBoard").html(data);
                        // activate Nestable for list 1

                        //$('.dd').on('change', function () {
                        //    return false;
                        //});





                    },
                    error: function (data) {

                    },
                });


            }

            if (target == "#js_pill_border_icon-14") {
                // Initialize KPI Reports module
                if (typeof KPIReports !== 'undefined' && typeof KPIReports.init === 'function') {
                    // Initialize only once
                    if (!$('#ReportKPISelector').data('initialized')) {
                        KPIReports.init();
                        $('#ReportKPISelector').data('initialized', true);
                    }
                } else {
                    console.warn('KPIReports module not loaded yet');
                }
            }

            if (target == "#js_pill_border_icon-15") {
                if (!$('#ChartTestView').data('loaded')) {
                    abp.ui.setBusy();
                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/KPIs/GetChartTest',
                        dataType: "html",
                        success: function (data) {
                            abp.ui.clearBusy();
                            $("#ChartTestView").html(data);
                            $('#ChartTestView').data('loaded', true);
                            if (typeof ChartTest !== 'undefined') {
                                ChartTest.init();
                            }
                        },
                        error: function (xhr, status, error) {
                            abp.ui.clearBusy();
                            console.error('GetChartTest error:', status, error, xhr.responseText);
                            abp.notify.error('Failed to load Chart Test: ' + error);
                        }
                    });
                }
            }

        });

        // ========================================
        // SignalR Real-time KPI Updates
        // ========================================
        abp.event.on('app.kpi.updated', function (kpiId, data) {
            // Refresh the KPI DataTable
            if ($.fn.dataTable.isDataTable('#KPIsTable')) {
                $('#KPIsTable').DataTable().ajax.reload(null, false);
            }
        });

        abp.event.on('app.kpi.alert', function (alertData) {
            if (alertData && alertData.Message) {
                abp.notify.warn(alertData.Message);
            }
        });

        abp.event.on('app.kpi.dashboardUpdate', function (data) {
            if (data && data.Data && data.Data.Status === 'InProgress') {
                abp.notify.info(app.localize('KPICalculation') + ': ' + data.Data.Percentage + '%');
            }
        });

        $('#ExportToExcelButton').click(function () {
            _kpIsService
                .getKPIsToExcel({
                    filter: $('#KPIsTableFilter').val(),
                    kPINameFilter: $('#KPINameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minFrequencyFilter: $('#MinFrequencyFilterId').val(),
                    maxFrequencyFilter: $('#MaxFrequencyFilterId').val(),
                    minMetricFilter: $('#MinMetricFilterId').val(),
                    maxMetricFilter: $('#MaxMetricFilterId').val(),
                    minVisualizationFilter: $('#MinVisualizationFilterId').val(),
                    maxVisualizationFilter: $('#MaxVisualizationFilterId').val(),
                    minStartValueFilter: $('#MinStartValueFilterId').val(),
                    maxStartValueFilter: $('#MaxStartValueFilterId').val(),
                    minTargetValueFilter: $('#MinTargetValueFilterId').val(),
                    maxTargetValueFilter: $('#MaxTargetValueFilterId').val(),
                    minThresholdsStartFilter: $('#MinThresholdsStartFilterId').val(),
                    maxThresholdsStartFilter: $('#MaxThresholdsStartFilterId').val(),
                    minThresholdsEndFilter: $('#MinThresholdsEndFilterId').val(),
                    maxThresholdsEndFilter: $('#MaxThresholdsEndFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.UpdateKPIEntry', function () {
            UpdateKPIEntry();
        });
        function UpdateKPIEntry() {
            abp.ui.setBusy();
            debugger;
            _kpIsService.updateKPIEntry({
                KPIId: $("#OpenKPIId").val(),
                DataValue: $("#currentValue").text()

            }).done(function () {

                abp.notify.success(app.localize('SavedSuccessfully'));

            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        $('#KPIsTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        $('#KPIsTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                if (dataTable.row('.shown').length) {
                    $('.details-control', dataTable.row('.shown').node()).click();
                }

                row.child(format(row.data())).show();
                tr.addClass('shown');

            }
        });

        $(document).on('click', '.editdata', function () {
            var Id = $(this).attr("data-id");

            _createOrEditObjective.open({ id: Id })
        });



        function format(rowData) {
            var id = rowData.kpi.id;
            $("#OpenKPIId").val(id)
            abp.ui.setBusy();

            var div = $('<div/>')
                .addClass('loading')
                .addClass('mt-6')
                .attr("id", "div" + id)
                .text('Loading...');
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/KPIs/GetKpi',
                dataType: "html",
                data: { id: id },
                async: false,
                success: function (data) {
                    debugger
                    div.html(data).removeClass('loading');
                    abp.ui.clearBusy();


                },
                error: function (data) {

                },
            });
            return div;

        }


        $(document).on("keypress", "#currentValue", function (e) {
            if (isNaN(String.fromCharCode(e.which))) e.preventDefault();

        });
        $(document).on("focusout", "#currentValue", function (e) {
            abp.event.trigger('app.UpdateKPIEntry');

        });
        abp.event.on('app.createOrEditKPIModalSaved', function () {
            getKPIs();
        });

        $('#GetKPIsButton').click(function (e) {
            e.preventDefault();
            getKPIs();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getKPIs();
            }
        });

        function getFrequencyValue(frequencyText) {
            const frequencyMap = {
                'Daily': 1,
                'Weekly': 2,
                'Monthly': 3,
                'Quarterly': 4,
                'Yearly': 5
            };
            return frequencyMap[frequencyText.trim()] || 3; // Default to Monthly if not found
        }


        function getCheckedKPIs() {
            const kpis = [];

            $('.panel').each(function () {
                const $panel = $(this);
                const $checkbox = $panel.find('input[name="kpi.IsSelected"]');

                if ($checkbox.is(':checked')) {
                    const rawKpiName = $panel.find('.panel-hdr h2').text();
                    const kpiName = cleanKpiName(rawKpiName); // Clean the name
                    const description = $panel.find('.panel-tag').text().trim();
                    const frequencyText = $panel.find('.badge1').text().trim();
                    const frequency = getFrequencyValue(frequencyText);

                    kpis.push({
                        KPIName: kpiName,
                        description: description,
                        frequency: frequency
                    });
                }
            });

            return kpis;
        }



        // Function to clean KPI name by removing numbered prefixes
        function cleanKpiName(name) {
            // Remove patterns like "1. ", "2. " etc. from the beginning
            return name.replace(/^\d+\.\s*/, '').trim();
        }


        //function days(current) {
        //    var week = new Array();
        //    // Starting Monday not Sunday 
        //    var first = ((current.getDate() - current.getDay()) + 1);
        //    for (var i = 0; i < 7; i++) {
        //        week.push(
        //            new Date(current.setDate(first++))
        //        );
        //    }
        //    return week;
        //}

        //var input = new Date(2023, 7, 24);
        //console.log('input: %s', input);

        //var result = days(input);
        //console.log(result.map(d => d.toString()));

        // ========================================
        // PRIORITY 3: Real-time Progress Indicator
        // ========================================

        // Initialize SignalR connection for real-time KPI updates
        function initializeKPISignalR() {
            if (typeof abp.signalr === 'undefined') {
                console.warn('SignalR not available');
                return;
            }

            // Connect to KPI Hub
            var connection = new signalR.HubConnectionBuilder()
                .withUrl("/signalr-hub")
                .configureLogging(signalR.LogLevel.Information)
                .build();

            // Handle KPI Calculation Progress updates
            connection.on("DashboardUpdate", function (data) {
                if (data.Type === "KPICalculationProgress") {
                    updateProgressIndicator(data.Data);
                }
            });

            // Handle individual KPI updates
            connection.on("UpdateKPI", function (kpiId, kpiData) {
                console.log('KPI Updated:', kpiId, kpiData);
                // Refresh datatable row if needed
                if (_$kpIsTable && _$kpIsTable.DataTable) {
                    _$kpIsTable.DataTable().ajax.reload(null, false);
                }
            });

            // Start connection
            connection.start()
                .then(function () {
                    console.log('Connected to KPI Hub');
                    // Join dashboard group
                    connection.invoke("JoinDashboardGroup");
                })
                .catch(function (err) {
                    console.error('SignalR Connection Error:', err);
                });

            // Reconnect on disconnect
            connection.onclose(function () {
                console.log('SignalR disconnected. Reconnecting...');
                setTimeout(function () {
                    connection.start();
                }, 5000);
            });

            return connection;
        }

        // Update progress indicator UI
        function updateProgressIndicator(progressData) {
            var percentage = progressData.Percentage;
            var processed = progressData.Processed;
            var total = progressData.Total;
            var currentKPI = progressData.CurrentKPI;
            var status = progressData.Status;

            // Check if progress modal exists, if not create it
            if ($('#kpiProgressModal').length === 0) {
                createProgressModal();
            }

            // Update progress bar
            $('#kpiProgressBar')
                .css('width', percentage + '%')
                .attr('aria-valuenow', percentage)
                .text(percentage + '%');

            // Update status text
            $('#kpiProgressStatus').text(currentKPI);
            $('#kpiProgressCount').text(processed + ' / ' + total);

            // Show modal if not visible
            if (!$('#kpiProgressModal').hasClass('show')) {
                $('#kpiProgressModal').modal('show');
            }

            // Auto-hide on completion
            if (status === 'Completed') {
                setTimeout(function () {
                    $('#kpiProgressModal').modal('hide');
                    abp.notify.success('KPI recalculation completed successfully!');
                    // Refresh datatable
                    if (_$kpIsTable && _$kpIsTable.DataTable) {
                        _$kpIsTable.DataTable().ajax.reload();
                    }
                }, 2000);
            }
        }

        // Create progress modal HTML
        function createProgressModal() {
            var modalHtml = `
                <div class="modal fade" id="kpiProgressModal" tabindex="-1" role="dialog" data-backdrop="static" data-keyboard="false">
                    <div class="modal-dialog modal-dialog-centered" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title">KPI Calculation Progress</h5>
                            </div>
                            <div class="modal-body">
                                <div class="mb-3">
                                    <div class="progress" style="height: 25px;">
                                        <div id="kpiProgressBar" class="progress-bar progress-bar-striped progress-bar-animated"
                                             role="progressbar" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100" style="width: 0%">
                                            0%
                                        </div>
                                    </div>
                                </div>
                                <div class="text-center">
                                    <p class="mb-1"><strong id="kpiProgressStatus">Initializing...</strong></p>
                                    <p class="text-muted mb-0"><span id="kpiProgressCount">0 / 0</span> KPIs processed</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            $('body').append(modalHtml);
        }

        // Initialize SignalR on page load
        var kpiConnection = initializeKPISignalR();

        // Cleanup on page unload
        $(window).on('beforeunload', function () {
            if (kpiConnection) {
                kpiConnection.stop();
            }
        });

        // ========================================================================
        // IMPORT FUNCTIONALITY
        // ========================================================================

        // Import KPIs Modal
        var _importKPIsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/ImportKPIsModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_ImportKPIsModal.js',
            modalClass: 'ImportKPIsModal'
        });

        // Import KPI Entries Modal
        var _importKPIEntriesModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/ImportKPIEntriesModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_ImportKPIEntriesModal.js',
            modalClass: 'ImportKPIEntriesModal'
        });

        // Import KPIs Button Click
        $('#ImportKPIsButton').click(function () {
            _importKPIsModal.open();
        });

        // Import KPI Entries Button Click
        $('#ImportKPIEntriesButton').click(function () {
            _importKPIEntriesModal.open();
        });

        // Refresh table after import
        // Listen for import completion events
        abp.event.on('app.importKPIsCompleted', function () {
            getKPIs();
        });

        abp.event.on('app.importKPIEntriesCompleted', function () {
            getKPIs();
        });


    });
})();
