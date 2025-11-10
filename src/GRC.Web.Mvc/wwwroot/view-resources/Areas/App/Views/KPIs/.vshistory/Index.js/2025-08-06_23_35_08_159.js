ï»¿(function () {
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

                    $('#AuditReportScroll').slimScroll(
                        {
                            position: 'right',
                            height: '500px',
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
            pageLength: 20,
            order: [[9, 'asc']],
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
                        .append('<td colspan="10" style="font-weight:700;color:#000">' + (group == "" ? "No Category" : group) + ' (' + rows.count() + ')</td>')
                        .attr('data-name', group)
                        .toggleClass('collapsed', collapsed);
                }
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
                    targets: 10,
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
                    //                 rowAction: {
                    //                    cssClass: '',
                    //                     text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                    //                     items: [
                    ////			{
                    //           //                  text: app.localize('View'),
                    //             //                iconStyle: 'far fa-eye mr-2',
                    //               //              action: function (data) {
                    //                 //                _viewKPIModal.open({ id: data.record.kpi.id });
                    //                   //          }
                    //                   //  },
                    //			{
                    //                         text: app.localize('Edit'),
                    //                         iconStyle: 'far fa-edit mr-2',
                    //                         visible: function () {
                    //                             return _permissions.edit;
                    //                         },
                    //                         action: function (data) {
                    //                         _createOrEditModal.open({ id: data.record.kpi.id });                                
                    //                         }
                    //                     },
                    //   //                  {
                    //   //                      text: app.localize('History'),
                    //   //                      iconStyle: 'fas fa-history mr-2',
                    //   //                      visible: function () {
                    //   //                          return entityHistoryIsEnabled();
                    //   //                      },
                    //   //                      action: function (data) {
                    //   //                          _entityTypeHistoryModal.open({
                    //   //                              entityTypeFullName: _entityTypeFullName,
                    //   //                              entityId: data.record.kpi.id
                    //   //                          });
                    //   //                      }
                    //			//}, 
                    //			{
                    //                         text: app.localize('Delete'),
                    //                         iconStyle: 'far fa-trash-alt mr-2',
                    //                         visible: function () {
                    //                             return _permissions.delete;
                    //                         },
                    //                         action: function (data) {
                    //                             deleteKPI(data.record.kpi);
                    //                         }
                    //                     }]
                    //                 }
                },
                //   {
                //    'targets': 0,
                //    "class": 'details-control',
                //    "orderable": false,
                //    "data": null,
                //    "defaultContent": ''


                //},

                {
                    targets: 0,
                    data: "kpi.kpiName",
                    name: "kpiName"
                },
                {
                    targets: 1,
                    data: "kpi.description",
                    name: "description"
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
                //{
                //	targets: 4,
                //	 data: "kpi.visualization",
                //	 name: "visualization"   ,
                //                    	render: (data, type, row, meta) => {
                //		var Type = {
                //			1:
                //			{
                //				'title': 'Growing',
                //			//	'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                //			},
                //			2:
                //			{
                //				'title': 'Horizontal',
                //			//	'class': 'label kt-badge kt-badge--success kt-badge--inline'
                //			},


                //		};

                //		return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                //	}
                //},
                //{
                //	targets: 5,
                //	 data: "kpi.startValue",
                //	 name: "startValue"   
                //},
                {
                    targets: 4,
                    data: "kpi.targetValue",
                    name: "targetValue"
                },

                {
                    targets: 5,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 6,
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
                {
                    targets: 7,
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
                    targets: 8,
                    data: "kpi.creationTime",
                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L');

                        //return moment(creationTime).format('L LT');
                    }
                },
                {
                    targets: 9,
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

        // Recalculate All KPIs button handler
        $('#RecalculateAllKPIsButton').click(function () {
            abp.message.confirm(
                'This will recalculate all KPI values and may take several minutes. Do you want to continue?',
                'Recalculate All KPIs',
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy('#RecalculateAllKPIsButton');
                        
                        $.post('/App/KPIs/TriggerKPIRecalculation', { 
                            forceRecalculation: true 
                        })
                        .done(function(response) {
                            if(response.success) {
                                abp.notify.success('KPI recalculation job has been queued successfully. Job ID: ' + response.jobId);
                                // Optional: Refresh the KPI table after a delay
                                setTimeout(function() {
                                    dataTable.ajax.reload();
                                }, 3000);
                            } else {
                                abp.notify.error(response.message || 'Failed to trigger KPI recalculation');
                            }
                        })
                        .fail(function() {
                            abp.notify.error('An error occurred while triggering KPI recalculation');
                        })
                        .always(function() {
                            abp.ui.clearBusy('#RecalculateAllKPIsButton');
                        });
                    }
                }
            );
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
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Objectives/GetStatsVC',
                    dataType: "html",
                    //  data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#js_pill_border_icon-14").html("");
                        $("#js_pill_border_icon-14").html(data);
                        // activate Nestable for list 1



                    },
                    error: function (data) {

                    },
                });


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


    });
})();
