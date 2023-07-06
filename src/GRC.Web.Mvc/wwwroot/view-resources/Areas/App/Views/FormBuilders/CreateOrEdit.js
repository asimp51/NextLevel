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

        var formBuilder1 = $('.fb-editor').formBuilder(options);
        //   formBuilder1.actions.setLang(abp.localization.currentLanguage.name)

        debugger
        formBuilder1.promise.then(formBuilder => {
            // after the builder loads, do you stuff here
            var formData = $("#FormBuilder_JsonData").val();

            formBuilder1.actions.setData(formData);
        });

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