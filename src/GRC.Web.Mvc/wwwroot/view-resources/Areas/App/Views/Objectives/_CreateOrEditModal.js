(function ($) {
    app.modals.CreateOrEditObjectiveModal = function () {

        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$objectiveInformationForm = null;

        var isEnabled = abp.features.isEnabled('App.ModuleFeature.WorkManagement');


        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();

            debugger
            var selectedOption = $("#StrategyId").find(":selected");

            // Find the optgroup label of the selected option
            var optgroupLabel = selectedOption.closest("optgroup").attr("label");
            $("#Stitle").text(optgroupLabel);


            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
            _$objectiveInformationForm = _modalManager.getModal().find('form[name=ObjectiveInformationsForm]');
            _$objectiveInformationForm.validate();
            $('#Objective_FromDate').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
                useCurrent: true
            }).on("dp.change", function (e) {
                $('#Objective_ToDate').data("DateTimePicker").minDate(e.date);
            });

            $('#Objective_ToDate').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
            }).on("dp.change", function (e) {
                $('#Objective_FromDate').data("DateTimePicker").maxDate(e.date);
            });;

       //     CKEDITOR.replace('description', {
       //         /**
       //Configure CKWebSpeech default settings, if this line is not added 
       //by default starts with English-United States (en-us)
       //**/
       //         //ckwebspeech = {
       //         //    'culture': 'en-us',
       //         //    'commandvoice': 'okay', // trigger command listener
       //         //    'commands': [            // action list
       //         //        // {'[action]': '['text to trigger action']'}
       //         //        { 'newline': 'new line' },
       //         //        { 'newparagraph': 'new paragraph' },
       //         //        { 'undo': 'undo' },
       //         //        { 'redo': 'redo' }
       //         //    ]
       //         //}
       //     });


            $.fn.datepicker.dates['qtrs'] = {
                days: ["Sunday", "Moonday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
                daysShort: ["Sun", "Moon", "Tue", "Wed", "Thu", "Fri", "Sat"],
                daysMin: ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"],
                months: ["Q1", "Q2", "Q3", "Q4", "", "", "", "", "", "", "", ""],
                monthsShort: ["Q1", "Q2", "Q3", "Q4", "", "", "", "", "", "", "", ""],
                today: "Today",
                clear: "Clear",
                format: "dd/mm/yyyy",
                titleFormat: "MM yyyy",
                /* Leverages same syntax as 'format' */
                weekStart: 0
            };

            $('.date-picker1').datepicker({
                format: "MM yyyy",
                minViewMode: 1,
                autoclose: true,
                language: "qtrs",
                forceParse: false
            }).on("show", function (event) {

                $(".month").each(function (index, element) {
                    if (index > 3) $(element).hide();
                });

            });



            $('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'DD/MM/YYYY'
            });


            function formatState(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

                var $state = $(
                    '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
                );
                return $state;

            }
           // $("#ParentId").select2();
            $(".select2").select2();

            //$('#ParentId').on('select2:select', function (e) {
            //    debugger
            //    var data = e.params.data;
            //    if ($("input[type='radio'][name='status']:checked").val() == "1") {
            //        $("#description").val(data)

            //    }
            //    console.log(data);
            //});

            $("#SpaceId").select2().on('select2:open', () => {

                //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
                $(".select2-results:not(:has(a))").append('<a id="addSpace" style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Create Space</a>');
            })
            $(document).on("click", '#addSpace', function (e) {
                e.stopImmediatePropagation();

                _createOrEditSpaceModal.open({ type: 1 });
            });

            var _createOrEditSpaceModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditProjectModal'
            });
            $("#objectiveLevelId").select2();


            $("#organizationUnitId").select2().on('select2:open', () => {


                //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
                $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
            })
            //$("#userId").select2().on('select2:open', () => {


            //    //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            //    $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
            //})
            $("#teamId").select2().on('select2:open', () => {

                //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
                $(".select2-results:not(:has(a))").append('<a id="addTeam" style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add Team</a>');
            })

        };

        var _AddObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/objectives/LinkedObjectiveModal',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });
        var _AddUNObjectiveModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/objectives/UNLinkedObjectiveModal',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeams/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });

       

        $(document).on("change", "#teamId", function () {
            //alert($(this).val())
            $(".myTeam").html($("select[id='teamId'] option:selected").html())

            debugger;
            $this = this.value;

            var teamid = $("#TeamIdsave").val()
            $.ajax({
                url: abp.appPath + "App/objectives/GetTeamPic",
                type: 'POST',
                datatype: 'html',
                data: { id: $this },
                success: function (data) {
                    $(".team").show();
                    $(".team").html("");
                    $(".team").html(data);
                }

            });

        });


        $(document).on("change", "#StrategyId", function () {
            // Get the selected option
            debugger
            var selectedOption = $(this).find(":selected");

            // Find the optgroup label of the selected option
            var optgroupLabel = selectedOption.closest("optgroup").attr("label");
            $("#Stitle").text(optgroupLabel);
            console.log(optgroupLabel); // This will print the optgroup label in the console
        });


        $(document).on("change", '#isLinked', function (e) {
            debugger
            e.stopImmediatePropagation();
            if (this.checked) {
                _AddObjectiveModal.open();
            }
        });
        $(document).on("change", '#isUNLinked', function (e) {
            //e.stopImmediatePropagation();
            //debugger

            if (this.checked) {
                $("#UNlinkedObj").show()
            }
            else {
                $("#UNlinkedObj").hide()

            }
        });
        var rows_selected1 = [];

        $(document).on("change", 'input[name="isLinkedToUN"]', function () {
            debugger;
           if (this.checked) {
               $("#UNlinkedObj").show();
        //    rows_selected1.push($(this).attr('value'))

            }
            else
           {
               $("#UNlinkedObj").hide();

        //                    rows_selected1.pop($(this).attr('value'))

            }
       //     $("#UNlnkobj").val(rows_selected1);
            //$.ajax({
            //    url: abp.appPath + "App/objectives/UNLinkedObjective",
            //    type: 'POST',
            //    datatype: 'html',
            //    data: { ObjectiveId: rows_selected1 },
            //    success: function (data) {
            //        $("#UNlinkedObj").html("");
            //        $("#UNlinkedObj").html(data);

            //    }

            //});


        });

        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                $(this).find("div[id='ion'").hide();

                var repeaterItems = $('span[id="increment"]').length;
                $(this).find("span[id='increment'").text(repeaterItems);
             
                debugger;
                //if ($(this).find(".deletebutton").length != 0) {
                //    var id = $(this).find(".deletebutton")[0].id;
                //    //  $(this).find("a[id='" + id + "'").attr('id', "");
                //    $(this).find(".deletebutton").attr('id', "");

                //    //   $(this).find("div")[6].innerHTML = "";

                //}
                $(this).slideDown();
            },

            hide: function (deleteElement) {
               
                
                    $(this).slideUp(deleteElement);
                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                    for (let i = 0; i < repeaterItems; i++) {
                        if ((parseInt(this.innerText) - 1) == i) {
                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                        }
                        else if ((parseInt(this.innerText) - 1) < i) {
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                        }
                        else {
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                        }
                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    }

                

            }
        });



        $(document).on("click", ".AIbutton", function (e) {
            var hazard = $("#StrategyId").select2('data')[0].text;
            // Show AI overlay instead of setBusy
            if (typeof ObjAI !== 'undefined' && ObjAI.show) {
                ObjAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingObjectives'), 'objectives');
            } else {
                abp.ui.setBusy();
            }

            e.stopImmediatePropagation();
            var source = new EventSource(abp.appPath + "App/Objectives/GetObjective?Strategy=" + hazard);

            source.onmessage = function (event) {
                // Track chunk for AI overlay
                if (typeof ObjAI !== 'undefined' && ObjAI.onChunk) {
                    ObjAI.onChunk(event.data);
                }

                if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    // Hide AI overlay
                    if (typeof ObjAI !== 'undefined' && ObjAI.hide) {
                        ObjAI.hide();
                    } else {
                        abp.ui.clearBusy();
                    }

                    source.close(); // stop retry

                }
                debugger;
                var repeaterItems = $("div[data-repeater-item] > div.cau").length;
                if (repeaterItems == 1 && event.data == "1") {
                    name = "Repeated[" + (repeaterItems-1) + "][description]";
                    // if (document.getElementsByName(name)[0].value != "")
                    $("#addObjective").trigger("click");

                }
                if ($.isNumeric(event.data) && repeaterItems > 1)
                    name = "Repeated[" + (repeaterItems-1) + "][description]";
                if ($.isNumeric(event.data) && event.data != "1" && event.data != ' "') {
                    $("#addObjective").trigger("click");
                    if ($.isNumeric(event.data) || event.data == "." || event.data == '.') {

                    }
                    else {
                        document.getElementsByName(name)[0].value += event.data;

                    }



                }
                else {

                    if (event.data == "1") {

                        //    document.getElementsByName(name)[0].value =event.data;
                    }
                    else if (event.data == ".") {

                        //    document.getElementsByName(name)[0].value =event.data;
                    }
                    if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {

                        //    document.getElementsByName(name)[0].value =event.data;
                    }
                    else {
                        if (document.getElementsByName(name)[0].value != "") {
                            if ($.isNumeric(event.data) || event.data == ".") {

                            }
                            else {
                                document.getElementsByName(name)[0].value += event.data;

                            }
                            //  document.getElementsByName(name)[0].value += event.data;
                        }
                        else {
                            if ($.isNumeric(event.data) || event.data == ".") {

                            }
                            else {
                                document.getElementsByName(name)[0].value = $.trim(event.data);

                            }
                        }

                    }

                }

            }
        });
        if (!isEnabled) {
            debugger
            if ($("#IsEdit").val() == "") {
                $("#repeater").removeClass("d-none");
                $("#linked").hide();
                $("#resp").hide();
                $("#linkobj").hide();
                $("#linkUN").hide();

                $(".pd").hide();
                $(".prospc").hide();

                $(".own").hide();
                $(".budget").hide();
            }
        }
        $('input[name="status"]').change(function () {
            $this = $(this);
            debugger;
            if ($this.attr('value') === "1") {
                if ($("#IsEdit").val() == "") {
                    $("#repeater").removeClass("d-none");
                    $("#linked").hide();
                    $("#resp").hide();
                    $("#linkobj").hide();
                    $("#linkUN").hide();

                    $(".pd").hide();
                    $(".prospc").hide();

                    $(".own").hide();
                    $(".budget").hide();
                }
                //else {
                //    $(".pd").show();
                //    $(".own").show();
                //    $(".budget").hide();
                //    $(".objdes").show();
                //    $(".prospc").hide();
                //    $(".Wdays").hide();


                //    $("#objLbl").text("Objective Description");
                //}
                
               

            } else if ($this.attr('value') === "2") {
                $(".pd").show();
                $(".Wdays").show();
                $("#repeater").addClass("d-none");

                $(".own").hide();
                $(".budget").hide();
                $(".objdes").hide();
                $(".prospc").show();
                $("#objLbl").text("Project Name");
                $("#linked").show();
                $("#resp").show();
                $("#linkobj").show();
                $("#linkUN").show();

            }

        });



        // switch style change
        $('input[name="isTeam"]').change(function () {
            $this = $(this);
            debugger;
            if ($this.attr('value') === "1") {
                $("#Department").show();
                //   $("#User").show();
                $("#Team").hide();
                $(".team").hide();

            } else if ($this.attr('value') === "2") {
                $("#Department").hide();
                //   $("#User").hide();
                $("#Team").show();
                $(".team").show();

            }

        });
        $(document).on("click", '#addTeam', function () {
            _createOrEditModal.open();
        });
        if ($("input[id='isTeam1']").attr('value') === "1") {
            $("#Department").show();
            //   $("#User").show();
            $("#Team").hide();
            $(".team").hide();

        } else if ($("input[id='isTeam1']").attr('value')  === "2") {
            $("#Department").hide();
            //   $("#User").hide();
            $("#Team").show();
            $(".team").show();

        }


        if ($("input[id='isQuarterly1']").attr('value') === "1") {
            $("#From").hide();
            $("#To").hide();
            $("#Period").show();

        } else if ($("input[id='isQuarterly1']").attr('value') === "2") {
            $("#From").show();
            $("#To").show();
            $("#Period").hide();

        }


        $('input[name="isQuarterly"]').change(function () {
            //alert($(this).val())
            $this = $(this);
            debugger;

            if ($this.attr('value') === "2") {
                $("#From").show();
                $("#To").show();
                $("#Period").hide();
            } else if ($this.attr('value') === "1") {
                $("#From").hide();
                $("#To").hide();
                $("#Period").show();
            }

        });
        abp.event.on('app.PopulateSpaceDropdown', function () {
            getSpaceDLL();
        });

        function getSpaceDLL()
        {

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/UpdateSpaceDLL',
             //   contentType: "application/json; charset=utf-8",
                success: function (data) {
                    debugger;
                    var s = '<option value="">Please Select</option>';
                    var Lval = data.result.length-1;
                    for (var i = 0; i < data.result.length; i++) {
                        s += '<option value="' + data.result[i].id + '">' + data.result[i].displayName + '</option>';
                    }
                    $("#SpaceId").html("");
                    $("#SpaceId").html(s);
                    $("#SpaceId").select2().on('select2:open', () => {

                        //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
                        $(".select2-results:not(:has(a))").append('<a id="addSpace" style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Create Space</a>');
                    })

                    $("#SpaceId").append(data.result[Lval].id).trigger('change');
                    $("#SpaceId").val(data.result[Lval].id).trigger('change');


                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });


        }
        function getAllTasks(objective) {
            var Tasks = [];
            debugger;
            $.each(objective, function (i, val) {


                console.log(val);
                Tasks.push(val);
            });

            return Tasks;
        }

        this.save = function () {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }
            debugger;

      //      $('#q' + originalID).attr('id', "q" + newID);

            var IsQuar = $('input[type="radio"][id="Objective_IsQuarterly"]:checked').val();
            var period = $("#Objective_ObjectivePeriod").val();
            if (IsQuar == "1") {
                const myArray = period.split(" ");
                if (myArray[0] == "Q1") {

                    $("#Objective_FromDate").data("DateTimePicker").date("01/01/" + myArray[1]);
                    $("#Objective_ToDate").data("DateTimePicker").date("03/31/" + myArray[1]);

                }
                else if (myArray[0] == "Q2") {
                    $("#Objective_FromDate").data("DateTimePicker").date("04/01/" + myArray[1]);
                    $("#Objective_ToDate").data("DateTimePicker").date("06/30/" + myArray[1]);
                }
                else if (myArray[0] == "Q3") {
                    $("#Objective_FromDate").data("DateTimePicker").date("07/01" + myArray[1]);
                    $("#Objective_ToDate").data("DateTimePicker").date("09/30/" + myArray[1]);
                }
                else {
                    $("#Objective_FromDate").data("DateTimePicker").date("10/01" + myArray[1]);
                    $("#Objective_ToDate").data("DateTimePicker").date("12/31/" + myArray[1]);
                }


            }
            //else {


            //}
            if (($("input[type='radio'][name='isTeam']:checked").val() == "1" && $("#organizationUnitId").val() == "")) {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnitDisplayName')));
                return;
            }
            if (($("input[type='radio'][name='isTeam']:checked").val() == "2" && $("#teamId").val() == "")) {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }


            //if ($("input[type='radio'][name='status']:checked").val() == "1") {
            //    $('#ParentId').attr('id', "id");

            //}
            var objective = _$objectiveInformationForm.serializeFormToObject();

            var WorkingDays = [];
            var array = [];
            //$('.selectedUser').each(function () {
            //    debugger;
            //    array.push($(this).data("id"));

            //});
            $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                WorkingDays.push(this.value);

            });
           // objective.AssigneesId = array;
            objective.WorkingDays = WorkingDays;
            objective.OrganizationUnitId = $("#organizationUnitId").val();
            debugger
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('userId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                objective.userId = selectedItem[1];
            }
         //   objective.userId = objective["Objective.UserId"]
            var checkboxes = $('#lnkobj').val();
            var checkboxes1 = [];//$('#UNlnkobj').val();
            //var data = [];
            if (checkboxes != "") {
                var len = checkboxes.split(",");
                //for (var i = 0; i < len.length; i++) {
                //	data.push(len[i]);

                //}
                objective.linkedObjective = len
            }

                $('input:checkbox[name="unobjective"]:checked').each(function () {

                    checkboxes1.push(this.value);

                });
           
            objective.UNlinkedObjective = checkboxes1
            objective.ParentId = $("#StrategyId").val();

            //objective.LinkedObjective = $("#lnkobj").val();
             //   var isEnabled = abp.features.isEnabled('App.ModuleFeature.WorkManagement');

            if ($("#IsEdit").val() == "" && $("#status").val() =="1" /*$('input[type="radio"][id="defaultUncheckedRadio"]:checked').val()=="1"*/) {

                objective.Perspective = getAllTasks(objective.Repeated);

                _modalManager.setBusy(true);
                _objectivesService.createObjectiveList(
                    objective
                ).done(function () {
                    _modalManager.close();
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    abp.event.trigger('app.createOrEditObjectiveModalSaved');
                    abp.event.trigger('app.createOrEditProjectModalSaved');

                }).always(function () {
                    _modalManager.close();
                });
            }
            else {
                _modalManager.setBusy(true);

                _objectivesService.createOrEdit(
                    objective
                ).done(function () {
                    _modalManager.close();
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    abp.event.trigger('app.createOrEditObjectiveModalSaved');
                    abp.event.trigger('app.createOrEditProjectModalSaved');

                }).always(function () {
                    _modalManager.close();
                });
            }
        };
    };
})(jQuery);