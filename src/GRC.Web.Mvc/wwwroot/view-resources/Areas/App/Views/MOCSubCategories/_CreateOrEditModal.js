(function ($) {
    app.modals.CreateOrEditMOCSubCategoryModal = function () {

        var _mocSubCategoriesService = abp.services.app.mOCSubCategories;

        var _modalManager;
        var _$mocSubCategoryInformationForm = null;
        var _isEditMode = false;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            _$mocSubCategoryInformationForm = modal.find('form[name=MOCSubCategoryInformationsForm]');
            _$mocSubCategoryInformationForm.validate();

            _isEditMode = $('#IsEditMode').val() === 'true';

            if (!_isEditMode) {
                // Add another row button
                modal.find('#btnAddSubCategory').off('click').on('click', function () {
                    addSubCategoryRow();
                });

                // Remove row button (delegated)
                modal.find('#subCategoryList').off('click', '.btn-remove-row').on('click', '.btn-remove-row', function () {
                    var $list = $('#subCategoryList');
                    if ($list.find('.sub-category-row').length > 1) {
                        $(this).closest('.sub-category-row').remove();
                        renumberRows();
                    } else {
                        abp.message.warn(app.localize('AtLeastOneSubCategoryRequired') || 'At least one sub category is required.');
                    }
                });
            }
        };

        function addSubCategoryRow() {
            var $list = $('#subCategoryList');
            var count = $list.find('.sub-category-row').length + 1;

            var rowHtml =
                '<div class="input-group mb-2 sub-category-row">' +
                    '<div class="input-group-prepend">' +
                        '<span class="input-group-text" style="min-width:30px;justify-content:center;">' + count + '</span>' +
                    '</div>' +
                    '<input type="text" class="form-control sub-category-title" placeholder="' + (app.localize('Title') || 'Title') + '" required />' +
                    '<div class="input-group-append">' +
                        '<button type="button" class="btn btn-outline-danger btn-remove-row" title="' + (app.localize('Remove') || 'Remove') + '">' +
                            '<i class="fa fa-times"></i>' +
                        '</button>' +
                    '</div>' +
                '</div>';

            $list.append(rowHtml);
        }

        function renumberRows() {
            $('#subCategoryList .sub-category-row').each(function (index) {
                $(this).find('.input-group-prepend .input-group-text').text(index + 1);
            });
        }

        this.save = function () {
            var mocCategoryId = $('#mocCategoryId').val();

            if (!mocCategoryId || mocCategoryId === '') {
                abp.message.warn(app.localize('PleaseSelectCategory') || 'Please select a category.');
                return;
            }

            if (_isEditMode) {
                // Edit mode: save single subcategory
                if (!_$mocSubCategoryInformationForm.valid()) {
                    return;
                }

                var mocSubCategory = _$mocSubCategoryInformationForm.serializeFormToObject();

                _modalManager.setBusy(true);
                _mocSubCategoriesService.createOrEdit(mocSubCategory)
                    .done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        _modalManager.close();
                        abp.event.trigger('app.createOrEditMOCSubCategoryModalSaved');
                    })
                    .always(function () {
                        _modalManager.setBusy(false);
                    });
            } else {
                // Create mode: save multiple subcategories
                var titles = [];
                var hasEmpty = false;

                $('#subCategoryList .sub-category-title').each(function () {
                    var val = $.trim($(this).val());
                    if (!val) {
                        hasEmpty = true;
                    } else {
                        titles.push(val);
                    }
                });

                if (hasEmpty || titles.length === 0) {
                    abp.message.warn(app.localize('PleaseFillAllSubCategoryTitles') || 'Please fill all sub category titles.');
                    return;
                }

                _modalManager.setBusy(true);

                var promises = [];
                for (var i = 0; i < titles.length; i++) {
                    promises.push(
                        _mocSubCategoriesService.createOrEdit({
                            mocCategoryId: parseInt(mocCategoryId),
                            title: titles[i]
                        })
                    );
                }

                $.when.apply($, promises)
                    .done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        _modalManager.close();
                        abp.event.trigger('app.createOrEditMOCSubCategoryModalSaved');
                    })
                    .fail(function () {
                        abp.message.error(app.localize('AnErrorOccurred') || 'An error occurred while saving.');
                    })
                    .always(function () {
                        _modalManager.setBusy(false);
                    });
            }
        };
    };
})(jQuery);
