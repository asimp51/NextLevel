ï»¿(function ($) {
    app.modals.CreateOrEditStrategyModal = function () {

        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$objectiveInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            //modal.find('.date-picker').datetimepicker({
            //    locale: abp.localization.currentLanguage.name,
            //    format: 'L'
            //});

            _$objectiveInformationForm = _modalManager.getModal().find('form[name=ObjectiveInformationsForm]');
            _$objectiveInformationForm.validate();
            modal.find('#FromDate').datepicker({
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            }).on('changeDate', function (e) {
                $(this).focus();
                $('#ToDate').datepicker("setStartDate", e.date);
                CalcDiff()
            });
            modal.find('#ToDate').datepicker({
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //    startDate: today //Important! See issue #1075
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            }).on('changeDate', function (e) {
                $(this).focus();
                $('#FromDate').datepicker("setEndDate", e.date);
                CalcDiff()
            });

            function CalcDiff() {
                debugger
                var a = $('#FromDate').datepicker("getDate");
                var b = $('#ToDate').datepicker("getDate");
                var timeDiff = 0
                if (b) {
                    timeDiff = moment(b, 'YYYY-MM-DD').diff(moment(a, 'YYYY-MM-DD'), 'years')// moment(b, 'YYYY-MM-DD').businessDiff(moment(a, 'YYYY-MM-DD'));

                }
                $('#Duration').val(timeDiff)
                //   $('.time-here').val(Math.ceil(timeDiff / (60 * 60)))

            }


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



            //$('.date-picker').datetimepicker({
            //    locale: abp.localization.currentLanguage.name,
            //    format: 'DD/MM/YYYY'
            //});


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

            $(".select2").select2({
                templateResult: formatState,
                templateSelection: formatState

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
                //var el = $(this).prev().find(".R").children().children("input").attr("id");
                //el = parseInt(el.slice(-1));

                //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                //}
                debugger;
                if ($(this).find(".deletebutton").length != 0) {
                    var id = $(this).find(".deletebutton")[0].id;
                  //  $(this).find("a[id='" + id + "'").attr('id', "");
                    $(this).find(".deletebutton").attr('id', "");

                 //   $(this).find("div")[6].innerHTML = "";

                }
                $(this).slideDown();
            },

            hide: function (deleteElement) {
                var params = [this];
                debugger
                var id = "";
                if ($(this).find(".deletebutton").length != 0) {
                    id = $(this).find(".deletebutton")[0].id;
                }
                if (id != "") {
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _objectivesService.delete({
                                    id: id
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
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

                                });
                            }
                        }
                    );
                }
                else {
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

            }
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

        $(document).on("change", '#isLinked', function (e) {
            debugger
            e.stopImmediatePropagation();
            if (this.checked) {
                _AddObjectiveModal.open();
            }
        });
        $(document).on("change", '#isUNLinked', function (e) {
            e.stopImmediatePropagation();
            debugger

            if (this.checked) {
                _AddUNObjectiveModal.open();
            }
        });
        var rows_selected1 = [];

        $(document).on("change", 'input[name="unobjective"]', function () {
            debugger;
           if (this.checked) {

            rows_selected1.push($(this).attr('value'))

            }
            else
            {
                            rows_selected1.pop($(this).attr('value'))

            }
            $("#UNlnkobj").val(rows_selected1);
            $.ajax({
                url: abp.appPath + "App/objectives/UNLinkedObjective",
                type: 'POST',
                datatype: 'html',
                data: { ObjectiveId: rows_selected1 },
                success: function (data) {
                    $("#UNlinkedObj").html("");
                    $("#UNlinkedObj").html(data);

                }

            });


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


           
            var objective = _$objectiveInformationForm.serializeFormToObject();
            objective.Perspective = getAllTasks(objective.Repeated);
            
            // Get the selected organization unit ID from the main StrategyHub dropdown
            var selectedOrgUnitId = $('#strategyHubOrganizationUnitId').val();
            if (selectedOrgUnitId) {
                objective.OrganizationUnitId = selectedOrgUnitId;
            }
            //var checkboxes = $('#lnkobj').val();
            //var checkboxes1 = $('#UNlnkobj').val();
            //if (checkboxes != "") {
            //    var len = checkboxes.split(",");
            //    //for (var i = 0; i < len.length; i++) {
            //    //	data.push(len[i]);

            //    //}
            //    objective.linkedObjective = len
            //}
            //if (checkboxes1 != "") {
            //    var len1 = checkboxes1.split(",");
            //    //for (var i = 0; i < len.length; i++) {
            //    //	data.push(len[i]);

            //    //}
            //    objective.UNlinkedObjective = len1
            //}

            _modalManager.setBusy(true);
            _objectivesService.createOrEditPerspective(
                objective
            ).done(function () {
                _modalManager.close();
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditObjectiveModalSaved');
            }).always(function () {
                _modalManager.close();
            });
           
        };
    };
})(jQuery);