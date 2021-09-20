(function () {
    $(function () {

        var _$checklistDetailsTable = $('#ChecklistDetailsTable');
        var _checklistDetailsService = abp.services.app.checklistDetails;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistDetails.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistDetails.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistDetails.Delete')
        };



        var _viewChecklistDetailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistDetails/ViewchecklistDetailModal',
            modalClass: 'ViewChecklistDetailModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$checklistDetailsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            ajax: function (data, callback, settings) {
                debugger

                var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
                filter.maxResultCount = data.length;
                filter.skipCount = data.start;
                abp.ui.setBusy(_$checklistDetailsTable);
                _checklistDetailsService.getAll(filter).done(function (result) {
                    callback({
                        recordsTotal: result.totalCount,
                        recordsFiltered: result.totalCount,
                        data: result.items
                    });
                }).always(function () {
                    abp.ui.clearBusy(_$checklistDetailsTable);
                });

            },

            //listAction: {
            //    ajaxFunction: _checklistDetailsService.getAll,
            //    inputFilter: function () {
            //        return {
            //            filter: $('#ChecklistDetailsTableFilter').val(),
            //            checklistNameFilter: $('#ChecklistNameFilterId').val(),
            //            descriptionFilter: $('#DescriptionFilterId').val()
            //        };
            //    }
            //},
            headerCallback: function (t, a, l, s, e) {
                t.getElementsByTagName("th")[0].innerHTML = '\n                    <label class="checkbox checkbox-single">\n                        <input type="checkbox" value="" class="group-checkable"/>\n                        <span></span>\n                    </label>'
            },
            columnDefs: [{
                targets: 0,
                width: "30px",
                data: "checklistDetail.id",
                className: "dt-left",
                orderable: !1,
                render: function (t, a, l, s) {
                    debugger;
                    return '\n                        <label class="checkbox checkbox-single">\n                            <input name="chkName" type="checkbox" value="'+l.checklistDetail.id+'" class="checkable"/>\n                            <span></span>\n                        </label>'
                }
            },
                {
                    targets: 1,
                    data: "checklistDetail.checklistName",
                    name: "checklistName"
                },
                {
                    targets: 2,
                    data: "checklistDetail.description",
                    name: "description"
                },
            ],
            select: {
                style: 'os',
                selector: 'td:first-child'
            },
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

        function getChecklistDetails() {
            dataTable.ajax.reload();
        }
        var link;
        $(document).keypress(function (e) {
            auditPlanId = $("#auditPlanId").val();
           var clType= $("#clType").val();
            if (clType == "1") {
                link = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;
            }
            else {
                link = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;

            }
            checklistId = $("input[name='chkName']:checked").val();
            if (e.keyCode == 13) {
              //  $(':button:contains("Save")').click();
                window.location = link;
              //  $('.SelectAuditPlanChecklist').close()
            }
        });
        $(':button:contains("Save")').click(function () {
            auditPlanId = $("#auditPlanId").val();
            checklistId = $("input[name='chkName']:checked").val();
            var clType = $("#clType").val();
            if (clType == "1") {
                link = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;
            }
            else {
                link = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + auditPlanId + "&checklistId=" + checklistId;

            }
            window.location = link;
        });
        
        //  $('.SelectAuditPlanChecklist').close()
    
        function deleteChecklistDetail(checklistDetail) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistDetailsService.delete({
                            id: checklistDetail.id
                        }).done(function () {
                            getChecklistDetails(true);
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
            _checklistDetailsService
                .getChecklistDetailsToExcel({
                    filter: $('#ChecklistDetailsTableFilter').val(),
                    checklistNameFilter: $('#ChecklistNameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditChecklistDetailModalSaved', function () {
            getChecklistDetails();
        });

        $('#GetChecklistDetailsButton').click(function (e) {
            e.preventDefault();
            getChecklistDetails();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getChecklistDetails();
            }
        });
    });
})();