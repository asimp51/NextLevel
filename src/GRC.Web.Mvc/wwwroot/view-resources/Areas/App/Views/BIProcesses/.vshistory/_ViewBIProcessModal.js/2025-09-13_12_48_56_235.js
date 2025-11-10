ï»¿(function ($) {
    app.modals.ViewBIProcessModal = function () {

        var _biProcessesService = abp.services.app.bIProcesses;

        var _modalManager;
       
		

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();

			var modal = _modalManager.getModal();
          

          
        };

		
    };
})(jQuery);