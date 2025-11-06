var formatNoMatches = "Search not found";

function formatFlag(state) {
    var originalOption = state.element;
    return "<img class='flag' height='24' src='/images/1x1/" + $(originalOption).data('flag') + "'/> " + state.text;
}
function InitSelect2CountryFlag(countryCode) {
    console.log(countryCode);
    var SelectedCountryCode = "+60";
    var selectCountry = $("#selectCountry");
    try {
        selectCountry.select2({
            formatResult: formatFlag,
            formatSelection: formatFlag,
            formatNoMatches: formatNoMatches,
            escapeMarkup: function (m) { return m; }
        }).on('change', function (e) {
            window.dotNetObject.invokeMethodAsync("UpdateCountryCode", e.val);
        });

        if (countryCode) {
            selectCountry.val(countryCode).trigger("change");
        }
    } catch (e) {
        var tick = setTimeout(() => {
            InitSelect2CountryFlag(countryCode);
            clearTimeout(tick);
        }, 500);
    }
}

$(function () {

    function InitVesselSelect2() {
        try {
            // company id
            const vesselCompanySelect = $('#js-select2-vessel-company');
            vesselCompanySelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function (e) {
                    const newValue = $(this).val();
                    window.dotNetObject.invokeMethodAsync("UpdateVesselCompanyId", newValue);
                });

            // Vessel Type
            const vesselTypeSelect = $('#js-select2-vessel-type');
            vesselTypeSelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
     
                .on('change', function (e) {
                    const newValue = $(this).val();      
                    window.dotNetObject.invokeMethodAsync("UpdateVesselTypeId", newValue);
                });

            setTimeout(function () {
                const baseUrl = window.location.origin;
          
                $("#js-select2-vessel-port").select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    ajax: {
                        url: baseUrl+"/internal/api/port/paging",
                        dataType: "json",
                        quietMillis: 250,
                        data: function (term, page) {
                            return {
                                search: term,
                                pageSize: 10,
                                pageNumber: page || 1
                            };
                        },
                        results: function (data, page) {
                            var more = (page * 10) < data.data.totalItems;
                            return {
                                results: $.map(data.data.items, function (port) {
                                    return {
                                        id: port.portName,  
                                        text: port.portName
                                    };
                                }),
                                more: more
                            };
                        },
                        cache: true
                    },
                    initSelection: function (element, callback) {
                        var id = $(element).val();

                        if (id) {
                            $.ajax({
                                url: baseUrl + "/internal/api/port/findByName?search=" + id,
                                dataType: "json"
                            }).done(function (data) {
       
                                if (data && data.data && data.data.items.length > 0) {
                                    var port = data.data.items[0];  
                                    callback({ id: port.portName, text: port.portName });
                                } else {
                                    console.warn("No matching port found");
                                }
                            });
                        }
                    },
                    formatResult: function (port) {
                        return "<div class='select2-result-repository'>" + port.text + "</div>";
                    },
                    formatSelection: function (port) {
                        return port.text;
                    },
                    escapeMarkup: function (m) { return m; }
                }).on('change', function (e) {
                    const newValue = $(this).val();
               
                    window.dotNetObject.invokeMethodAsync("UpdatePortOfRegistry", newValue);
                });
            }, 600); 
            // Vessel Flag
            const vesselFlagSelect = $('#js-select2-vessel-nation');
            vesselFlagSelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
              
                .on('change', function (e) {
                    const newValue = $(this).val();
 
                    window.dotNetObject.invokeMethodAsync("UpdateVesselFlag", newValue);
                });
        } catch (e) {
            var tick = setTimeout(() => {
                InitVesselSelect2();
                clearTimeout(tick);
            }, 500);
        }
    }

    function setVesselSelect2Values() {
        const vesselTypeSelect = $('#js-select2-vessel-type');
     /*   const vesselPortSelect = $('#js-select2-vessel-port');*/
        const vesselNationSelect = $('#js-select2-vessel-nation');
        const vesselCompanySelect = $('#js-select2-vessel-company');
        if (vesselTypeSelect.length > 0) {
            vesselTypeSelect.val(vesselTypeSelect.data('value')).trigger('change');
        }
        if (vesselCompanySelect.length > 0) {
            vesselCompanySelect.val(vesselCompanySelect.data('value')).trigger('change');
        }

        if (vesselNationSelect.length > 0) {
            vesselNationSelect.val(vesselNationSelect.data('value')).trigger('change');
        }
    }

  
    function initAndSetValues() {
        InitVesselSelect2(); 
        setTimeout(() => {
            setVesselSelect2Values(); 
        }, 600 );
    }


    // Init vessel dropbox in Vessel Page 
    if (
        $('#js-select2-vessel-type').length > 0 &&
        $('#js-select2-vessel-port').length > 0 &&
        $('#js-select2-vessel-nation').length > 0
    ) {
        initAndSetValues();
    } 


  
});
$(function () {
    function InitCompanySelect2() {
        try {
            const companySelect = $('#js-select2-job');

            if (companySelect.length === 0) {
                setTimeout(InitCompanySelect2, 500);
                return;
            }

            companySelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    if (window.dotNetObjects && window.dotNetObjects["job"]) {
                        window.dotNetObjects["job"].invokeMethodAsync("UpdateSelectedJob", newValue);
                    }
                    /*window.dotNetObject.invokeMethodAsync("UpdateSelectedJob", newValue);*/
                });

        } catch (e) {
            console.error("Error initializing select2: ", e);
            setTimeout(InitCompanySelect2, 500);
        }
    }

    function SetCompanySelect2() {
        const companySelect = $('#js-select2-job');

        if (companySelect.length > 0) {

            companySelect.val(companySelect.data('value')).trigger('change');

        }
    }
    function initAndSetCompanySelect2() {
        InitCompanySelect2();
        setTimeout(SetCompanySelect2, 800);
    }
  
    initAndSetCompanySelect2();
    
});
$(function () {
    function InitDepartmentSelect2() {
        try {
            const departmentSelect = $('#js-select2-department');

            if (departmentSelect.length === 0) {
                setTimeout(InitDepartmentSelect2, 500);
                return;
            }

            departmentSelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    if (window.dotNetObjects && window.dotNetObjects["department"]) {
                        window.dotNetObjects["department"].invokeMethodAsync("UpdateSelectedDepartment", newValue);
                    }
                   /* window.dotNetObject.invokeMethodAsync("UpdateSelectedDepartment", newValue);*/
                });

        } catch (e) {
            console.error("Error initializing select2: ", e);
            setTimeout(InitCompanySelect2, 500);
        }
    }

    function SetDepartmentSelect2() {
        const companySelect = $('#js-select2-department');

        if (companySelect.length > 0) {

            companySelect.val(companySelect.data('value')).trigger('change');

        }
    }
    function initAndSetDepartmentSelect2() {
        InitDepartmentSelect2();
        setTimeout(SetDepartmentSelect2, 800);
    }

    initAndSetDepartmentSelect2();

});
$(function () {
    function InitCategorySelect2() {
        try {
            const categorySelect = $('#js-select2-category');

            if (categorySelect.length === 0) {
                setTimeout(InitCategorySelect2, 500);
                return;
            }

            categorySelect
                .select2({
                    placeholder: "Choose a category",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    if (window.dotNetObjects && window.dotNetObjects["category"]) {
                        window.dotNetObjects["category"].invokeMethodAsync("UpdateSelectedCategory", newValue);
                    }
      /*              window.dotNetObject.invokeMethodAsync("UpdateSelectedCategory", newValue);*/
                });

        } catch (e) {
            console.error("Error initializing category select2: ", e);
            setTimeout(InitCategorySelect2, 500);
        }
    }

    function SetCategorySelect2() {
        const categorySelect = $('#js-select2-category');

        if (categorySelect.length > 0) {
            categorySelect.val(categorySelect.data('value')).trigger('change');
        }
    }

    function initAndSetCategorySelect2() {
        InitCategorySelect2();
        setTimeout(SetCategorySelect2, 800);
    }

    initAndSetCategorySelect2();

});
$(function () {
    function InitSkillLevelSelect2() {
        try {
            const skillLevelSelect = $('#js-select2-skill-level');

            if (skillLevelSelect.length === 0) {
                setTimeout(InitSkillLevelSelect2, 500);
                return;
            }

            skillLevelSelect
                .select2({
                    placeholder: "Choose a skill level",
                    formatNoMatches: formatNoMatches, 
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    if (window.dotNetObjects && window.dotNetObjects["skillLevel"]) {
                        window.dotNetObjects["skillLevel"].invokeMethodAsync("UpdateSelectedSkillLevel", newValue);
                    }
                  /*  window.dotNetObject.invokeMethodAsync("UpdateSelectedSkillLevel", newValue);*/
                });

        } catch (e) {
            console.error("Error initializing skill level select2: ", e);
            setTimeout(InitSkillLevelSelect2, 500);
        }
    }

    function SetSkillLevelSelect2() {
        const skillLevelSelect = $('#js-select2-skill-level');

        if (skillLevelSelect.length > 0) {
            skillLevelSelect.val(skillLevelSelect.data('value')).trigger('change');
        }
    }

    function initAndSetSkillLevelSelect2() {
        InitSkillLevelSelect2();
        setTimeout(SetSkillLevelSelect2, 800);
    }

    initAndSetSkillLevelSelect2();
});
$(function () {
    function InitSkillSelect2() {
        try {
            const skillSelect = $('#js-select2-skill');

            if (skillSelect.length === 0) {
                setTimeout(InitSkillSelect2, 500);
                return;
            }
            
            skillSelect
                .select2({
                    placeholder: "Choose a skill",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    //if (window.dotNetObject) {
                    //    window.dotNetObject.invokeMethodAsync("UpdateSelectedSkill", newValue);
                    //}
                    if (window.dotNetObjects && window.dotNetObjects["skill"]) {
                        window.dotNetObjects["skill"].invokeMethodAsync("UpdateSelectedSkill", newValue);
                    }
                });

        } catch (e) {
            console.error("Error initializing skill select2: ", e);
            setTimeout(InitSkillSelect2, 500);
        }
    }

    function SetSkillSelect2() {
        const skillSelect = $('#js-select2-skill');

        if (skillSelect.length > 0) {
            skillSelect.val(skillSelect.data('value')).trigger('change');
        }
    }

    function initAndSetSkillSelect2() {
        InitSkillSelect2();
        setTimeout(SetSkillSelect2, 800);
    }

    initAndSetSkillSelect2();
});

$(function () {
    function InitBadgeSelect2() {
        try {
            const badgeSelect = $('#js-select2-badge');

            if (badgeSelect.length === 0) {
                setTimeout(InitBadgeSelect2, 500);
                return;
            }

            badgeSelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    if (window.dotNetObjects && window.dotNetObjects["badge"]) {
                        window.dotNetObjects["badge"].invokeMethodAsync("UpdateSelectedBadge", newValue);
                    }
                });

        } catch (e) {
            console.error("Error initializing select2: ", e);
            setTimeout(InitBadgeSelect2, 500);
        }
    }

    function SetBadgeSelect2() {
        const badgeSelect = $('#js-select2-badge');

        if (badgeSelect.length > 0) {

            badgeSelect.val(badgeSelect.data('value')).trigger('change');

        }
    }
    function initAndSetBadgeSelect2() {
        InitBadgeSelect2();
        setTimeout(SetBadgeSelect2, 800);
    }
  
    initAndSetBadgeSelect2();
    
});

$(function () {
    function InitProjectSelect2() {
        try {
            const projectSelect = $('#js-select2-project');

            if (projectSelect.length === 0) {
                setTimeout(InitProjectSelect2, 500);
                return;
            }

            projectSelect
                .select2({
                    placeholder: "Choose one",
                    formatNoMatches: formatNoMatches,
                    escapeMarkup: function (markup) {
                        return markup;
                    }
                })
                .on('change', function () {
                    const newValue = $(this).val();
                    if (window.dotNetObjects && window.dotNetObjects["project"]) {
                        window.dotNetObjects["project"].invokeMethodAsync("UpdateSelectedProject", newValue);
                    }
                });

        } catch (e) {
            console.error("Error initializing select2: ", e);
            setTimeout(InitBadgeSelect2, 500);
        }
    }

    function SetProjectSelect2() {
        const projectSelect = $('#js-select2-project');

        if (projectSelect.length > 0) {

            projectSelect.val(projectSelect.data('value')).trigger('change');

        }
    }
    function initAndSetProjectSelectSelect2() {
        InitProjectSelect2();
        setTimeout(SetProjectSelect2, 800);
    }

    initAndSetProjectSelectSelect2();

});