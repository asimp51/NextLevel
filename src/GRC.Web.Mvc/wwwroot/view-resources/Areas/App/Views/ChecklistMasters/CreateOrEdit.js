(function () {
    $(function () {
        var _checklistMastersService = abp.services.app.checklistMasters;

        var _$checklistMasterInformationForm = $('form[name=ChecklistMasterInformationsForm]');
        _$checklistMasterInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var $repeater = $('.repeater').repeater({
            repeaters: [{
                selector: '.inner-repeater',

            }]
        });

        //var $repeater = $('.repeater').repeater({
        //    repeaters: [{
        //        selector: '.inner-repeater',
        //        repeaters: [{
        //            selector: '.deep-inner-repeater'
        //        }]
        //    }]
        //});

        //$repeater.setList([
        //    {
        //        'text-input': 'Clothing',
        //        'inner-list': [
        //            {
        //                'inner-text-input': 'Shirts',
        //                'deep-inner-list': [
        //                    {
        //                        'inner-text-input': 'Red Shirts'
        //                    },
        //                    {
        //                        'inner-text-input': 'Green Shirts'
        //                    }
        //                ]
        //            },
        //            {
        //                'inner-text-input': 'Trousers',
        //                'deep-inner-list': [
        //                    {
        //                        'inner-text-input': 'Long Trousers'
        //                    },
        //                    {
        //                        'inner-text-input': 'Short Trousers'
        //                    }
        //                ]
        //            }
        //        ]
        //    },
        //    {
        //        'text-input': 'Accessories',
        //        'inner-list': [
        //            {
        //                'inner-text-input': 'Hats',
        //                'deep-inner-list': [
        //                    {
        //                        'inner-text-input': 'Cowboy Hats'
        //                    },
        //                    {
        //                        'inner-text-input': 'Animal Fur Hats'
        //                    }
        //                ]
        //            }
        //        ]
        //    },
        //]);

        function save(successCallback) {
            if (!_$checklistMasterInformationForm.valid()) {
                return;
            }

            var checklistMaster = _$checklistMasterInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _checklistMastersService.createOrEdit(
                checklistMaster
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditChecklistMasterModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$checklistMasterInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ChecklistMasters";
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
})();