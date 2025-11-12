ï»¿(function ($) {
    app.modals.SendEmailModal = function () {
       
       
        this.init = function (modalManager) {
          
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            var modal = _modalManager.getModal();
         
            debugger;
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });

         
         

        };

     

    };
})(jQuery);