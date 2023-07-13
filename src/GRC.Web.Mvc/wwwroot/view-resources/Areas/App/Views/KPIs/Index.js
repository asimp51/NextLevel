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

        var dataTable = _$kpIsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,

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
            dom:
                /*	--- Layout Structure 
                    --- Options
                    l	-	length changing input control
                    f	-	filtering input
                    t	-	The table!
                    i	-	Table information summary
                    p	-	pagination control
                    r	-	processing display element
                    B	-	buttons
                    R	-	ColReorder
                    S	-	Select

                    --- Markup
                    < and >				- div element
                    <"class" and >		- div with a class
                    <"#id" and >		- div with an ID
                    <"#id.class" and >	- div with an ID and a class

                    --- Further reading
                    https://datatables.net/reference/option/dom
                    --------------------------------------
                 */
                "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
                "<'row'<'col-sm-12'tr>>" +
                "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            buttons: [
                //{
                //    text: app.localize('CreateNewDocument'),
                //    titleAttr: app.localize('CreateNewDocument'),
                //    className: 'btn btn-success btn-sm mr-1 create'
                //},
                {
                    extend: 'colvis',
                    text: 'Column Visibility',
                    titleAttr: 'Col visibility',
                    className: 'btn-outline-default'
                },
                {
                    extend: 'pdfHtml5',
                    text: 'PDF',
                    titleAttr: 'Generate PDF',
                    className: 'btn-outline-danger btn-sm mr-1'
                },
                {
                    extend: 'excelHtml5',
                    text: 'Excel',
                    titleAttr: 'Generate Excel',
                    className: 'btn-outline-success btn-sm mr-1'
                },
                //{
                //    extend: 'csvHtml5',
                //    text: 'CSV',
                //    titleAttr: 'Generate CSV',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                //{
                //    extend: 'copyHtml5',
                //    text: 'Copy',
                //    titleAttr: 'Copy to clipboard',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                {
                    extend: 'print',
                    text: 'Print',
                    titleAttr: 'Print Table',
                    className: 'btn-outline-primary btn-sm'
                }

            ],

            //rowGroup: {
            //    // Uses the 'row group' plugin
            //    dataSrc: "objectiveLevelLevelName",
            //    startRender: function (rows, group) {
            //        var collapsed = !!collapsedGroups[group];

            //        rows.nodes().each(function (r) {
            //            r.style.display = 'none';
            //            if (collapsed) {
            //                r.style.display = '';
            //            }
            //        });

            //        // Add category name to the <tr>. NOTE: Hardcoded colspan
            //        return $('<tr/>')
            //            .append('<td colspan="8">' + group + ' (' + rows.count() + ')</td>')
            //            .attr('data-name', group)
            //            .toggleClass('collapsed', collapsed);
            //    }
            //},
            columnDefs: [

                {
                    //   width: 120,
                    targets: 12,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //			{
                            //                  text: app.localize('View'),
                            //                iconStyle: 'far fa-eye mr-2',
                            //              action: function (data) {
                            //                _viewKPIModal.open({ id: data.record.kpi.id });
                            //          }
                            //  },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.kpi.id });
                                }
                            },
                            {
                                text: app.localize('History'),
                                iconStyle: 'fas fa-history mr-2',
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.kpi.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteKPI(data.record.kpi);
                                }
                            }]
                    }
                },
                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''


                },

                {
                    targets: 1,
                    data: "kpi.kpiName",
                    name: "kpiName"
                },
                {
                    targets: 2,
                    data: "kpi.description",
                    name: "description"
                },
                {
                    targets: 3,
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
                                'title': 'Fortnightly',
                                'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            4:
                            {
                                'title': 'Monthly',
                                'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },




                        };

                        return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                    }
                },
                {
                    targets: 4,
                    data: "kpi.metric",
                    name: "metric",
                    render: (data, type, row, meta) => {
                        debugger;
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
                                'title': '€',
                                //	'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            4:
                            {
                                'title': '£',
                                //	'class': 'label kt-badge kt-badge--info kt-badge--inline'
                            },
                            5:
                            {
                                'title': '¥',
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
                        if (typeof Metric[data] === 'Other') {
                            return row.kpi.metricName;
                        }
                        return '<span class="' + Metric[data].class + '">' + Metric[data].title + '</span>';
                    }
                },
                {
                    targets: 5,
                    data: "kpi.visualization",
                    name: "visualization",
                    render: (data, type, row, meta) => {
                        var Type = {
                            1:
                            {
                                'title': 'Growing',
                                //	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                            },
                            2:
                            {
                                'title': 'Horizontal',
                                //	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                            },


                        };

                        return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                    }
                },
                {
                    targets: 6,
                    data: "kpi.startValue",
                    name: "startValue"
                },
                {
                    targets: 7,
                    data: "kpi.targetValue",
                    name: "targetValue"
                },

                {
                    targets: 8,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 9,
                    data: "userName3",
                    name: "userName3",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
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
                },
                {
                    targets: 10,
                    data: "userName3",
                    name: "userName3",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.kpi.creatorUserId;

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
                },
                {
                    targets: 11,
                    data: "kpi.creationTime",
                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L');

                        //return moment(creationTime).format('L LT');
                    }
                },
            ]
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

        function deleteKPI(kpi) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpIsService.delete({
                            id: kpi.id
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
        $(document).on("onfocusout", "#currentValue", function (e) {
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



    });
})();
