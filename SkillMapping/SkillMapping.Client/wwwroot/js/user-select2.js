// User Select2 with AJAX pagination for handling large datasets
// Based on the pattern from select2-input.js InitVesselSelect2 function

var formatNoMatches = "Search not found";

function InitUserSelect2(projectId, excludeUserIds = []) {
    try {
        const userSelect = $('#user-select2');
        
        if (userSelect.length === 0) {
            setTimeout(() => InitUserSelect2(projectId, excludeUserIds), 500);
            return;
        }

        const baseUrl = window.location.origin;
        console.log("Excluding user IDs:", excludeUserIds);

                userSelect.select2({
                    placeholder: "Search for employees by name, email, or job title...",
                    formatNoMatches: formatNoMatches,
                    multiple: true, // Allow multiple selections for input element
                    minimumInputLength: 0, // Allow search with no input to show all users
                    ajax: {
                        url: baseUrl + "/internal/api/employees/search",
                        dataType: "json",
                        quietMillis: 250,
                        data: function (term, page) {
                            return {
                                search: term || '',
                                pageSize: 10,
                                pageNumber: page || 1
                            };
                        },
                        results: function (data, page) {
                            let results = [];
                            let more = false;
                            
                            if (data && data.data && data.statusCode === 200) {
                                const pagedData = data.data;
                                
                                // Map employees to Select2 format and filter out existing users
                                if (pagedData.items && Array.isArray(pagedData.items)) {
                                    results = pagedData.items
                                        .filter(function(employee) {
                                            // Use UserProfileId if available, otherwise fall back to employee ID
                                            var idToUse = employee.userProfileId || employee.id;
                                            
                                            // Check if this user is already in the project
                                            var isExcluded = excludeUserIds.includes(idToUse.toString());
                                            if (isExcluded) {
                                                console.log("Excluding user:", employee.fullName || employee.userName, "ID:", idToUse);
                                            }
                                            
                                            return !isExcluded;
                                        })
                                        .map(function(employee) {
                                            console.log("Employee data:", employee);
                                            console.log("UserProfileId:", employee.userProfileId, "Type:", typeof employee.userProfileId);
                                            console.log("Employee ID:", employee.id, "Type:", typeof employee.id);
                                            
                                            // Use UserProfileId if available, otherwise fall back to employee ID
                                            var idToUse = employee.userProfileId || employee.id;
                                            console.log("ID to use:", idToUse);
                                            
                                            return {
                                                id: idToUse, // Use UserProfileId for UserProject relationship
                                                text: employee.fullName || employee.userName || 'Unknown User',
                                                email: employee.email,
                                                jobName: employee.jobName,
                                                departmentName: employee.departmentName
                                            };
                                        });
                                }
                                
                                // Check if there are more pages
                                more = (page * 10) < pagedData.totalItems;
                            }
                            
                            return {
                                results: results,
                                more: more
                            };
                        },
                        cache: true
                    },
                    initSelection: function (element, callback) {
                        // Load initial data when dropdown is opened
                        var ids = $(element).val();
                        if (ids && ids.length > 0) {
                            // You can implement loading initial data here if needed
                            callback([]);
                        } else {
                            // Load all users initially
                            callback([]);
                        }
                    },
            formatResult: function (employee) {
                if (!employee.id) {
                    return employee.text;
                }
                
                return "<div class='select2-user-result'>" +
                       "<div class='user-name'>" + employee.text + "</div>" +
                       (employee.email ? "<div class='user-email'>" + employee.email + "</div>" : "") +
                       (employee.jobName ? "<div class='user-job'>" + employee.jobName + 
                        (employee.departmentName ? " - " + employee.departmentName : "") + "</div>" : "") +
                       "</div>";
            },
            formatSelection: function (employee) {
                return employee.text;
            },
            escapeMarkup: function (m) { return m; }
        });

                // Add custom CSS for better styling
                if (!document.getElementById('user-select2-styles')) {
                    var style = document.createElement('style');
                    style.id = 'user-select2-styles';
                    style.textContent = `
                        .select2-user-result {
                            padding: 4px 0;
                        }
                        .select2-user-result .user-name {
                            font-weight: 600;
                            color: #333;
                        }
                        .select2-user-result .user-email {
                            font-size: 0.85em;
                            color: #666;
                            margin-top: 2px;
                        }
                        .select2-user-result .user-job {
                            font-size: 0.8em;
                            color: #888;
                            margin-top: 2px;
                            font-style: italic;
                        }
                        .select2-container--default .select2-results__option--highlighted .user-name,
                        .select2-container--default .select2-results__option--highlighted .user-email,
                        .select2-container--default .select2-results__option--highlighted .user-job {
                            color: white;
                        }
                    `;
                    document.head.appendChild(style);
                }

                // Trigger initial load when dropdown is opened
                userSelect.on('select2:open', function() {
                    // If no search term, trigger a search with empty string to load all users
                    var searchInput = $('.select2-search__field');
                    if (searchInput.length > 0 && searchInput.val() === '') {
                        // Trigger search with empty term to load all users
                        setTimeout(function() {
                            searchInput.trigger('input');
                        }, 100);
                    }
                });

    } catch (e) {
        console.error("Error initializing user select2: ", e);
        setTimeout(() => InitUserSelect2(projectId), 500);
    }
}

// Main initialization function - make it global
window.initializeUserSelect2 = function(projectId, excludeUserIds = []) {
    // Check if jQuery and Select2 are loaded
    if (typeof $ === 'undefined') {
        console.error('jQuery is not loaded');
        setTimeout(() => window.initializeUserSelect2(projectId, excludeUserIds), 500);
        return;
    }
    
    if (typeof $.fn.select2 === 'undefined') {
        console.error('Select2 is not loaded');
        setTimeout(() => window.initializeUserSelect2(projectId, excludeUserIds), 500);
        return;
    }
    
    InitUserSelect2(projectId, excludeUserIds);
};

// Get selected values
window.getUserSelect2Values = function() {
    try {
        var selectElement = $('#user-select2');
        var values = selectElement.val();
        console.log("Raw Select2 values:", values);
        console.log("Values type:", typeof values);
        
        // Ensure we always return an array of strings
        if (!values) {
            console.log("No values found");
            return [];
        }
        
        if (Array.isArray(values)) {
            console.log("Array values:", values);
            // Filter out null/undefined values and ensure they are strings
            var cleanValues = values.filter(function(v) { 
                return v != null && v !== ''; 
            }).map(function(v) { 
                return v.toString().trim(); 
            });
            console.log("Clean array values:", cleanValues);
            return cleanValues;
        }
        
        // If it's a single value, check if it contains commas (multiple GUIDs)
        var singleValue = values.toString().trim();
        console.log("Single value:", singleValue);
        
        if (singleValue) {
            // Check if the value contains commas (multiple GUIDs separated by commas)
            if (singleValue.includes(',')) {
                console.log("Found comma-separated values, splitting...");
                var splitValues = singleValue.split(',')
                    .map(function(v) { return v.trim(); })
                    .filter(function(v) { return v !== ''; });
                console.log("Split values:", splitValues);
                return splitValues;
            } else {
                // Single GUID
                return [singleValue];
            }
        }
        
        return [];
    } catch (e) {
        console.error("Error getting user select2 values: ", e);
        return [];
    }
};

// Clear selection
window.clearUserSelect2 = function() {
    try {
        $('#user-select2').val(null).trigger('change');
    } catch (e) {
        console.error("Error clearing user select2: ", e);
    }
};

// Dispose function
window.disposeUserSelect2 = function() {
    try {
        const userSelect = $('#user-select2');
        if (userSelect.length > 0 && userSelect.data('select2')) {
            userSelect.select2('destroy');
        }
    } catch (e) {
        console.error("Error disposing user select2: ", e);
    }
};