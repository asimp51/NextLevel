(function () {
    $(function () {
        var _formBuildersService = abp.services.app.formBuilders;

        var _$formBuilderInformationForm = $('form[name=FormBuilderInformationsForm]');
        _$formBuilderInformationForm.validate();

        var _FormBuilderorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormBuilders/_FormBuilderOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });

        var options = {
            disableFields: ['autocomplete', 'button', 'hidden'],
            disabledActionButtons: ['clear', 'data', 'save'],

        };

        //var formBuilder1 = $('.fb-editor').formBuilder(options);
        ////   formBuilder1.actions.setLang(abp.localization.currentLanguage.name)

        //debugger
        //formBuilder1.promise.then(formBuilder => {
        //    // after the builder loads, do you stuff here
        //    var formData = $("#FormBuilder_JsonData").val();

        //    formBuilder1.actions.setData(formData);
        //});



        const creatorOptions = {
            showLogicTab: true,
            showThemeTab: true,
            isAutoSave: false
        };



        //        const surveyJson = {  
        //  "title": "F-37 Emergency Drill Report",  
        //  "description": "Attach to this form a list of all staff who participated in the drill, and any visitors participating.",  
        //  "pages": [  
        //    {  
        //      "name": "page1",  
        //      "elements": [  
        //        {  
        //          "type": "text",  
        //          "name": "personCompleting",  
        //          "title": "Person Completing",  
        //          "isRequired": true  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "formAndDesignation",  
        //          "title": "Form and Designation",  
        //          "isRequired": true  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "date",  
        //          "title": "Date",  
        //          "inputType": "date",  
        //          "isRequired": true  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "timeAlarmSounded",  
        //          "title": "Time Alarm Sounded",  
        //          "isRequired": true  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "timeDrillConcluded",  
        //          "title": "Time Drill Concluded",  
        //          "isRequired": true  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "timeToEvacuate",  
        //          "title": "Time to Evacuate (fire evacuation drills only)"  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "typeOfDrill",  
        //          "title": "Type of Drill",  
        //          "isRequired": true,  
        //          "choices": [  
        //            "Fire / Evacuation",  
        //            "Lockdown",  
        //            "Modified Lockdown",  
        //            "Earthquake",  
        //            "Tsunami",  
        //            "Medical Emergency",  
        //            "Weather Emergency",  
        //            "Other"  
        //          ]  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "notificationAlertMethod",  
        //          "title": "Notification / Alert Method",  
        //          "isRequired": true,  
        //          "choices": [  
        //            "Bell or Buzzer",  
        //            "Enhanced Alert System",  
        //            "Intercom",  
        //            "Phone",  
        //            "Voice Notification",  
        //            "Siren",  
        //            "Other"  
        //          ]  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "weatherConditions",  
        //          "title": "Weather Conditions",  
        //          "isRequired": true,  
        //          "choices": [  
        //            "Clear",  
        //            "Cloudy",  
        //            "Raining",  
        //            "Rain and wind",  
        //            "Windy",  
        //            "Snow / Sleet",  
        //            "Hail"  
        //          ]  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "participants",  
        //          "title": "Participants (check all that apply)",  
        //          "choices": [  
        //            "Senior Management",  
        //            "Safety Personnel",  
        //            "Employees/Staff",  
        //            "Security Officers",  
        //            "Law Enforcement",  
        //            "Other"  
        //          ]  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "situationAtStartOfDrill",  
        //          "title": "Situation at Start of Drill",  
        //          "choices": [  
        //            "Before Business Hours",  
        //            "During Business Hours",  
        //            "Peak Business Hours",  
        //            "Lunch Time",  
        //            "After Business Hours",  
        //            "Other"  
        //          ]  
        //        },  
        //        {  
        //          "type": "radiogroup",  
        //          "name": "managementTrained",  
        //          "title": "Management previously trained on emergency procedures this year?",  
        //          "choices": [  
        //            "Yes",  
        //            "No"  
        //          ]  
        //        },  
        //        {  
        //          "type": "radiogroup",  
        //          "name": "employeesTrained",  
        //          "title": "Employees previously trained on emergency procedures this year?",  
        //          "choices": [  
        //            "Yes",  
        //            "No"  
        //          ]  
        //        },  
        //        {  
        //          "type": "comment",  
        //          "name": "comments",  
        //          "title": "Comments"  
        //        }  
        //      ]  
        //    },  
        //    {  
        //      "name": "page2",  
        //      "elements": [  
        //        {  
        //          "type": "radiogroup",  
        //          "name": "incidentCommandSystemUsed",  
        //          "title": "Incident Command System Used?",  
        //          "choices": [  
        //            "Yes",  
        //            "No"  
        //          ]  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "incidentCommander",  
        //          "title": "Incident Commander"  
        //        },  
        //        {  
        //          "type": "text",  
        //          "name": "operationsChief",  
        //          "title": "Operations Chief"  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "problemsEncountered",  
        //          "title": "Problems Encountered (Check all that apply)",  
        //          "choices": [  
        //            "Congestion in hallways",  
        //            "Alarm not heard",  
        //            "Employees unsure of what to do / proper",  
        //            "Staff unsure of responsibilities / response",  
        //            "Weather-related problems",  
        //            "Unable to lock doors",  
        //            "Windows not covered",  
        //            "Windows left open",  
        //            "Doors left open",  
        //            "Lights left on",  
        //            "Personnel not accounted for / attendance",  
        //            "Difficulty with evacuation of disabled personnel, customers or visitors",  
        //            "Personnel unaccounted for",  
        //            "Radio communication problems",  
        //            "Network / computer problems",  
        //            "Noise impedes communications",  
        //            "Personnel not out of sight (lockdown drill)",  
        //            "Long time to evacuate building",  
        //            "Personnel not serious about drill",  
        //            "Improper or unavailable supplies (SIP)",  
        //            "Confusion",  
        //            "Doors or Exits blocked",  
        //            "Transportation",  
        //            "Interagency miscommunications",  
        //            "Command communication problems",  
        //            "Other"  
        //          ]  
        //        },  
        //        {  
        //          "type": "comment",  
        //          "name": "extenuatingCircumstances",  
        //          "title": "Extenuating Circumstances / Identified Factors / Special Conditions Simulated"  
        //        },  
        //        {  
        //          "type": "checkbox",  
        //          "name": "mitigationPlansForImprovement",  
        //          "title": "Mitigation / Plans for Improvement (check all that apply and explain below)",  
        //          "choices": [  
        //            "Additional management training",  
        //            "Additional staff training",  
        //            "Address need for additional equipment",  
        //            "Improved emergency supplies",  
        //            "Cooperative planning with responders",  
        //            "Revised emergency procedures",  
        //            "Other"  
        //          ]  
        //        },  
        //        {  
        //          "type": "comment",  
        //          "name": "correctiveEfforts",  
        //          "title": "Explain corrective efforts here"  
        //        }  
        //      ]  
        //    }  
        //  ]  
        //}  













        const creator = new SurveyCreator.SurveyCreator(creatorOptions);
        //   creator.text =  JSON.stringify(surveyJson);
        creator.saveSurveyFunc = (saveNo, callback) => {
            //  window.localStorage.setItem("survey-json", creator.text);
            //  callback(saveNo, true);
            debugger;
            saveSurveyJson(
                "https://your-web-service.com/",
                creator.JSON,
                saveNo,
                callback
            );
        };

        creator.onUploadFile.add((_, options) => {
            const formData = new FormData();
            options.files.forEach(file => {
                formData.append(file.name, file);
            });
            fetch("https://example.com/uploadFiles", {
                method: "post",
                body: formData
            }).then(response => response.json())
                .then(result => {
                    options.callback(
                        "success",
                        // A link to the uploaded file
                        "https://example.com/files?name=" + result[options.files[0].name]
                    );
                })
                .catch(error => {
                    options.callback('error');
                });
        });

        //    document.addEventListener("DOMContentLoaded", function () {
        creator.render("surveyCreator");
        //    });




        function saveSurveyJson(url, json, saveNo, callback) {
            fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json;charset=UTF-8'
                },
                body: JSON.stringify(json)
            })
                .then(response => {
                    if (response.ok) {
                        callback(saveNo, true);
                    } else {
                        callback(saveNo, false);
                    }
                })
                .catch(error => {
                    callback(saveNo, false);
                });
        }


        $(document).on("click", '#generatePDF', function () {
            generatePDF()
        });

        // Function to generate PDF  
        function generatePDF() {
            debugger;
            creator.surveyModel = new Survey.Model(surveyJson);

            creator.surveyModel.completeLastPage();
            const surveyData = creator.surveyModel.data;

            const { jsPDF } = window.jspdf;
            const doc = new jsPDF();

            doc.setFontSize(16);
            doc.text("Calibration Form Results", 10, 10);
            doc.setFontSize(12);

            let y = 20;
            for (const [key, value] of Object.entries(surveyData)) {
                let displayValue = value;
                if (typeof value === 'boolean') {
                    displayValue = value ? "Pass" : "Fail";
                }
                doc.text(`${key}: ${displayValue}`, 10, y);
                y += 10;
            }

            doc.save("Calibration_Form_Results.pdf");
        }


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();

            _FormBuilderorganizationUnitLookupTableModal.open({ id: formBuilder.organizationUnitId, displayName: formBuilder.organizationUnitDisplayName }, function (data) {
                _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$formBuilderInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$formBuilderInformationForm.find('input[name=organizationUnitId]').val('');
        });
        debugger;



        var _OpenAIModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/GetSurveyModal',
            modalClass: 'OpenAIModal'
        });

        $(document).on("click", ".AIbutton", function (e) {
            _OpenAIModal.open();

        });


        $(document).on("change", 'input:radio[name="clType"]', function () {
            debugger;
            var id = this.value;


            if (id == "1") {
                $("#query").hide();
                $("#upload").show();

            }
            else {
                $("#upload").hide()
                $("#query").show();


            }

        });

        $(document).on('click', "#btnupload", function () {
            abp.ui.setBusy();

            //var fileExtension = ['xls', 'xlsx'];
            //var filename = $('#fileupload').val();
            //if (filename.length == 0) {
            //    alert("Please select a file.");
            //    return false;
            //}
            //else {
            //    var extension = filename.replace(/^.*\./, '');
            //    if ($.inArray(extension, fileExtension) == -1) {
            //        alert("Please select only excel files.");
            //        return false;
            //    }
            //}
            var fdata = new FormData();
            var fileUpload = $("#fileupload").get(0);
            var files = fileUpload.files;
            fdata.append(files[0].name, files[0]);
            $.ajax({
                type: "POST",
                dataType: 'json',
                url: abp.appPath + 'App/FormBuilders/GenerateForm',

                data: fdata,
                contentType: false,
                processData: false,
                success: function (response) {
                    abp.ui.clearBusy();

                    if (response) {

                        creator.text = JSON.stringify(surveyJson);
                        creator.render("surveyCreator");

                    }

                },
                error: function (e) {
                    abp.ui.clearBusy();

                    $('#divPrint').html(e.responseText);
                }
            });
        })

        //var $fbPages = $(document.getElementById("form-builder-pages"));
        //var addPageTab = document.getElementById("add-page-tab");
        //var fbInstances = [];

        //$fbPages.tabs({
        //    beforeActivate: function (event, ui) {
        //        if (ui.newPanel.selector === "#new-page") {
        //            return false;
        //        }
        //    }
        //});

        //addPageTab.addEventListener(
        //    "click",
        //    (click) => {
        //        const tabCount = document.getElementById("tabs").children.length;
        //        const tabId = "page-" + tabCount.toString();
        //        const $newPageTemplate = document.getElementById("new-page");
        //        const $newTabTemplate = document.getElementById("add-page-tab");
        //        const $newPage = $newPageTemplate.cloneNode(true);
        //        $newPage.setAttribute("id", tabId);
        //        $newPage.classList.add("fb-editor");
        //        const $newTab = $newTabTemplate.cloneNode(true);
        //        $newTab.removeAttribute("id");
        //        const $tabLink = $newTab.querySelector("a");
        //        $tabLink.setAttribute("contenteditable", "true");
        //        $tabLink.setAttribute("href", "#" + tabId);
        //        $tabLink.innerText = "Page " + tabCount;

        //        $newPageTemplate.parentElement.insertBefore($newPage, $newPageTemplate);
        //        $newTabTemplate.parentElement.insertBefore($newTab, $newTabTemplate);
        //        $fbPages.tabs("refresh");
        //        $fbPages.tabs("option", "active", tabCount - 1);
        //        fbInstances.push($($newPage).formBuilder());
        //    },
        //    false
        //);

        //fbInstances.push($(".fb-editor").formBuilder());

        ////$(document.getElementById("save-all")).click(function () {
        ////    const allData = fbInstances.map((fb) => {
        ////        console.log(fb.actions.getData());
        ////        return fb.formData;
        ////    });
        ////    console.log(allData);
        ////});

        function save(successCallback) {
            debugger;
            if (!_$formBuilderInformationForm.valid()) {
                return;
            }
            if ($('#FormBuilder_OrganizationUnitId').prop('required') && $('#FormBuilder_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }



            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();
            //const allData = fbInstances.map((fb) => {
            //    console.log(fb.actions.getData());
            //    return fb.formData;
            //});
            formBuilder.JsonData = formBuilder1.actions.getData('json', true)


            abp.ui.setBusy();
            _formBuildersService.createOrEdit(
                formBuilder
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditFormBuilderModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$formBuilderInformationForm[0].reset();
        }

        $(document).on("click", '#saveBtn', function () {
            save(function () {
                window.location = "/App/FormBuilders";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });


    });
})(jQuery);