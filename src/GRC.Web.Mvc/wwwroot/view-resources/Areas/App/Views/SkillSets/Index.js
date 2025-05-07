(function () {
    $(function () {

        var _$skillSetsTable = $('#SkillSetsTable');
        var _skillSetsService = abp.services.app.skillSets;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillSets.Create'),
            edit: abp.auth.hasPermission('Pages.SkillSets.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillSets.Delete')
        };

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSets/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSets/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSkillSetModal'
        });


        var _viewSkillSetModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSets/ViewskillSetModal',
            modalClass: 'ViewSkillSetModal'
        });

        $('#organizationUnitIds').select2({
            placeholder: "Select Company",
            allowClear: false,
            width: 'resolve'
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

        var collapsedGroups = {};


        var dataTable1 = _$skillSetsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            order: [[1, 'asc']],

            listAction: {
                ajaxFunction: _skillSetsService.getAll,
                inputFilter: function () {
                    debugger
                    return {
                        filter: $('#SkillSetsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        minTargetFilter: $('#MinTargetFilterId').val(),
                        maxTargetFilter: $('#MaxTargetFilterId').val(),
                        minTrainToFilter: $('#MinTrainToFilterId').val(),
                        maxTrainToFilter: $('#MaxTrainToFilterId').val(),

                        companyFilter: $("#organizationUnitIds option:selected").map(function () {
                            return $(this).val();
                        }).get().join(',')


                    };
                },

            },
            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Ss" + aData.skillSet.id);
            },
            rowGroup: {
                // Uses the 'row group' plugin
                dataSrc: "skillSet.categoryName",
                startRender: function (rows, group) {
                    debugger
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
            //dom:
            //    /*	--- Layout Structure 
            //        --- Options
            //        l	-	length changing input control
            //        f	-	filtering input
            //        t	-	The table!
            //        i	-	Table information summary
            //        p	-	pagination control
            //        r	-	processing display element
            //        B	-	buttons
            //        R	-	ColReorder
            //        S	-	Select

            //        --- Markup
            //        < and >				- div element
            //        <"class" and >		- div with a class
            //        <"#id" and >		- div with an ID
            //        <"#id.class" and >	- div with an ID and a class

            //        --- Further reading
            //        https://datatables.net/reference/option/dom
            //        --------------------------------------
            //     */
            //    "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
            //    "<'row'<'col-sm-12'tr>>" +
            //    "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            //buttons: [
            //    //{
            //    //    text: app.localize('CreateNewDocument'),
            //    //    titleAttr: app.localize('CreateNewDocument'),
            //    //    className: 'btn btn-success btn-sm mr-1 create'
            //    //},
            //    {
            //        extend: 'colvis',
            //        text: 'Column Visibility',
            //        titleAttr: 'Col visibility',
            //        className: 'btn-outline-default'
            //    },
            //    {
            //        extend: 'pdfHtml5',
            //        text: 'PDF',
            //        titleAttr: 'Generate PDF',
            //        className: 'btn-outline-danger btn-sm mr-1'
            //    },
            //    {
            //        extend: 'excelHtml5',
            //        text: 'Excel',
            //        titleAttr: 'Generate Excel',
            //        className: 'btn-outline-success btn-sm mr-1'
            //    },
            //    //{
            //    //    extend: 'csvHtml5',
            //    //    text: 'CSV',
            //    //    titleAttr: 'Generate CSV',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    //{
            //    //    extend: 'copyHtml5',
            //    //    text: 'Copy',
            //    //    titleAttr: 'Copy to clipboard',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    {
            //        extend: 'print',
            //        text: 'Print',
            //        titleAttr: 'Print Table',
            //        className: 'btn-outline-primary btn-sm'
            //    }

            //],
            columnDefs: [

                {
                    //width: 120,
                    targets: 10,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    render: function (data, type, full, meta) {
                        return '\
                	<div class="input-group-append">\
                                           <ul class="dropdown-menu">\
                                       <li display="'+ _permissions.edit + '"><a id="' + full.skillSet.id + '" class="EditSkillSetButton"><i class="fas fa-edit pr-2"></i>' + app.localize('Edit') + '</a></li>\
                                         <li display="'+ _permissions.delete + '"><a  class="deleteSkillSet" id=' + full.skillSet.id + '><i class="fas fa-trash-alt pr-2"></i>' + app.localize('Delete') + '</a></li>\
                                        </ul >\
                                    <button class="btn1 btn-xs dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="false" aria-expanded="false">\
                                    <i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>\
                                       </button></div >\
                ';
                    },

                    //              rowAction: {
                    //                  cssClass: '',
                    //                  text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                    //                  items: [
                    ////{
                    ////                          text: app.localize('View'),
                    ////                          iconStyle: 'far fa-eye mr-2',
                    ////                          action: function (data) {
                    ////                              _viewSkillSetModal.open({ id: data.record.skillSet.id });
                    ////                          }
                    ////                  },
                    //{
                    //                      text: app.localize('Edit'),
                    //                      iconStyle: 'far fa-edit mr-2',
                    //                      visible: function () {
                    //                          return _permissions.edit;
                    //                      },
                    //                      action: function (data) {
                    //                      _createOrEditModal1.open({ id: data.record.skillSet.id });                                
                    //                      }
                    //                  }, 
                    //{
                    //                      text: app.localize('Delete'),
                    //                      iconStyle: 'far fa-trash-alt mr-2',
                    //                      visible: function () {
                    //                          return _permissions.delete;
                    //                      },
                    //                      action: function (data) {
                    //                          deleteSkillSet(data.record.skillSet);
                    //                      }
                    //                  }]
                    //              }
                },
                {
                    targets: 0,
                    data: "skillSet.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "skillSet.categoryName",
                    name: "skillsetCategoryFk.title",
                    visible: false
                },
                {
                    targets: 2,
                    data: "skillSet.trainTo",
                    name: "trainTo",
                    render: (data, type, row, meta) => {
                        var Category = {
                            1:
                            {
                                'title': 'Company wide',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'By Role',
                                'class': 'badge-success'
                            },
                            3:
                            {
                                'title': 'By Individual',
                                'class': 'badge-warning'
                            },
                            4:
                            {
                                'title': 'By Department',
                                'class': 'badge-warning'
                            }


                        };
                        if (typeof Category[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + Category[data].title + '</span>';
                    }
                },
                {
                    targets: 3,
                    data: "skillSet.trainingCount",
                    name: "trainingCount"
                },
                {
                    targets: 4,
                    data: "skillSet.designationCount",
                    name: "designationCount"
                },
                {
                    targets: 5,
                    data: "skillSet.personnelCount",
                    name: "personnelCount"
                },
                {
                    targets: 6,
                    data: "skillSet.creatorUserId",
                    name: "creatorUserId",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.skillSet.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle mr-2")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(row.skillSet.creatorName);
                        return $container[0].outerHTML;
                    }

                },
                {
                    targets: 7,
                    data: "skillSet.creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                },
                {
                    targets: 8,
                    data: "skillSet.lastModifierUserId",
                    name: "lastModifierUserId",
                    render: function (userName2, type, row, meta) {
                        if (row.skillSet.lastModifierUserId != null) {
                            var $container = $("<span/>");
                            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.skillSet.lastModifierUserId;

                            if (profilePicture) {
                                var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                                var $img = $("<img/>")
                                    .addClass("profile-image-sm rounded-circle mr-2")
                                    .attr("src", profilePicture);

                                $link.append($img);
                                $container.append($link);
                            }

                            $container.append(row.skillSet.modifierName);
                            return $container[0].outerHTML;
                        }
                        else {
                            return ""
                        }
                    }

                },
                {
                    targets: 9,
                    data: "skillSet.lastModificationTime",
                    name: "lastModificationTime",
                    render: function (lastModificationTime) {
                        if (lastModificationTime != null) {
                            return moment(lastModificationTime).format('L');
                        }
                        else {
                            return ""
                        }
                    }
                },

            ]
        });
        $('#SkillSetsTable tbody').on('click', 'tr.dtrg-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable1.draw(false);
        });

        function getSkillSets() {
            dataTable1.ajax.reload();
        }

        $(document).on("click", '.deleteSkillSet', function () {
            debugger
            deleteSkillSet(this.id)
        });

        function deleteSkillSet(skillSet) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillSetsService.delete({
                            id: skillSet
                        }).done(function () {
                            getSkillSets(true);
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

        $('#CreateNewSkillSetButton').click(function () {
            _createOrEditModal1.open();
        });
        $(document).on("click", '.EditSkillSetButton', function () {
            debugger
            _createOrEditModal1.open({ id: this.id });
        });
        $('#ExportToExcelButton').click(function () {
            _skillSetsService
                .getSkillSetsToExcel({
                    filter: $('#SkillSetsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    minTargetFilter: $('#MinTargetFilterId').val(),
                    maxTargetFilter: $('#MaxTargetFilterId').val(),
                    minTrainToFilter: $('#MinTrainToFilterId').val(),
                    maxTrainToFilter: $('#MaxTrainToFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillSetModalSaved', function () {
            getSkillSets();
        });

        $('#GetSkillSetsButton').click(function (e) {
            e.preventDefault();
            getSkillSets();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSkillSets();
            }
        });

        ///////////////////////////////////////////////////////////////////////


        var _$skillsetCategoriesTable = $('#SkillsetCategoriesTable');
        var _skillsetCategoriesService = abp.services.app.skillsetCategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillsetCategories.Create'),
            edit: abp.auth.hasPermission('Pages.SkillsetCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillsetCategories.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillsetCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillsetCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSkillsetCategoryModal'
        });


        var _viewSkillsetCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillsetCategories/ViewskillsetCategoryModal',
            modalClass: 'ViewSkillsetCategoryModal'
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

        var dataTable = _$skillsetCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _skillsetCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SkillsetCategoriesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //     width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewSkillsetCategoryModal.open({ id: data.record.skillsetCategory.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.skillsetCategory.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSkillsetCategory(data.record.skillsetCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "skillsetCategory.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "skillsetCategory.description",
                    name: "description"
                }
            ]
        });

        function getSkillsetCategories() {
            dataTable.ajax.reload();
        }

        function deleteSkillsetCategory(skillsetCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillsetCategoriesService.delete({
                            id: skillsetCategory.id
                        }).done(function () {
                            getSkillsetCategories(true);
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

        $('#CreateNewSkillsetCategoryButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _skillsetCategoriesService
                .getSkillsetCategoriesToExcel({
                    filter: $('#SkillsetCategoriesTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillsetCategoryModalSaved', function () {
            getSkillsetCategories();
        });

        $('#GetSkillsetCategoriesButton').click(function (e) {
            e.preventDefault();
            getSkillsetCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSkillsetCategories();
            }
        });


    });
})();
