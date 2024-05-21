(function ($) {
    app.modals.CreateOrEditStrategyObjectiveModal = function () {

        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$objectiveInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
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
                debugger;
                var id = this.id;
                var activity = $("#obj-" + id).text();

                debugger
                e.stopImmediatePropagation();
                var source = new EventSource(abp.appPath + "App/Objectives/GetSuggestions?Activityname=" + activity);
                abp.ui.setBusy("#" + modalId);

                source.onmessage = function (event) {
                    if (event.data == "" || event.data == '') {
                        debugger;

                        abp.ui.clearBusy("#" + modalId);

                        source.close(); // stop retry

                    }
                    var repeaterItems = $("div[data-repeater-item] > div.ctr" + id).length;

                    if ($.isNumeric(event.data))
                        name = "Repeated" + id + "[" + repeaterItems + "][Description]";
                    if ($.isNumeric(event.data) && parseInt(event.data) <=4)
                    {
                        debugger
                        $("#addObjective-" + id).trigger("click");
                        if ($.isNumeric(event.data) || event.data == ".") {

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
                var RepeaterFromDate = "Repeated" + id + "[" + i + "]" + "[fromDate]";
                    var RepeaterToDate = "Repeated" + id + "[" + i + "]" + "[toDate]";

                var json = {};
                json["Id"] = $("input[name='" + RepeaterId + "']").val() ;
                    json["ParentId"] = id;
                json["Description"] = $("input[name='" + RepeaterDescription + "']").val();
             //   json["Title"] = $("input[name='" + RepeaterTitle + "']").val();
                json["FromDate"] = $("input[name='" + RepeaterFromDate + "']").val();
                json["ToDate"] = $("input[name='" + RepeaterToDate + "']").val();
                json["Duration"] = $("input[name='" + RepeaterDuration + "']").val();
                    Perspective.push(json);
                }
            })
            objective.StrategicObjective = Perspective;
        

            _modalManager.setBusy(true);
            _objectivesService.createOrEditStrategicObjective(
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