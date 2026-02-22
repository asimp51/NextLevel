(function ($) {
    app.modals.CreateOrEditStrategyObjectiveModal = function () {

        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$objectiveInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();

            var modal = _modalManager.getModal();
            modal.find('.date-pickerS').datepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'dd/mm/yyyy'
            });
            modal.find('.date-pickerE').datepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'dd/mm/yyyy'
            });


            _$objectiveInformationForm = _modalManager.getModal().find('form[name=ObjectiveInformationsForm]');
            _$objectiveInformationForm.validate();
          
          
            modal.find('.date-pickerS').datepicker({
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            }).on('changeDate', function (e) {
                debugger;
                $(this).focus();
                var name = this.name;
                text = name.replace("fromDateS", "toDateS");

                $('input[name="' + text + '"]').datepicker("setStartDate", e.date);
                CalcDiff(name, text)
            });
            modal.find('.date-pickerE').datepicker({
                language: abp.localization.currentLanguage.name,
                format: "dd/mm/yyyy",
                //    startDate: today //Important! See issue #1075
                //disabledDates: [
                //    moment("12/25/2013"),
                //    new Date(2013, 11 - 1, 21),
                //    "11/22/2013 00:53"
                //]
            }).on('changeDate', function (e) {
                debugger;

                $(this).focus();
                var name = this.name;
                text = name.replace("toDateS", "fromDateS");

                $('input[name="' + text + '"]').datepicker("setEndDate", e.date);
                CalcDiff(text,name)
            });

            function CalcDiff(name,replace) {
                debugger;

                var a = $('input[name="' + name + '"]').datepicker("getDate");
                var b = $('input[name="' + replace + '"]').datepicker("getDate");
                var timeDiff = 0
                if (b) {
                    timeDiff = moment(b, 'YYYY-MM-DD').businessDiff(moment(a, 'YYYY-MM-DD'));

                }
                var duration = replace.replace("toDateS", "Duration");

                $('input[name="' + duration + '"]').val(timeDiff)

                //   $('.time-here').val(Math.ceil(timeDiff / (60 * 60)))

            }


            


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



            $(document).on("click", ".AIbutton2", function (e) {
                var id = this.id;
                var activity = $("#obj-" + id).text();

                e.stopImmediatePropagation();
                var source = new EventSource(abp.appPath + "App/Objectives/GetSuggestions?Activityname=" + activity);
                // Show AI overlay instead of setBusy
                if (typeof ObjAI !== 'undefined' && ObjAI.show) {
                    ObjAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingSuggestions'), 'suggestions');
                } else {
                    abp.ui.setBusy("#" + modalId);
                }

                source.onmessage = function (event) {
                    // Track chunk for AI overlay
                    if (typeof ObjAI !== 'undefined' && ObjAI.onChunk) {
                        ObjAI.onChunk(event.data);
                    }

                    if (event.data == "stopC" || event.data == 'stopC' || event.data == 'length' || event.data == "length") {
                        // Hide AI overlay
                        if (typeof ObjAI !== 'undefined' && ObjAI.hide) {
                            ObjAI.hide();
                        } else {
                            abp.ui.clearBusy("#" + modalId);
                        }

                        source.close(); // stop retry

                    }
                    var repeaterItems = $("div[data-repeater-item] > div.ctr" + id).length;
                    if (repeaterItems == 1 && event.data != "1") {
                        name = "Repeated" + id + "[" + (repeaterItems - 1) + "][Description]";
                        //if (document.getElementsByName(name)[0].value != "")
                        //    $("#addObjective-" + id).trigger("click");

                    }
                    if ($.isNumeric(event.data) && parseInt(event.data) <= 4 && repeaterItems >= 1 && event.data != "1") {
                        $("#addObjective-" + id).trigger("click");

                        name = "Repeated" + id + "[" + (parseInt(event.data) - 1) + "][Description]";
                    }
                    if ($.isNumeric(event.data) && event.data != "1" && parseInt(event.data) <= 4 && event.data != ' "') {
                        if ($.isNumeric(event.data)) {
                           // name = "Repeated" + id + "[" + (repeaterItems - 1) + "][Description]";

                        }
                        else if (event.data == ".") {

                            //    document.getElementsByName(name)[0].value =event.data;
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
                        else if (event.data == "stopC" || event.data == 'stopC') {

                            //    document.getElementsByName(name)[0].value =event.data;
                        }
                        else {
                            if (document.getElementsByName(name)[0].value != "")
                                document.getElementsByName(name)[0].value += event.data;
                            else
                                document.getElementsByName(name)[0].value = $.trim(event.data);

                        }

                    }

                }
            });


        };

     


      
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

            //for (i = 1; i <= $("#ObjCount").val(); i++) {

            //}
           
            var objective = _$objectiveInformationForm.serializeFormToObject();
           
            var Perspective = [];

            $('[id^=Q_]').each(function () {
                debugger;
                var i = 0;
                var id = this.id.match(/[\d\.]+/g, '')[0];
                var count = $('.ctr' + id).length;
                for (i = 0; i < count;i++)
            {

                    var RepeaterId = "Repeated" + id + "[" + i + "]" + "[Id]";
                   // var RepeaterParentId = "Repeated" + id + "[" + i + "]" + "[ParentId]";
                    var RepeaterDescription = "Repeated" + id + "[" + i + "]" + "[Description]";
                 //   var RepeaterTitle = "Repeated" + id + "[" + i + "]" + "[Title]";
                    var RepeaterDuration = "Repeated" + id + "[" + i + "]" + "[Duration]";
                var RepeaterFromDate = "Repeated" + id + "[" + i + "]" + "[fromDateS]";
                    var RepeaterToDate = "Repeated" + id + "[" + i + "]" + "[toDateS]";

                var json = {};
                json["Id"] = $("input[name='" + RepeaterId + "']").val() ;
                    json["ParentId"] = id;
                    json["Description"] = $("textarea[name='" + RepeaterDescription + "']").val();
             //   json["Title"] = $("input[name='" + RepeaterTitle + "']").val();
                json["FromDateS"] = $("input[name='" + RepeaterFromDate + "']").val();
                json["ToDateS"] = $("input[name='" + RepeaterToDate + "']").val();
                    json["Duration"] = $("input[name='" + RepeaterDuration + "']").val();
                    if ($("textarea[name='" + RepeaterDescription + "']").val()!="")
                    Perspective.push(json);
                }
            })
            objective.StrategicObjective = Perspective;
            
            // Get the selected organization unit ID from the main StrategyHub dropdown
            var selectedOrgUnitId = $('#strategyHubOrganizationUnitId').val();
            if (selectedOrgUnitId) {
                objective.OrganizationUnitId = selectedOrgUnitId;
            }

            _modalManager.setBusy(true);
            _objectivesService.createOrEditStrategicObjective(
                objective
            ).done(function () {
                _modalManager.close();
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditObjectiveModalSaved');
            }).always(function () {
             //   _modalManager.close();
            });
           
        };
    };
})(jQuery);