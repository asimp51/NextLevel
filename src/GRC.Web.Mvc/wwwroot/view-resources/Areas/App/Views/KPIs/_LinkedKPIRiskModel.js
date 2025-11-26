
(function ($) {
    app.modals.OpenKRIModal = function () {
        var _$kpIsTable = $('#KPIsTable');
		var _kpIsService = abp.services.app.kPIs;
		var _kpiRisksService = abp.services.app.kPIRisks;

        var link;
        var dataTable;
        debugger;
        var _modalManager;
        this.init = function (modalManager) {
           
            _modalManager = modalManager;
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
			debugger;
			var rows_selected = [];
			var detailRows = [];
            //if (dataTable)
            //    dataTable.destroy();
             dataTable = _$kpIsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: false,
                bFilter: false,

                //ajax: function (data, callback, settings) {
                //    debugger

                //    var filter = { filter: clType  };
                //    filter.maxResultCount = data.length;
                //    filter.skipCount = data.start;
                //    abp.ui.setBusy(_$checklistDetailsTable);
                //    _checklistDetailsService.getAll(filter).done(function (result) {
                //        callback({
                //            recordsTotal: result.totalCount,
                //            recordsFiltered: result.totalCount,
                //            data: result.items
                //        });
                //    }).always(function () {
                //        abp.ui.clearBusy(_$checklistDetailsTable);
                //    });

                //},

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
					$(nRow).attr('id', "kpi" + aData.kpi.id);
				},
				'rowCallback': function (nRow, aData, iDataIndex) {
					// Get row ID
					var rowId = aData.kpi.id;
					// If row ID is in the list of selected row IDs
					if ($.inArray(rowId, rows_selected) !== -1) {
						$(nRow).find('input[type="checkbox"]').prop('checked', true);
						$(nRow).addClass('selected');
					}
				},
                columnDefs: [{
                    targets: 0,
					'width': '1%',
					'searchable': false,
					'orderable': false,
					'className': 'dt-body-center',
					'render': function (data, type, full, meta) {
						return "<input id=" + full.kpi.id + " name=" + full.kpi.id + "  type='checkbox'>";
					}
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
						targets: 4,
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
						targets: 8,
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
						targets: 9,
						data: "kpi.creationTime",
						render: function (creationTime) {
							return moment.utc(creationTime).local().format('L');

							//return moment(creationTime).format('L LT');
						}
					},
					{
						targets: 10,
						data: "categoryName",
						name: "kPICategoryFk.name",
					},

                ],
                order: [[1, 'asc']],
                //columnDefs: [
                //    {
                //        width: 120,
                //        targets: 0,
                //        data: null,
                //        orderable: false,
                //        autoWidth: false,
                //        defaultContent: '',
                //        rowAction: {
                //            cssClass: 'checkbox',
                //            text: '<input type="checkbox" name="Checkboxes4">',
                //            items: [
                //                {
                //                    text: app.localize('View'),
                //                    action: function (data) {
                //                        window.location = "/App/ChecklistDetails/ViewChecklistDetail/" + data.record.checklistDetail.id;
                //                    }
                //                },
                //               ]
                //        }
                //    },
                //    {
                //        targets: 1,
                //        data: "checklistDetail.checklistName",
                //        name: "checklistName"
                //    },
                //]
            });

			$('#KPIsTable tbody').on('click', 'input[type="checkbox"]', function (e) {
				debugger;
				var $row = $(this).closest('tr');
				// Get row data
				var data = dataTable.row($row).data();

				// Get row ID
				var rowId = data.kpi.id;

				// Determine whether row ID is in the list of selected row IDs
				var index = $.inArray(rowId, rows_selected);

				// If checkbox is checked and row ID is not in list of selected row IDs
				if (this.checked && index === -1) {
					rows_selected.push(rowId);

					// Otherwise, if checkbox is not checked and row ID is in list of selected row IDs
				}
				else if (!this.checked && index !== -1) {
					rows_selected.splice(index, 1);
				}
				else if (this.checked && index >= 0) {
					rows_selected.splice(index, 1);
					$row.attr("checked", false);
				}
				if (this.checked) {
					$row.addClass('selected');
				} else {
					$row.removeClass('selected');
				}

				//populate Destination grid
				//  InventoryStockDestination(rows_selected)
				// Update state of "Select all" control
				updateDataTableSelectAllCtrl(dataTable);

				// Prevent click event from propagating to parent
				e.stopPropagation();
			});
			// Handle click on table cells with checkboxes
			$('#KPIsTable').on('click', 'tbody td, thead th:first-child', function (e) {
				$(this).parent().find('input[type="checkbox"]').trigger('click');
			});

			// Handle click on "Select all" control
			$('thead input[name="select_all"]', dataTable.table().container()).on('click', function (e) {
				if (this.checked) {
					$('#KPIsTable tbody input[type="checkbox"]:not(:checked)').trigger('click');
				} else {
					$('#KPIsTable tbody input[type="checkbox"]:checked').trigger('click');
				}

				// Prevent click event from propagating to parent
				e.stopPropagation();
			});

			// Handle table draw event
			dataTable.on('draw', function () {
				// Update state of "Select all" control
				updateDataTableSelectAllCtrl(dataTable);
			});





			// Updates "Select all" control in a data table


			modal.find(':button:contains("Save")').click(function () {
				debugger;
				RiskId = modal.find("#kRiskId").val();
				var IdsObj = rows_selected;

				abp.ui.setBusy();
				_kpiRisksService.createOrEdit({
					RiskId: RiskId,
					KPIIds: IdsObj
				}).done(function () {
					abp.notify.info(app.localize('SavedSuccessfully'));
					_modalManager.close();

					abp.event.trigger('app.createOrEditKPIlist' + RiskId);

					
				}).always(function () {
					abp.ui.clearBusy();
				});
            });
        };


		function updateDataTableSelectAllCtrl(table) {
			var $table = table.table().node();
			var $chkbox_all = $('tbody input[type="checkbox"]', $table);
			var $chkbox_checked = $('tbody input[type="checkbox"]:checked', $table);
			var chkbox_select_all = $('thead input[name="select_all"]', $table).get(0);

			// If none of the checkboxes are checked
			if ($chkbox_checked.length === 0) {
				chkbox_select_all.checked = false;
				if ('indeterminate' in chkbox_select_all) {
					chkbox_select_all.indeterminate = false;
				}

				// If all of the checkboxes are checked
			} else if ($chkbox_checked.length === $chkbox_all.length) {
				chkbox_select_all.checked = true;
				if ('indeterminate' in chkbox_select_all) {
					chkbox_select_all.indeterminate = false;
				}

				// If some of the checkboxes are checked
			} else {
				chkbox_select_all.checked = true;
				if ('indeterminate' in chkbox_select_all) {
					chkbox_select_all.indeterminate = true;
				}
			}
		}

        //$(document).keypress(function (e) {
        //    auditPlanId = modal.find("#auditPlanId").val();
        //    var clType = modal.find("#clType").val();
        //    if (clType == "1") {
        //        link = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;
        //    }
        //    else {
        //        link = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;

        //    }
        //    checklistId = modal.find("input[name='chkName']:checked").val();
        //    if (e.keyCode == 13) {
        //        //  $(':button:contains("Save")').click();
        //        window.location = link;
        //        //  $('.SelectAuditPlanChecklist').close()
        //    }
        //});



      
      
     
     
        
     
    };
})(jQuery);