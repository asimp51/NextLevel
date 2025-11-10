ï»¿(function () {
    $(function () {

        var _$trainingsTable = $('#TrainingsTable');
        var _$personnelTable = $('#PersonnelTable');
        var _$roleTable = $('#RoleTable');
        var _$designationTable = $('#DesignationTable');
        var _$departmentTable = $('#DepartmentTable');
        $('#organization_UnitIds').select2({
            placeholder: "Select Company",
            allowClear: false,
            width: 'resolve'
        });

        var _trainingsService = abp.services.app.trainings;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Trainings.Create'),
            edit: abp.auth.hasPermission('Pages.Trainings.Edit'),
            'delete': abp.auth.hasPermission('Pages.Trainings.Delete'),

        };

        var _createOrEditModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetTrainingsList',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetTrainingList.js',
            modalClass: 'CreateOrEditTrainingModal'
        });

        var _createOrEditModal2 = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetTrainigsMatrix',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetMatrix.js',
            modalClass: 'CreateOrEditTrainingModal'
        });

        var _createOrEditModal3 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetDesignationTrainigsList',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetDesignationTrainigsList.js',
            modalClass: 'CreateOrEditDesignationModal'
        });

        var _createOrEditModal4 = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Trainings/GetDepartmentTrainigsList',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_GetDepartmentTrainigsList.js',
            modalClass: 'CreateOrEditDepartmentModal'
        });
        DepartmentChart();
        DesignationChart();
        $(document).on("click", "#Search", function (e) {
            var Users = $('#Users option:selected')
                .toArray().map(item => item.value);

            var SkillSets = $('#SkillSets option:selected')
                .toArray().map(item => item.value);

            var Departments = $('#department option:selected')
                .toArray().map(item => item.value);

            // Get all row IDs
            var allRowIds = $('input[name="UId[]"]').map(function () {
                return this.value;
            }).get();

            // Start with all rows visible
            var visibleRows = new Set(allRowIds);

            // Filter by Users if selected
            if (Users.length != 0) {
                var filteredByUser = new Set();

                $.each(allRowIds, function (index, rowId) {
                    var userId = rowId.substring(1); // Remove "R" prefix to get actual user ID

                    if (jQuery.inArray(userId, Users) != -1) {
                        filteredByUser.add(rowId);
                    }
                });

                // Intersect with visible rows
                visibleRows = new Set([...visibleRows].filter(x => filteredByUser.has(x)));
            }

            // Filter by Departments if selected
            if (Departments.length != 0) {
                var filteredByDept = new Set();

                // Get department mapping from hidden inputs
                var deptInputs = $('input[name="OId[]"]').map(function () {
                    return this.value;
                }).get();

                // For each department input, find the corresponding user row
                $.each(deptInputs, function (index, deptValue) {
                    var deptId = deptValue.substring(1); // Remove "R" prefix to get actual dept ID

                    if (jQuery.inArray(deptId, Departments) != -1) {
                        // This department is selected - find the corresponding user row
                        // The index matches between UId[] and OId[] arrays
                        if (index < allRowIds.length) {
                            filteredByDept.add(allRowIds[index]);
                        }
                    }
                });

                // Intersect with visible rows
                visibleRows = new Set([...visibleRows].filter(x => filteredByDept.has(x)));
            }

            // Apply visibility: show rows in visibleRows, hide others
            $.each(allRowIds, function (index, rowId) {
                if (visibleRows.has(rowId)) {
                    $("tr#" + rowId).show();
                } else {
                    $("tr#" + rowId).hide();
                }
            });

            // Filter by SkillSets if selected (column filtering)
            if (SkillSets.length != 0) {
                // Hide all skill columns first
                $("th[id^='SS'], td[id^='SS']").hide();

                // Show only selected skill columns
                $.each(SkillSets, function(index, skillSetId) {
                    $("th#SS" + skillSetId + ", td#SS" + skillSetId).show();
                });

                // Update category header colspans
                $("th[data-category]").each(function() {
                    var $categoryHeader = $(this);
                    var categoryName = $categoryHeader.data('category');

                    // Count visible columns in this category
                    var visibleCount = 0;
                    $("th[data-category-name='" + categoryName + "']").each(function() {
                        if ($(this).is(':visible')) {
                            visibleCount++;
                        }
                    });

                    // Update colspan
                    if (visibleCount > 0) {
                        $categoryHeader.attr('colspan', visibleCount);
                        $categoryHeader.show();
                    } else {
                        $categoryHeader.hide();
                    }
                });
            } else {
                // Show all skill columns when no filter selected
                $("th[id^='SS'], td[id^='SS']").show();

                // Reset category header colspans to original values
                $("th[data-category]").each(function() {
                    var $categoryHeader = $(this);
                    var categoryName = $categoryHeader.data('category');

                    // Count all columns in this category
                    var totalCount = $("th[data-category-name='" + categoryName + "']").length;

                    // Update colspan
                    $categoryHeader.attr('colspan', totalCount);
                    $categoryHeader.show();
                });
            }

            //if (Users.length != 0) {
            //    var movies = $('input[name="rowId[]"]').map(function () {
            //        return this.value;
            //    }).get();
            //    $.each(movies, function (index, value) {
            //        debugger;
            //        var d = value.substring(1);

            //        if (jQuery.inArray(d, Users) != -1) {
            //            //     console.log("is in array");
            //            if ($("tr#" + value).is(':hidden')) {
            //                $("tr#" + value).show();

            //            }
            //        }
            //        else {
            //            $("tr#" + value).hide();
            //            //     console.log("is NOT in array");
            //        }

            //        //$("tr#R" + value).each(function () {
            //        //   if (!$(this).is(':hidden')) {
            //        //    alert('visible');
            //        //    }
            //        //  });
            //    });
            //}
            //$.each(SkillSets, function (index, value) {
            //    debugger;
            //    $('th:nth-child(5), td:nth-child(5)').hide();
            // ///   $('th:nth-child(' + index + '), td:nth-child(' + index + ')')[(index !=0) ? 'show' : 'hide']();

            //});


            //   _createOrEditModal2.close()

            // _createOrEditModal2.open({ UserIds: Users, SkillSetIds: SkillSets, DepartmentIds: Departments })
        });
        $(document).on("click", ".add", function (e) {
            debugger
            _createOrEditModal1.open({ trainingId: this.id, isEdit: true })
        });
        $(document).on("click", ".book", function (e) {

            _createOrEditModal1.open({ trainingId: this.id, isEdit: false })
        });

        $(document).on("click", "#GetTrainingMatrixButton", function (e) {

            _createOrEditModal2.open()
        });
        var _viewTrainingModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Trainings/ViewtrainingModal',
            modalClass: 'ViewTrainingModal'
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

        var dataTable = _$personnelTable.DataTable({
            paging: true,
            serverSide: true,
            searching: false,
            processing: false,
            responsive: true,

            listAction: {
                ajaxFunction: _trainingsService.getAllPersonnel,
                inputFilter: function () {
                    return {
                        filter: $('#UsersTableFilter').val(),
                        //  companyFilter: $('#organization_UnitIds').val()

                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 5,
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
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ Id: data.record.id });

                                }
                            },

                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return false;
                                },
                                action: function (data) {
                                    deleteTraining(data.record.training);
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
                    data: "fullName",
                    name: "userName",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.id + "&profilePictureId=" + row.profilePictureId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img height='24px'/>")
                                .addClass("img-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName);
                        return $container[0].outerHTML;
                    }
                },

                {
                    targets: 2,
                    data: "department",
                    render: function (department) {
                        if (department == undefined)
                            return ""
                        else
                            return department;
                    }
                },
                {
                    targets: 3,
                    data: "designation",
                    render: function (designation) {
                        if (designation == undefined)
                            return ""
                        else
                            return designation;
                    }
                },
                //{
                //    targets: 3,
                //    data: "roles",
                //    orderable: false,
                //    render: function (roles) {
                //        var roleNames = '';
                //        for (var j = 0; j < roles.length; j++) {
                //            if (roleNames.length) {
                //                roleNames = roleNames + ', ';
                //            }

                //            roleNames = roleNames + roles[j].roleName;
                //        }

                //        return roleNames;
                //    }
                //},
                {
                    targets: 4,
                    data: "trainingList",
                    render: function (training) {
                        debugger
                        if (training != undefined)
                            return training.length
                        else
                            return 0;
                    }
                },
            ]
        });


        $('#PersonnelTable tbody').on('click', 'td.details-control', function () {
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


        function format(rowData) {
            debugger;
            var id = rowData.id;

            var record;
            debugger
            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            //   abp.ui.setBusy();

            var $table = $("<table/>", {
                id: "RiskList",
                class: "table table-clean table-sm align-self-end"
            });



            var $row = $("<tr/>");

            $row.append($("<td/>").html("<strong>" + app.localize("Trainings") + "</strong> :  " + rowData.trainingList.map(obj => obj.title).join(',')));

            $table.append($row);


            div.html($table).removeClass('loading');
            div.addClass('detaildata')
            //        // record= data;


            //    },
            //    error: function (data) {

            //    },
            //});
            return div;

        }


        var dataTable1 = _$designationTable.DataTable({
            paging: true,
            serverSide: true,
            searching: false,
            processing: false,
            responsive: true,

            listAction: {
                ajaxFunction: _trainingsService.getAllDesignation,
                inputFilter: function () {
                    return {
                        filter: $('#UsersTableFilter').val(),
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                //{
                //    width: 120,
                //    targets: 4,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        cssClass: '',
                //        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                //        items: [
                //            {
                //                text: app.localize('View'),
                //                iconStyle: 'far fa-eye mr-2',
                //                visible: function () {
                //                    return _permissions.edit;
                //                },
                //                action: function (data) {
                //                 //   _createOrEditModal.open({ Id: data.record.id });

                //                }
                //            },

                //            {
                //                text: app.localize('Delete'),
                //                iconStyle: 'far fa-trash-alt mr-2',
                //                visible: function () {
                //                    return false;
                //                },
                //                action: function (data) {
                //                    deleteTraining(data.record.training);
                //                }
                //            }]
                //    }
                //},

                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''

                },
                {
                    targets: 1,
                    data: "ltDesignation.designationTitle",
                    name: "designationTitle"
                },
                {
                    targets: 2,
                    data: "personnelCount",
                },

                {
                    targets: 3,
                    data: "trainingCount",

                },
            ]
        });


        //$('#DesignationTable').on('click', 'tbody tr', function () {
        //    debugger
        //    var row = dataTable1.row($(this)).data();
        //    _createOrEditModal1.open({ Id: row.id });

        //});

        $('#DesignationTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable1.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                if (dataTable1.row('.shown').length) {
                    $('.details-control', dataTable1.row('.shown').node()).click();
                }

                row.child(format1(row.data())).show();
                tr.addClass('shown');

            }
        });


        function format1(rowData) {
            debugger;
            var id = rowData.id;

            var record;
            debugger
            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            //   abp.ui.setBusy();

            var $table = $("<table/>", {
                id: "RiskList",
                class: "table table-clean table-sm align-self-end"
            });



            var $row = $("<tr/>");

            $row.append($("<td/>").html("<strong>" + app.localize("Trainings") + "</strong> :  " + rowData.trainings));
            var $row1 = $("<tr/>");

            $row1.append($("<td/>").html("<strong>" + app.localize("Personnel") + "</strong> :  " + rowData.users));

            $table.append($row);
            $table.append($row1);


            div.html($table).removeClass('loading');
            div.addClass('detaildata')
            //        // record= data;


            //    },
            //    error: function (data) {

            //    },
            //});
            return div;

        }


        var dataTable2 = _$departmentTable.DataTable({
            paging: true,
            serverSide: true,
            searching: false,
            processing: false,
            responsive: true,

            listAction: {
                ajaxFunction: _trainingsService.getAllDepartment,
                inputFilter: function () {
                    return {
                        filter: $('#UsersTableFilter').val(),
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                //{
                //    width: 120,
                //    targets: 4,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        cssClass: '',
                //        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                //        items: [
                //            {
                //                text: app.localize('View'),
                //                iconStyle: 'far fa-eye mr-2',
                //                visible: function () {
                //                    return _permissions.edit;
                //                },
                //                action: function (data) {
                //                //    _createOrEditModal.open({ Id: data.record.id });

                //                }
                //            },

                //            {
                //                text: app.localize('Delete'),
                //                iconStyle: 'far fa-trash-alt mr-2',
                //                visible: function () {
                //                    return false;
                //                },
                //                action: function (data) {
                //                    deleteTraining(data.record.training);
                //                }
                //            }]
                //    }
                //},

                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''

                },
                {
                    targets: 1,
                    data: "department.displayName",
                    name: "displayName"
                },
                {
                    targets: 2,
                    data: "personnelCount",
                },

                {
                    targets: 3,
                    data: "trainingCount",

                },
            ]
        });


        //$('#DepartmentTable').on('click', 'tbody tr', function () {
        //    debugger
        //    var row = dataTable2.row($(this)).data();
        ////    _createOrEditModal2.open({ Id: row.id });

        //});


        $('#DepartmentTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable2.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                if (dataTable2.row('.shown').length) {
                    $('.details-control', dataTable2.row('.shown').node()).click();
                }

                row.child(format2(row.data())).show();
                tr.addClass('shown');

            }
        });


        function format2(rowData) {
            debugger;
            var id = rowData.id;

            var record;
            debugger
            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            //   abp.ui.setBusy();

            var $table = $("<table/>", {
                id: "RiskList",
                class: "table table-clean table-sm align-self-end"
            });



            var $row = $("<tr/>");

            $row.append($("<td/>").html("<strong>" + app.localize("Trainings") + "</strong> :  " + rowData.trainings));
            var $row1 = $("<tr/>");

            $row1.append($("<td/>").html("<strong>" + app.localize("Personnel") + "</strong> :  " + rowData.users));

            $table.append($row);
            $table.append($row1);


            div.html($table).removeClass('loading');
            div.addClass('detaildata')
            //        // record= data;


            //    },
            //    error: function (data) {

            //    },
            //});
            return div;

        }
        function getTrainings() {
            dataTable.ajax.rel
            oad();
        }

        function deleteTraining(training) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _trainingsService.delete({
                            id: training.id
                        }).done(function () {
                            getTrainings(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $(document).on('click', '#ShowAdvancedFiltersSpan', function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });
        $(document).on('click', '#HideAdvancedFiltersSpan', function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });


        $(document).on('click', '#ShowAdvancedFiltersSpan1', function () {
            $('#ShowAdvancedFiltersSpan1').hide();
            $('#HideAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideDown();
        });
        $(document).on('click', '#HideAdvancedFiltersSpan1', function () {
            $('#HideAdvancedFiltersSpan1').hide();
            $('#ShowAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideUp();
        });



        $('#CreateNewTrainingButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _trainingsService
                .getTrainingsToExcel({
                    filter: $('#TrainingsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTrainingModalSaved', function () {
            getTrainings();
        });

        $('#GetTrainingsButton').click(function (e) {
            e.preventDefault();
            getTrainings();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getTrainings();
            }
        });


        function DepartmentChart() {
            $.ajax({
                url: abp.appPath + "App/Trainings/loadDepartmentChart",
                type: 'post',
                datatype: 'html',

                success: function (data) {
                    $("#Departmentchart").html("")

                    $("#Departmentchart").html(data)
                },
                error: function () {
                }
            });
        }


        function DesignationChart() {
            $.ajax({
                url: abp.appPath + "App/Trainings/loadDesignationChart",
                type: 'post',
                datatype: 'html',

                success: function (data) {
                    $("#Designationchart").html("")

                    $("#Designationchart").html(data)
                },
                error: function () {
                }
            });
        }


    });
})();
