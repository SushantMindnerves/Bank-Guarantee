/**
 * Theme: Xadmino
 * Form Advanced
 */

!function($) {
    "use strict";

    var AdvancedForm = function() {};
    
    AdvancedForm.prototype.init = function() {
        //creating various controls

        // Time Pickers
        jQuery('#timepicker').timepicker({defaultTIme: false});
       // jQuery('#txtStartTime').timepicker({showMeridian: false});
        //jQuery('#txtEndTime').timepicker({showMeridian: false});
        jQuery('#timepicker3').timepicker({ minuteStep: 15 });

        jQuery('#txtStartTime').timepicker({
            showInputs: true,
            timeFormat: 'H:i',
            showMeridian: false
        });

        jQuery('#txtEndTime').timepicker({
            showInputs: true,            
            timeFormat: 'H:i',
            showMeridian: false
        });
              

        // Date Picker
        jQuery('#datepicker').datepicker();
        jQuery('#datepicker-autoclose').datepicker({
            autoclose: true,
            todayHighlight: true
        });
        jQuery('#datepicker-inline').datepicker();
        jQuery('#datepicker-multiple-date').datepicker({
            format: "mm/dd/yyyy",
            clearBtn: true,
            multidate: true,
            multidateSeparator: ","
        });
        jQuery('#date-range').datepicker({
            toggleActive: true
        });
    },
    //init
    $.AdvancedForm = new AdvancedForm, $.AdvancedForm.Constructor = AdvancedForm
}(window.jQuery),

//initializing
function ($) {
    "use strict";
    $.AdvancedForm.init();
}(window.jQuery);