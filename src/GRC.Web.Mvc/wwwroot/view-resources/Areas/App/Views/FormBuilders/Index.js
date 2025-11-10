ï»¿(function () {
    $(function () {

        var _$formBuildersTable = $('#FormBuildersTable');
        var _formBuildersService = abp.services.app.formBuilders;
        var _formEntriesService = abp.services.app.formEntries;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.FormBuilders.Create'),
            edit: abp.auth.hasPermission('Pages.FormBuilders.Edit'),
            'delete': abp.auth.hasPermission('Pages.FormBuilders.Delete')
        };



        var _viewFormBuilderModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/ViewformBuilderModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormBuilders/_ViewModal.js',

            modalClass: 'ViewFormBuilderModal'
        });

        var _fillFormBuilderModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/FillformBuilderModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormBuilders/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditFormEntryModal'
        });

        var _permissionRecordModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/RecordPermissions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RecordPermissions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRecordPermissionModal'
        });
        var _createOrEditModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/FormEntries/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormEntries/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditFormEntryModal'
        });

        $(document).on("click", '.view', function () {
            debugger
            _createOrEditModal.open({ id: this.id, IsView: true });
        });

        $(document).on("click", '.edit', function () {
            debugger
            _createOrEditModal.open({ id: this.id });
        });


        $(document).on("click", '.delete', function () {
            debugger
            deleteFormEntry(this.id);
        });

        function deleteFormEntry(formEntry) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _formEntriesService.delete({
                            id: formEntry
                        }).done(function () {
                            getFormEntries(true);
                            abp.event.trigger('app.createOrEditFormBuilderModalSaved');

                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }
        function getFormEntries() {
            dataTable.ajax.reload();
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

        //  checkTab();

        var dataTable = _$formBuildersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _formBuildersService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#Description').val(),
                        nameFilter: $('#NameFilterId').val(),
                        department: $('#department').val(),
                        recordGroup: $('#recordGroup').val(),
                        from: $('#From').val(),
                        to: $('#To').val(),
                        isCreated: $("input[name='isCreated']").val()
                    };
                }
            },
            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Fb" + aData.formBuilder.id);
            },

            rowGroup: {
                // Uses the 'row group' plugin
                dataSrc: "recordGroupName",
                startRender: function (rows, group) {
                    debugger;
                    var collapsed = !!collapsedGroups[group];

                    rows.nodes().each(function (r) {
                        //r.style.display = 'none';
                        //if (collapsed) {
                        //    r.style.display = '';
                        //}
                        r.style.display = collapsed ? 'none' : '';

                    });

                    // Add category name to the <tr>. NOTE: Hardcoded colspan
                    return $('<tr/>')
                        .append('<td colspan="7" style="font-weight:700;color:#000;">' + (group == "" ? "No Record Group" : group) + ' (' + rows.count() + ')</td>')
                        .attr('data-name', group)
                        .toggleClass('collapsed', collapsed);
                }
            },

            columnDefs: [

                {
                    //        width: 120,
                    targets: 5,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    //                    render: function (data, type, full, meta) {
                    //                        return '\
                    //                	<div class="input-group-append">\
                    //                                           <ul class="dropdown-menu">\
                    //                                       <li><a id="' + full.formBuilder.id + '" class="ViewFormBuilder"><i class="fas fa-eye mr-2"></i>' + app.localize('View') + '</a></li>\
                    //                                       <li><a id="' + full.formBuilder.id + '" class="FillTheForm"><i class="fas fa-file-alt mr-2"></i>' + app.localize('FillTheForm') + '</a></li>\
                    //                                       <li style=display:'+ (_permissions.edit ? 'block' : 'none') + '><a id="' + full.formBuilder.id + '" class="EditFormBuilder"><i class="fas fa-edit mr-2"></i>' + app.localize('Edit') + '</a></li>\
                    //                                      <li style=display:'+ (_permissions.edit ? 'block' : 'none') + '><a id="' + full.formBuilder.id + '" class="CloneFormBuilder"><i class="fas fa-clone mr-2"></i>' + app.localize('TemplateClone') + '</a></li>\
                    //                                      <li style=display:'+ (_permissions.edit ? 'block' : 'none') + '><a id="' + full.formBuilder.id + '" class="Permission"><i class="fas fa-user-lock mr-2"></i>' + app.localize('RecordRights') + '</a></li>\
                    //                                      <li style=display:'+ ((full.formBuilder.count == 0 && _permissions.delete) ? 'block' : 'none') + '><a  class="DeleteFormBuilder" id=' + full.formBuilder.id + '><i class="fas fa-trash-alt pr-2"></i>' + app.localize('Delete') + '</a></li>\
                    //                                        </ul >\
                    //                                    <button class="btn1 btn-xs dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="false" aria-expanded="false">\
                    //                                    <i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>\
                    //                                       </button></div >\
                    //                ';
                    //                    },
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewFormBuilderModal.open({ id: data.record.formBuilder.id })
                                }
                            },
                            {
                                text: app.localize('FillTheForm'),
                                iconStyle: 'fas fa-file-alt mr-2',
                                action: function (data) {
                                    _fillFormBuilderModal.open({ id: data.record.formBuilder.id })
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/FormBuilders/CreateOrEdit/" + data.record.formBuilder.id;
                                }
                            },

                            {
                                text: app.localize('TemplateClone'),
                                iconStyle: 'fas fa-clone mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    abp.message.confirm(
                                        '',
                                        app.localize('AreYouSure'),
                                        function (isConfirmed) {
                                            if (isConfirmed) {
                                                _formBuildersService.createOrEdit({
                                                    id: data.record.formBuilder.id,
                                                    isClone: true
                                                }).done(function () {
                                                    abp.event.trigger('app.createOrEditFormBuilderModalSaved');


                                                }).always(function () {
                                                });
                                            }
                                        }
                                    );



                                }
                            },

                            {
                                text: app.localize('RecordRights'),
                                iconStyle: 'fas fa-user-lock mr-2',
                                action: function (data) {
                                    _permissionRecordModal.open({ RecordId: data.record.formBuilder.id, ModuleId: 14 });

                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function (data) {
                                    if (data.record.formBuilder.count == 0)
                                        return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteFormBuilder(data.record.formBuilder);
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
                    targets: 6,
                    data: null,
                    "defaultContent": ''
                },
                {
                    targets: 1,
                    data: "formBuilder.autoCode",
                    name: "autoCode"
                },
                {
                    targets: 2,
                    data: "formBuilder.formName",
                    name: "formName",
                    render: function (userName, type, row, meta) {
                        return '<span class="label kt-badge kt-badge--danger kt-badge--inline fw-400 l-h-n mr-4">' + row.formBuilder.count + '</span>' + row.formBuilder.formName;

                        //return moment(creationTime).format('L LT');
                    }
                },
                //           {
                //               targets: 3,
                //               data: "formBuilder.formDescription",
                //               name: "formDescription"
                //           },


                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 4,
                    data: "recordGroupName",
                    name: "recordGroupFk.name",
                    visible: false
                },
                {
                    targets: 5,
                    data: "formBuilder.favorite",
                    name: "favorite",
                    render: function (userName, type, row, meta) {
                        if (row.formBuilder.favorite == true) {
                            return '<a href="javascript:void(0);" id=' + row.formBuilder.id + ' class="d-inline-flex align-items-center text-dark ml-auto align-self-start notfav"> <i class="fas fa-star ml-1 text-danger" ></i> </a> ';

                        }
                        else {
                            return '<a href="javascript:void(0);" id=' + row.formBuilder.id + ' class="d-inline-flex align-items-center text-dark ml-auto align-self-start fav"> <i class="fal fa-star ml-1 text-muted" ></i> </a> ';


                        }

                        //return moment(creationTime).format('L LT');
                    }
                },
            ]
        });


        $(document).on('click', '.fav', function () {

            _formBuildersService.updateFavorite({
                id: this.id,
                favorite: true
            }).done(function () {
                abp.event.trigger('app.createOrEditFormBuilderModalSaved');


            }).always(function () {

            });
        });


        $(document).on('click', '.notfav', function () {

            _formBuildersService.updateFavorite({
                id: this.id,
                favorite: false
            }).done(function () {
                abp.event.trigger('app.createOrEditFormBuilderModalSaved');


            }).always(function () {

            });
        });





        $('#FormBuildersTable tbody').on('click', 'tr.dtrg-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        $('#FormBuildersTable tbody').on('click', 'td.details-control', function () {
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
        $(document).on("click", '.Permission', function () {
            debugger
            _permissionRecordModal.open({ RecordId: this.id, ModuleId: 14 });
        });
        $(document).on("click", '.FillTheForm', function () {
            debugger
            _fillFormBuilderModal.open({ id: this.id });
        });
        $(document).on("click", '.ViewFormBuilder', function () {
            debugger
            _viewFormBuilderModal.open({ id: this.id })

        });
        $(document).on("click", '.CloneFormBuilder', function () {
            debugger
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _formBuildersService.createOrEdit({
                            id: this.id,
                            isClone: true
                        }).done(function () {
                            abp.event.trigger('app.createOrEditFormBuilderModalSaved');


                        }).always(function () {
                        });
                    }
                }
            );
        });
        $(document).on("click", '.DeleteFormBuilder', function () {
            debugger
            deleteFormBuilder(this.id);
        });
        $(document).on("click", '.EditFormBuilder', function () {
            debugger
            window.location = "/App/FormBuilders/CreateOrEdit/" + this.id;
        });
        $(document).on("click", '.nk-file-icon-link', function () {
            debugger
            $("#fbId").val(this.id);
            $(".fa-3x").find("i").attr("class", "fas fa-box")
            $(".fa-3x").find("i").css("color", "#666")

            $(this).find("i").attr("class", "fas fa-box-open")
            $(this).find("i").css("color", "#1DD1A1")


            //   checkTab1()
        });

        $(document).on("click", '.nk-fmg-menu-item', function () {
            debugger;
            $("#categoryId").val(this.id);
            $("ul.nk-fmg-menu").find("li").find("em").attr("class", "fas fa-folder")
            $("ul.nk-fmg-menu").find("li").removeClass("active")

            $(this).parent("li").addClass("active")
            $(this).find("em").attr("class", "fas fa-folder-open")
            $("#fbId").val("");
            $("#FillTemplate").html("");

            //       checkTab()
        });


        function format(rowData) {
            var id = rowData.formBuilder.id;


            //$("#CreatorId").val(rowData.formBuilder.creatorUserId);
            //$("#Description").val(rowData.formBuilder.description);

            abp.ui.setBusy();
            var html = "";
            var div = $('<div/>')
                .addClass('row')
                .attr("id", "div" + id)
                .text('Loading...');

            $.each(rowData.formBuilder.formEntryList, function (key, value) {

                html += '<div class="col-md-2">' +
                    '  <div class="card border mb-g">' +
                    '    <div class="card-header bg-fusion-500 pr-3 d-flex align-items-center flex-wrap">' +
                    '        <div class="card-title" title="' + value.formName + '">' + value.formName.substring(0, 20) + '</div>' +
                    '       <button class="btn btn-icon btn-xs btn-danger ml-auto fs-xl waves-effect waves-themed" data-toggle="dropdown">' +
                    '          <i class="fal fa-ellipsis-v"></i>' +
                    '     </button>' +
                    '    <div class="dropdown-menu dropdown-menu-animated dropdown-menu-right">' +
                    '              <button class="dropdown-item view" id=' + value.id + '>' +
                    app.localize("View") +
                    '            </button>' +
                    '             <button class="dropdown-item edit" id=' + value.id + '>' +
                    app.localize("Edit") +

                    '            </button>' +
                    '           <div class="dropdown-divider m-0"></div>' +
                    '            <button class="dropdown-item delete" id=' + value.id + '>' +
                    app.localize("Delete") +
                    '            </button>' +
                    '         </div>' +
                    '      </div>' +
                    '       <div class="card-body">' +
                    '           <img class="profile-image-sm rounded-circle" src="/Profile/GetProfilePictureByUser?userId=' + value.creatorUserId + '"><span class="ml-2">' + moment(value.creationTime).format('L LT') + '<span/>' +
                    '       </div>' +
                    '  </div>' +

                    '</div>'

            });
            abp.ui.clearBusy();
            div.html(html).removeClass('loading');
            //$.ajax({
            //    type: "POST",
            //    url: abp.appPath + 'App/FormBuilders/GetFilledForm',
            //    dataType: "html",
            //    data: { id: id },
            //    async: false,
            //    success: function (data) {
            //        div.html(data).removeClass('loading');
            //        abp.ui.clearBusy();


            //    },
            //    error: function (data) {

            //    },
            //});
            return div;

        }
        $('#Search').click(function () {
            getFormBuilders(true)
        });

        function getFormBuilders() {
            dataTable.ajax.reload();
        }

        function deleteFormBuilder(formBuilder) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _formBuildersService.delete({
                            id: id
                        }).done(function () {
                            getFormBuilders(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }
        function checkTab() {
            var categoryId = $("#categoryId").val();


            $.ajax({
                url: abp.appPath + "App/FormBuilders/GetFormBuilder",
                type: 'POST',
                datatype: 'html',
                data: { rgId: categoryId },
                success: function (data) {
                    abp.ui.clearBusy();

                    $(".nk-fmg-body-content").html("");
                    $(".nk-fmg-body-content").html(data);
                    debugger;
                    //     checkTab1();

                }

            });

        }

        function checkTab1() {
            var fbId = $("#fbId").val();


            $.ajax({
                url: abp.appPath + "App/FormBuilders/GetFilledForm",
                type: 'POST',
                datatype: 'html',
                async: true,
                data: { id: fbId },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#FillTemplate").html("");
                    $("#FillTemplate").html(data);


                }

            });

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
            _formBuildersService
                .getFormBuildersToExcel({
                    filter: $('#FormBuildersTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    jsonDataFilter: $('#JsonDataFilterId').val(),
                    minIsApprovedFilter: $('#MinIsApprovedFilterId').val(),
                    maxIsApprovedFilter: $('#MaxIsApprovedFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditFormBuilderModalSaved', function () {
            getFormBuilders();
        });

        $('#GetFormBuildersButton').click(function (e) {
            e.preventDefault();
            getFormBuilders();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getFormBuilders();
            }
        });



    });
})();
